namespace HotelManagementERP.ViewModel.Reports
{
    public class ReportFilterViewModel
    {
        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string SearchTerm { get; set; } = "";

        public bool ExportPdf { get; set; }

        public bool ExportExcel { get; set; }

        public bool ExportCsv { get; set; }

        public string SortBy { get; set; } = "";

        public bool Descending { get; set; }
    }
}