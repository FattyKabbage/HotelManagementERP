namespace HotelManagementERP.ViewModel.Reports
{
    public class ReservationReportViewModel : ReportFilterViewModel
    {
        public string ReservationNumber { get; set; } = "";
        public string GuestName { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string Status { get; set; } = "";
    }
}