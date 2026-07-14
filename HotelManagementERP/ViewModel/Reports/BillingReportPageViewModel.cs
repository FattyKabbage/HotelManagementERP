namespace HotelManagementERP.ViewModel.Reports
{
    public class BillingReportPageViewModel : ReportFilterViewModel
    {
        public List<BillingReportViewModel> Records { get; set; } = new();

        public decimal TotalCollected { get; set; }

        public int PaidTransactions { get; set; }

        public int PendingTransactions { get; set; }
    }
}