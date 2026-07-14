namespace HotelManagementERP.ViewModel.Billing
{
    public class BillingDashboardViewModel
    {
        public List<BillingViewModel> Billings { get; set; } = new();

        public int PendingPayments { get; set; }

        public int PaidToday { get; set; }

        public decimal TotalSalesToday { get; set; }

        public int CompletedTransactions { get; set; }
    }
}