namespace HotelManagementERP.ViewModel.Reports
{
    public class OccupancyReportViewModel : ReportFilterViewModel
    {
        public string RoomNumber { get; set; } = "";
        public string RoomType { get; set; } = "";
        public string Status { get; set; } = "";
    }
}