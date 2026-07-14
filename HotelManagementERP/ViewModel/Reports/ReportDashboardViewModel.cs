namespace HotelManagementERP.ViewModel.Reports
{
    public class ReportDashboardViewModel : ReportFilterViewModel
    {
        public int TotalReports { get; set; } = 10;

        public int TotalReservations { get; set; }

        public int TotalCheckIns { get; set; }

        public int TotalCheckOuts { get; set; }

        public int TotalBillings { get; set; }

        public decimal TotalRevenue { get; set; }
    }
}