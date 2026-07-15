namespace HotelManagementERP.ViewModel.Checkout
{
    public class CheckoutViewModel
    {
        public int Id { get; set; }
        public int CheckoutId { get; set; }

        public int CheckInId { get; set; }

        public string GuestName { get; set; } = "";

        public string RoomNumber { get; set; } = "";

        public string CheckoutType { get; set; } = "";

        public DateTime CheckInDate { get; set; }

        public DateTime ExpectedCheckOutDate { get; set; }

        public string RemainingTime { get; set; } = "";

        public bool IsDueToday { get; set; }

        public bool IsOverdue { get; set; }

        public string Status { get; set; } = "";
    }
}
