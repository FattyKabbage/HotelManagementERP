namespace HotelManagementERP.ViewModel.Reports
{
    public class CheckInReportPageViewModel : ReportFilterViewModel
    {
        public List<CheckInReportViewModel> Records { get; set; } = new();

        public int TotalCheckIns { get; set; }
    }
}