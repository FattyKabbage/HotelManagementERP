namespace HotelManagementERP.ViewModel.Reports
{
    public class BillingReportViewModel : ReportFilterViewModel
    {
        public string ReceiptNumber { get; set; } = "";
        public string GuestName { get; set; } = "";
        public string PaymentMethod { get; set; } = "";
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; } = "";
        public DateTime? PaymentDate { get; set; }
    }
}