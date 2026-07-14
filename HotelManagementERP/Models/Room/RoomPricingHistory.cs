using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementERP.Models.Room
{
    public class RoomPricingHistory
    {
        public int Id { get; set; }

        public int? RoomId { get; set; }

        public decimal? OldPrice { get; set; }

        public decimal? NewPrice { get; set; }

        public DateTime? EffectiveDate { get; set; }

        public string? ChangedBy { get; set; }

        [ForeignKey(nameof(RoomId))]
        public Room? Room { get; set; }
    }
}