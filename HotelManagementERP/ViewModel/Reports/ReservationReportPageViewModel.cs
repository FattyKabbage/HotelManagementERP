namespace HotelManagementERP.ViewModel.Reports
{
    public class ReservationReportPageViewModel : ReportFilterViewModel
    {
        public List<ReservationReportViewModel> Records { get; set; } = new();

        public int TotalReservations { get; set; }

        public int ConfirmedReservations { get; set; }

        public int CancelledReservations { get; set; }
    }
}