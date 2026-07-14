namespace HotelManagementERP.ViewModel.Reports
{
    public class CheckOutReportViewModel : ReportFilterViewModel
    {
        public string GuestName { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public DateTime CheckOutDate { get; set; }
    }
}