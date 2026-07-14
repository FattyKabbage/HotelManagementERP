namespace HotelManagementERP.ViewModel.Reports
{
    public class HousekeepingReportViewModel : ReportFilterViewModel
    {
        public string RoomNumber { get; set; } = "";
        public string Housekeeper { get; set; } = "";
        public string Status { get; set; } = "";
        public DateTime AssignedDate { get; set; }
    }
}