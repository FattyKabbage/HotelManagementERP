namespace HotelManagementERP.ViewModel.LandingPage
{
    public class SearchRoomViewModel
    {
        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int Adults { get; set; }

        public int Children { get; set; }

        public int Rooms { get; set; } = 1;
    }
}