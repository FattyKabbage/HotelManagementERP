namespace HotelManagementERP.ViewModel.Checkout
{
    public class CheckoutDashboardViewModel
    {
        public List<CheckoutViewModel> Checkouts { get; set; } = new();

        public int TotalCheckedIn { get; set; }

        public int DueToday { get; set; }

        public int Overdue { get; set; }

        public int FutureCheckout { get; set; }
    }
}
