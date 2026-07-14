namespace HotelManagementERP.ViewModel.Reports
{
    public class StaffReportPageViewModel : ReportFilterViewModel
    {
        public List<StaffReportViewModel> Records { get; set; } = new();

        public int TotalEmployees { get; set; }

        public int ActiveEmployees { get; set; }

        public int InactiveEmployees { get; set; }
    }
}