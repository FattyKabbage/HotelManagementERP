using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementERP.Models.Room
{
    public class RoomMaintenance
    {
        public int Id { get; set; }

        public int? RoomId { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string? Status { get; set; }

        public string? AssignedTo { get; set; }

        public decimal? Cost { get; set; }

        [ForeignKey(nameof(RoomId))]
        public Room? Room { get; set; }
    }
}