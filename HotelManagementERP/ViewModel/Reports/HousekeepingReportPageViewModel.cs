namespace HotelManagementERP.ViewModel.Reports
{
    public class HousekeepingReportPageViewModel : ReportFilterViewModel
    {
        public List<HousekeepingReportViewModel> Records { get; set; } = new();

        public int CompletedTasks { get; set; }

        public int PendingTasks { get; set; }
    }
}