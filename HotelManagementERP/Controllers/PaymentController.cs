using HotelManagementERP.Data;
using HotelManagementERP.Services.Payment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementERP.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(
            IPaymentService paymentService,
            ApplicationDbContext context,
            ILogger<PaymentController> logger)
        {
            _paymentService = paymentService;
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Checkout(int reservationId)
        {
            if (reservationId <= 0)
            {
                TempData["Error"] = "Invalid reservation selected.";
                return RedirectToAction("Index", "LandingPage");
            }

            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(x => x.Id == reservationId);

            if (reservation == null)
            {
                TempData["Error"] = "Reservation was not found.";
                return RedirectToAction("Index", "LandingPage");
            }

            if (reservation.PaymentStatus == "Paid")
            {
                return RedirectToAction(nameof(Success),
                    new
                    {
                        checkout_session_id = reservation.PayMongoCheckoutId
                    });
            }

            if (reservation.PaymentDueDate < DateTime.Now)
            {
                reservation.Status = "Cancelled";
                reservation.UpdatedDate = DateTime.Now;
                reservation.UpdatedBy = "System";

                await _context.SaveChangesAsync();

                TempData["Error"] = "This reservation has already expired.";

                return RedirectToAction(
                    "Reservation",
                    "LandingPage");
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(reservation.PayMongoCheckoutUrl))
                    return Redirect(reservation.PayMongoCheckoutUrl);

                var url = await _paymentService.CreateCheckoutSession(reservationId);

                if (string.IsNullOrWhiteSpace(url))
                {
                    TempData["Error"] = "Unable to create payment checkout session.";
                    return RedirectToAction(
                        "ReservationCreated",
                        "LandingPage",
                        new
                        {
                            reservationId = reservation.Id
                        });
                }

                return Redirect(url);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PayMongo checkout session creation failed for reservation {ReservationId}.", reservationId);

                TempData["Error"] = $"Payment checkout failed: {ex.Message}";

                return RedirectToAction(
                    "ReservationCreated",
                    "LandingPage",
                    new
                    {
                        reservationId = reservation.Id
                    });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Success(string checkout_session_id)
        {
            if (string.IsNullOrWhiteSpace(checkout_session_id))
                return RedirectToAction("Index", "LandingPage");

            var reservation = await _context.Reservations
                .Include(x => x.Guest)
                .Include(x => x.Room)
                    .ThenInclude(x => x.RoomType)
                .FirstOrDefaultAsync(x =>
                    x.PayMongoCheckoutId == checkout_session_id);

            if (reservation == null)
                return RedirectToAction("Index", "LandingPage");

            return View(reservation);
        }

        [HttpGet]
        public IActionResult Cancel()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Webhook()
        {
            await _paymentService.ProcessWebhook(Request);

            return Ok();
        }
    }
}