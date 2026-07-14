namespace HotelManagementERP.Services.Realtime
{
    public interface IRealtimeNotifier
    {
        Task DashboardRefresh(string reason);
        Task ReservationStatusUpdated(int reservationId, string status);
        Task RoomStatusUpdated(int roomId, string roomNumber, string status);
        Task RoomTypeUpdated(int roomTypeId, string roomTypeName);
        Task CheckInStatusUpdated(int checkInId, string status);
        Task CheckoutStatusUpdated(int checkoutId, string status);
        Task HousekeepingTaskUpdated(int taskId, string status);
        Task BillingStatusUpdated(int billingId, string status);
        Task PaymentStatusUpdated(int reservationId, string status);
        Task HotelSettingsUpdated(int settingsId);
    }
}