namespace HotelManagementERP.ViewModel.Reservation
{
    public class ReservationDashboardViewModel
    {
        public List<ReservationViewModel> Reservations { get; set; } = new();

        public int TotalReservations { get; set; }

        public int PendingReservations { get; set; }

        public int ConfirmedReservations { get; set; }

        public int CheckedInReservations { get; set; }

        public int CheckedOutReservations { get; set; }

        public int CancelledReservations { get; set; }
    }
}