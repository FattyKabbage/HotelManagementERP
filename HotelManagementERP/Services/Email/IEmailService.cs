namespace HotelManagementERP.Services.Email
{
    public interface IEmailService
    {
        Task SendReservationConfirmation(int reservationId);
    }
}