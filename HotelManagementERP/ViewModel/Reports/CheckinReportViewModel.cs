namespace HotelManagementERP.ViewModel.Reports
{
    public class CheckInReportViewModel : ReportFilterViewModel
    {
        public string GuestName { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public DateTime CheckInDate { get; set; }
    }
}