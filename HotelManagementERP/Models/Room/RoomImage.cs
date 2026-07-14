using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementERP.Models.Room
{
    public class RoomImage
    {
        public int Id { get; set; }

        public int? RoomId { get; set; }

        public string? ImagePath { get; set; }

        public string? Caption { get; set; }

        public bool? IsPrimary { get; set; }

        [ForeignKey(nameof(RoomId))]
        public Room? Room { get; set; }
    }
}