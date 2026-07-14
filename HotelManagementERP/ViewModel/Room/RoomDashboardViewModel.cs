namespace HotelManagementERP.ViewModel.Room
{
    public class RoomDashboardViewModel
    {
        public List<RoomViewModel> Rooms { get; set; } = new();

        public int TotalRooms { get; set; }

        public int AvailableRooms { get; set; }

        public int OccupiedRooms { get; set; }

        public int ReservedRooms { get; set; }

        public int CleaningRooms { get; set; }

        public int MaintenanceRooms { get; set; }
    }
}