using HotelManagementERP.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace HotelManagementERP.Services.Realtime
{
    public class RealtimeNotifier : IRealtimeNotifier
    {
        private readonly IHubContext<ErpHub> _hubContext;

        public RealtimeNotifier(IHubContext<ErpHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task DashboardRefresh(string reason)
        {
            await _hubContext.Clients.All.SendAsync(
                "DashboardRefresh",
                new
                {
                    Reason = reason,
                    Source = "Dashboard",
                    Timestamp = DateTime.Now
                });
        }

        public async Task ReservationStatusUpdated(int reservationId, string status)
        {
            await _hubContext.Clients.All.SendAsync(
                "ReservationStatusUpdated",
                new
                {
                    ReservationId = reservationId,
                    Status = status,
                    Source = "Reservation",
                    Timestamp = DateTime.Now
                });

            await DashboardRefresh("Reservation status updated.");
        }

        public async Task RoomStatusUpdated(int roomId, string roomNumber, string status)
        {
            await _hubContext.Clients.All.SendAsync(
                "RoomStatusUpdated",
                new
                {
                    RoomId = roomId,
                    RoomNumber = roomNumber,
                    Status = status,
                    Source = "Room",
                    Timestamp = DateTime.Now
                });

            await DashboardRefresh("Room status updated.");
        }

        public async Task CheckoutStatusUpdated(int checkoutId, string status)
        {
            await _hubContext.Clients.All.SendAsync(
                "CheckoutStatusUpdated",
                new
                {
                    CheckoutId = checkoutId,
                    Status = status,
                    Source = "Checkout",
                    Timestamp = DateTime.Now
                });

            await DashboardRefresh("Checkout status updated.");
        }

        public async Task HousekeepingTaskUpdated(int taskId, string status)
        {
            await _hubContext.Clients.All.SendAsync(
                "HousekeepingTaskUpdated",
                new
                {
                    TaskId = taskId,
                    Status = status,
                    Source = "Housekeeping",
                    Timestamp = DateTime.Now
                });

            await DashboardRefresh("Housekeeping task updated.");
        }

        public async Task BillingStatusUpdated(int billingId, string status)
        {
            await _hubContext.Clients.All.SendAsync(
                "BillingStatusUpdated",
                new
                {
                    BillingId = billingId,
                    Status = status,
                    Source = "Billing",
                    Timestamp = DateTime.Now
                });

            await DashboardRefresh("Billing status updated.");
        }

        public async Task PaymentStatusUpdated(int reservationId, string status)
        {
            await _hubContext.Clients.All.SendAsync(
                "PaymentStatusUpdated",
                new
                {
                    ReservationId = reservationId,
                    Status = status,
                    Source = "Payment",
                    Timestamp = DateTime.Now
                });

            await ReservationStatusUpdated(reservationId, status);
        }

        public async Task CheckInStatusUpdated(int checkInId, string status)
        {
            await _hubContext.Clients.All.SendAsync(
                "CheckInStatusUpdated",
                new
                {
                    CheckInId = checkInId,
                    Status = status,
                    Source = "CheckIn",
                    Timestamp = DateTime.Now
                });

            await DashboardRefresh("Check-in status updated.");
        }
        public async Task HotelSettingsUpdated(int settingsId)
        {
            await _hubContext.Clients.All.SendAsync(
                "HotelSettingsUpdated",
                new
                {
                    SettingsId = settingsId,
                    Source = "HotelSettings",
                    Timestamp = DateTime.Now
                });

            await DashboardRefresh("Hotel settings updated.");
        }

        public async Task RoomTypeUpdated(int roomTypeId, string roomTypeName)
        {
            await _hubContext.Clients.All.SendAsync(
                "RoomTypeUpdated",
                new
                {
                    RoomTypeId = roomTypeId,
                    RoomTypeName = roomTypeName,
                    Source = "RoomType",
                    Timestamp = DateTime.Now
                });

            await DashboardRefresh("Room type updated.");
        }

    }
}