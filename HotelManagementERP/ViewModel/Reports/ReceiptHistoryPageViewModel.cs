namespace HotelManagementERP.ViewModel.Reports
{
    public class ReceiptHistoryPageViewModel : ReportFilterViewModel
    {
        public List<ReceiptHistoryViewModel> Records { get; set; } = new();

        public decimal TotalCollected { get; set; }

        public int TotalReceipts { get; set; }
    }
}