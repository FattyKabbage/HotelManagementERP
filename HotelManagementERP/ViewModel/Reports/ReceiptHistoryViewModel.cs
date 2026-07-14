namespace HotelManagementERP.ViewModel.Reports
{
    public class ReceiptHistoryViewModel : ReportFilterViewModel
    {
        public string ReceiptNumber { get; set; } = "";
        public string GuestName { get; set; } = "";
        public decimal TotalAmount { get; set; }
        public DateTime? PaymentDate { get; set; }
        public int BillingId { get; set; }
    }
}