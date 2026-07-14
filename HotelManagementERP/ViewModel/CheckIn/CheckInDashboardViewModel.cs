namespace HotelManagementERP.ViewModel.CheckIn
{
    public class CheckInDashboardViewModel
    {
        public List<CheckInViewModel> CheckIns { get; set; } = new();

        public int TotalCheckedIn { get; set; }

        public int TodayCheckIns { get; set; }

        public int WalkInGuests { get; set; }

        public int ReservationGuests { get; set; }
    }
}