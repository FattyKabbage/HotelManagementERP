namespace HotelManagementERP.ViewModel.Guest
{
    public class GuestDashboardViewModel
    {
        public List<GuestViewModel> Guests { get; set; } = new();

        public int TotalGuests { get; set; }

        public int GuestsAddedToday { get; set; }

        public int GuestsAddedThisMonth { get; set; }
    }
}