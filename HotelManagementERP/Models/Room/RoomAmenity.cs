namespace HotelManagementERP.Models.Room
{
    public class RoomAmenity
    {
        public int Id { get; set; }

        public string? AmenityName { get; set; }

        public string? Icon { get; set; }

        public ICollection<RoomAmenityAssignment>? RoomAmenityAssignments { get; set; }
    }
}