namespace HotelManagementERP.ViewModel.Billing
{
    public class BillingViewModel
    {
        public int CheckoutId { get; set; }

        public int CheckInId { get; set; }

        public string GuestName { get; set; } = "";

        public string RoomNumber { get; set; } = "";

        public decimal TotalAmount { get; set; }

        public string PaymentStatus { get; set; } = "";

        public DateTime BillingDate { get; set; }
    }
}