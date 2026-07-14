using Microsoft.AspNetCore.Http;

namespace HotelManagementERP.Services.Payment
{
    public interface IPaymentService
    {
        Task<string> CreateCheckoutSession(int reservationId);

        Task ProcessWebhook(HttpRequest request);
    }
}