namespace HotelManagementERP.ViewModel.Housekeeping
{
    public class HousekeepingTaskViewModel
    {
        public int Id { get; set; }

        public int CheckInId { get; set; }

        public string GuestName { get; set; } = "";

        public string RoomNumber { get; set; } = "";

        public string AssignedHousekeeper { get; set; } = "";

        public DateTime AssignedDate { get; set; }

        public string Status { get; set; } = "";

        public bool HasDamage { get; set; }
    }
}