using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.Models.Room
{
    public class RoomType
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public string? Description { get; set; }

        public int MaxAdults { get; set; }

        public int MaxChildren { get; set; }

        public decimal? BaseRate { get; set; }

        public string? BedType { get; set; }

        public decimal? RoomSize { get; set; }

        public string? ViewType { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public ICollection<Room>? Rooms { get; set; }
    }
}