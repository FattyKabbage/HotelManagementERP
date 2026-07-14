namespace HotelManagementERP.ViewModel.Reports
{
    public class OccupancyReportPageViewModel : ReportFilterViewModel
    {
        public List<OccupancyReportViewModel> Records { get; set; } = new();

        public int OccupiedRooms { get; set; }

        public int VacantRooms { get; set; }

        public decimal OccupancyRate { get; set; }
    }
}