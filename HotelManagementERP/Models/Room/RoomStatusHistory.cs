using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementERP.Models.Room
{
    public class RoomStatusHistory
    {
        public int Id { get; set; }

        public int? RoomId { get; set; }

        public string? OldStatus { get; set; }

        public string? NewStatus { get; set; }

        public string? ChangedBy { get; set; }

        public DateTime? ChangedDate { get; set; }

        public string? Remarks { get; set; }

        [ForeignKey(nameof(RoomId))]
        public Room? Room { get; set; }
    }
}