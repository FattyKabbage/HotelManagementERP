using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.Reservation
{
    public class CreateReservationViewModel
    {
        [Required]
        public int GuestId { get; set; }

        [Required]
        public int RoomId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; }

        [Range(1, 20)]
        public int Adults { get; set; }

        [Range(0, 20)]
        public int Children { get; set; }

        [StringLength(500)]
        public string? SpecialRequest { get; set; }

        public decimal TotalAmount { get; set; }
    }
}