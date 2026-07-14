namespace HotelManagementERP.ViewModel.Reservation
{
    public class ReservationViewModel
    {
        public int Id { get; set; }

        public string ReservationNumber { get; set; } = "";

        public string GuestName { get; set; } = "";

        public string RoomNumber { get; set; } = "";

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public int Adults { get; set; }

        public int Children { get; set; }

        public string Status { get; set; } = "";

        public decimal TotalAmount { get; set; }

        public decimal DownPayment { get; set; }

        public string PaymentStatus { get; set; } = "";

        public DateTime? PaymentDate { get; set; }

        public DateTime PaymentDueDate { get; set; }

        public string ReservationSource { get; set; } = "";

        public DateTime CreatedDate { get; set; }
    }
}