using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementERP.Models.Room
{
    public class RoomAmenityAssignment
    {
        public int Id { get; set; }

        public int? RoomId { get; set; }

        public int? AmenityId { get; set; }

        [ForeignKey(nameof(RoomId))]
        public Room? Room { get; set; }

        [ForeignKey(nameof(AmenityId))]
        public RoomAmenity? Amenity { get; set; }
    }
}