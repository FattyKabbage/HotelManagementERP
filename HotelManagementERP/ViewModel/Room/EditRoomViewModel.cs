using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.Room
{
    public class EditRoomViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string RoomNumber { get; set; } = "";

        [Required]
        public int RoomTypeId { get; set; }

        [Range(1, 100)]
        public int Floor { get; set; }

        [Range(1, 20)]
        public int Capacity { get; set; }

        [Range(1, 100000)]
        public decimal Price { get; set; }

        [Required]
        public string Status { get; set; } = "";

        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsSmoking { get; set; }

        public bool IsActive { get; set; }

        public string? CurrentImagePath { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}