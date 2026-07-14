using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.Reservation
{
    public class EditReservationViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Guest is required.")]
        [Display(Name = "Guest")]
        public int GuestId { get; set; }

        [Required(ErrorMessage = "Room is required.")]
        [Display(Name = "Room")]
        public int RoomId { get; set; }

        [Required(ErrorMessage = "Check-in date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Check In")]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "Check-out date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Check Out")]
        public DateTime CheckOutDate { get; set; }

        [Range(1, 20, ErrorMessage = "Adults must be between 1 and 20.")]
        public int Adults { get; set; }

        [Range(0, 20, ErrorMessage = "Children must be between 0 and 20.")]
        public int Children { get; set; }

        [StringLength(500)]
        [Display(Name = "Special Request")]
        public string? SpecialRequest { get; set; }

        // Display only (not editable)
        public decimal TotalAmount { get; set; }

        // Display only
        public decimal DownPayment { get; set; }

        // Display only
        public string PaymentStatus { get; set; } = string.Empty;
    }
}