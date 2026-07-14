namespace HotelManagementERP.ViewModel.Housekeeping
{
    public class HousekeepingMonitorViewModel
    {
        public int TotalTasks { get; set; }
        public int PendingInspection { get; set; }
        public int Cleaning { get; set; }
        public int CompletedToday { get; set; }
        public int AvailableHousekeepers { get; set; }
        public int BusyHousekeepers { get; set; }
        public int CleaningRooms { get; set; }
        public int MaintenanceRooms { get; set; }
        public List<HousekeepingTaskViewModel> RecentTasks { get; set; } = new();
        public List<HousekeepingTaskViewModel> ActiveTasks { get; set; } = new();
        public List<HousekeeperStatusViewModel> Housekeepers { get; set; } = new();
        public List<HousekeepingRoomMonitorViewModel> Rooms { get; set; } = new();
    }

    public class HousekeeperStatusViewModel
    {
        public string Id { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public bool IsActive { get; set; }
        public bool IsOnDuty { get; set; }
        public int ActiveTaskCount { get; set; }
        public string CurrentRoom { get; set; } = "";
        public string CurrentTaskStatus { get; set; } = "";
    }

    public class HousekeepingRoomMonitorViewModel
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; } = "";
        public string RoomType { get; set; } = "";
        public string Status { get; set; } = "";
        public string ImagePath { get; set; } = "";
        public int Floor { get; set; }
    }
}