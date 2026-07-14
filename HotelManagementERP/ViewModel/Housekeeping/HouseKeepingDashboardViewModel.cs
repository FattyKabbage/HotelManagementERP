namespace HotelManagementERP.ViewModel.Housekeeping
{
    public class HousekeepingDashboardViewModel
    {
        public List<HousekeepingTaskViewModel> Tasks { get; set; } = new();

        public int PendingInspection { get; set; }

        public int Cleaning { get; set; }

        public int Completed { get; set; }

        public int TotalTasks { get; set; }
    }
}