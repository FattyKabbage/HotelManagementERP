using HotelManagementERP.Data;
using HotelManagementERP.Services.Email;
using HotelManagementERP.Services.Realtime;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace HotelManagementERP.Services.Payment
{
    public class PayMongoService : IPaymentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly IEmailService _emailService;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public PayMongoService(
         ApplicationDbContext context,
         IConfiguration configuration,
         IHttpClientFactory httpClientFactory,
         IEmailService emailService,
         IRealtimeNotifier realtimeNotifier)
        {
            _context = context;
            _configuration = configuration;
            _httpClient = httpClientFactory.CreateClient();
            _emailService = emailService;
            _realtimeNotifier = realtimeNotifier;
        }

        public async Task<string> CreateCheckoutSession(int reservationId)
        {
            var reservation = await _context.Reservations
                .Include(x => x.Guest)
                .Include(x => x.Room)
                    .ThenInclude(x => x.RoomType)
                .FirstOrDefaultAsync(x => x.Id == reservationId);

            if (reservation == null)
                throw new Exception("Reservation not found.");

            if (reservation.PaymentStatus == "Paid")
                throw new Exception("Reservation has already been paid.");

            var secretKey = _configuration["PayMongo:SecretKey"];
            var successUrl = _configuration["PayMongo:SuccessUrl"];
            var cancelUrl = _configuration["PayMongo:CancelUrl"];

            if (string.IsNullOrWhiteSpace(secretKey))
                throw new Exception("PayMongo secret key is not configured.");

            if (string.IsNullOrWhiteSpace(successUrl))
                throw new Exception("PayMongo success URL is not configured.");

            if (string.IsNullOrWhiteSpace(cancelUrl))
                throw new Exception("PayMongo cancel URL is not configured.");

            var auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{secretKey}:"));

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);

            var payload = new
            {
                data = new
                {
                    attributes = new
                    {
                        billing = new
                        {
                            name = $"{reservation.Guest!.FirstName} {reservation.Guest.LastName}",
                            email = reservation.Guest.Email,
                            phone = reservation.Guest.ContactNumber
                        },

                        send_email_receipt = true,
                        show_description = true,
                        show_line_items = true,

                        payment_method_types = new[]
                        {
                            "qrph",
                            "gcash"
                        },

                        line_items = new[]
                        {
                            new
                            {
                                currency = "PHP",
                                amount = (int)Math.Round(reservation.DownPayment * 100, MidpointRounding.AwayFromZero),
                                name = reservation.Room!.RoomType!.Name,
                                description = $"Reservation #{reservation.ReservationNumber}",
                                quantity = 1
                            }
                        },

                        success_url = successUrl,
                        cancel_url = cancelUrl
                    }
                }
            };

            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                "https://api.paymongo.com/v1/checkout_sessions",
                content);

            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(responseBody);

            dynamic result = JsonConvert.DeserializeObject(responseBody)!;

            reservation.PayMongoCheckoutId = result.data.id.ToString();
            reservation.PayMongoCheckoutUrl = result.data.attributes.checkout_url.ToString();
            reservation.UpdatedDate = DateTime.Now;
            reservation.UpdatedBy = "PayMongo Checkout Session";

            await _context.SaveChangesAsync();

            return reservation.PayMongoCheckoutUrl;
        }

        public async Task ProcessWebhook(HttpRequest request)
        {
            request.EnableBuffering();

            using var reader = new StreamReader(request.Body);

            var body = await reader.ReadToEndAsync();

            request.Body.Position = 0;

            if (string.IsNullOrWhiteSpace(body))
                return;

            dynamic webhook = JsonConvert.DeserializeObject(body)!;

            if (webhook.data.attributes.type.ToString() != "checkout_session.payment.paid")
                return;

            string checkoutId = webhook.data.attributes.data.id.ToString();

            string paymentId = webhook.data.attributes.data.attributes.payments[0].id.ToString();

            string? reference = null;

            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(x => x.PayMongoCheckoutId == checkoutId);

            if (reservation == null)
                return;

            if (reservation.PaymentStatus == "Paid")
                return;

            var paidAtUnix =
                (long)webhook.data.attributes.data.attributes
                    .payments[0].attributes.paid_at;

            reservation.PaymentDate =
                DateTimeOffset
                    .FromUnixTimeSeconds(paidAtUnix)
                    .LocalDateTime;

            reservation.Status = "Confirmed";
            reservation.PaymentStatus = "Paid";
            reservation.PayMongoPaymentId = paymentId;
            reservation.PaymentReference = reference;
            reservation.UpdatedDate = DateTime.Now;
            reservation.UpdatedBy = "PayMongo Webhook";

            await _context.SaveChangesAsync();

            await _realtimeNotifier.PaymentStatusUpdated(
                reservation.Id,
                reservation.PaymentStatus);

            try
            {
                await _emailService.SendReservationConfirmation(reservation.Id);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Reservation confirmation email failed: {ex.Message}");
            }
        }
    }
}