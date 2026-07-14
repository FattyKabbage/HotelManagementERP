using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.Room
{
    public class CreateRoomViewModel
    {
        [Required]
        public string RoomNumber { get; set; } = "";

        [Required]
        public int RoomTypeId { get; set; }

        [Required(ErrorMessage =
            "Floor is required.")]
        public int Floor { get; set; }

        public bool IsSmoking { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}