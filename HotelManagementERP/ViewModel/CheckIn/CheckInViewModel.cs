namespace HotelManagementERP.ViewModel.CheckIn
{
    public class CheckInViewModel
    {
        public int Id { get; set; }

        public string GuestName { get; set; } = "";

        public string RoomNumber { get; set; } = "";

        public string CheckInType { get; set; } = "";

        public DateTime CheckInDate { get; set; }

        public DateTime ExpectedCheckOutDate { get; set; }

        public string Status { get; set; } = "";

        public string? CreatedBy { get; set; }

        // Calculated in controller
        public string RemainingTime { get; set; } = "";
    }
}