namespace HotelManagementERP.ViewModel.Reservation
{
    public class AssignRoomViewModel
    {
        public int ReservationId { get; set; }

        public string ReservationNumber { get; set; } = "";

        public string GuestName { get; set; } = "";

        public int DesiredRoomId { get; set; }

        public string DesiredRoomNumber { get; set; } = "";

        public string DesiredRoomType { get; set; } = "";

        public decimal ReservedPrice { get; set; }

        public bool DesiredRoomAvailable { get; set; }

        public int SelectedRoomId { get; set; }

        public List<SelectRoomViewModel> ReservedRoom { get; set; } = new();

        public List<SelectRoomViewModel> SameRoomType { get; set; } = new();

        public List<SelectRoomViewModel> UpgradedRooms { get; set; } = new();
    }
}