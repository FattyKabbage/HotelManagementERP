namespace HotelManagementERP.ViewModel.Reports
{
    public class RevenueReportViewModel : ReportFilterViewModel
    {
        public string ReceiptNumber { get; set; } = "";
        public string GuestName { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public decimal TotalAmount { get; set; }
        public DateTime? PaymentDate { get; set; }
    }
}