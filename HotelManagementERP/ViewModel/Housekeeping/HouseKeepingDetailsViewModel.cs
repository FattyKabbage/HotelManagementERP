namespace HotelManagementERP.ViewModel.Housekeeping
{
    public class HousekeepingDetailsViewModel
    {
        public int Id { get; set; }

        public int CheckInId { get; set; }

        public int GuestId { get; set; }

        public int RoomId { get; set; }

        public string GuestName { get; set; } = "";

        public string RoomNumber { get; set; } = "";

        public string AssignedHousekeeper { get; set; } = "";

        public DateTime AssignedDate { get; set; }

        public string Status { get; set; } = "";

        public bool HasDamage { get; set; }

        public string? Remarks { get; set; }

        public bool InspectionCompleted { get; set; }

        public DateTime? InspectionDate { get; set; }

        public string InspectionRemarks { get; set; } = "";
        public decimal DamageCharges { get; set; }
    }
}