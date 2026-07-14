namespace HotelManagementERP.ViewModel.Reports
{
    public class LateCheckoutReportViewModel : ReportFilterViewModel
    {
        public string GuestName { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public DateTime ExpectedCheckout { get; set; }
        public DateTime ActualCheckout { get; set; }
        public decimal LateFee { get; set; }
    }
}