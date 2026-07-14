namespace HotelManagementERP.ViewModel.Reports
{
    public class CheckOutReportPageViewModel : ReportFilterViewModel
    {
        public List<CheckOutReportViewModel> Records { get; set; } = new();

        public int TotalCheckOuts { get; set; }

        public decimal TotalLateFees { get; set; }
    }
}