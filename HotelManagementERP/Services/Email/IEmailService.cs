namespace HotelManagementERP.Services.Email
{
    public interface IEmailService
    {
        Task SendReservationConfirmation(int reservationId);
        Task SendAccountActivation(string userId, string activationLink);
        Task SendPasswordReset(string userId, string resetLink);
    }
}