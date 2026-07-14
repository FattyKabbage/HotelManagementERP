namespace HotelManagementERP.ViewModel.Reports
{
    public class LateCheckoutReportPageViewModel : ReportFilterViewModel
    {
        public List<LateCheckoutReportViewModel> Records { get; set; } = new();

        public decimal TotalLateFees { get; set; }

        public int TotalLateCheckouts { get; set; }
    }
}