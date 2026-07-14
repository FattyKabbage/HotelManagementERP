namespace HotelManagementERP.ViewModel.Reports
{
    public class RevenueReportPageViewModel : ReportFilterViewModel
    {
        public List<RevenueReportViewModel> Records { get; set; } = new();

        public decimal TotalRevenue { get; set; }

        public decimal TotalTax { get; set; }

        public decimal TotalServiceCharge { get; set; }

        public int TotalTransactions { get; set; }
    }
}