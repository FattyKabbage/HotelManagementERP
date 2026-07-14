namespace HotelManagementERP.ViewModel.CheckIn
{
    public class CheckInDetailsViewModel
    {
        public int Id { get; set; }

        // Guest
        public string GuestName { get; set; } = "";
        public string ContactNumber { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";

        // Room
        public string RoomNumber { get; set; } = "";
        public string RoomType { get; set; } = "";
        public string Floor { get; set; } = "";

        // Reservation
        public string? ReservationNumber { get; set; }
        public string CheckInType { get; set; } = "";
        public string? ReservationSource { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public string? SpecialRequest { get; set; }

        // Stay
        public DateTime CheckInDate { get; set; }
        public DateTime ExpectedCheckOutDate { get; set; }
        public DateTime? ActualCheckOutDate { get; set; }
        public string Status { get; set; } = "";

        // Audit
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }

    };


}
