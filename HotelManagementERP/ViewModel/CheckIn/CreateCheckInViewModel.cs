using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.CheckIn
{
    public class CreateCheckInViewModel
    {
        [Required]
        public int GuestId { get; set; }

        [Required]
        public int RoomId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime ExpectedCheckOutDate { get; set; }
    }
}