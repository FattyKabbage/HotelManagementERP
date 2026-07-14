using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.LandingPage
{
    public class ReservationStatusSearchViewModel
    {
        [Required(ErrorMessage = "Reservation number is required.")]
        [StringLength(30, ErrorMessage = "Reservation number is too long.")]
        [RegularExpression(@"^RSV-[0-9]{14}$", ErrorMessage = "Enter a valid reservation number. Example: RSV-20260715123000")]
        public string ReservationNumber { get; set; } = "";

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(100, ErrorMessage = "Email address is too long.")]
        public string Email { get; set; } = "";

        public ReservationStatusResultViewModel? Result { get; set; }
    }

    public class ReservationStatusResultViewModel
    {
        public string ReservationNumber { get; set; } = "";
        public string GuestName { get; set; } = "";
        public string RoomType { get; set; } = "";
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string ReservationStatus { get; set; } = "";
        public string PaymentStatus { get; set; } = "";
        public decimal TotalAmount { get; set; }
        public decimal DownPayment { get; set; }
        public string CheckInReminder { get; set; } = "Please check in before 2:00 PM on your scheduled check-in date.";
    }
}