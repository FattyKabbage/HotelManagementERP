using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.LandingPage
{
    public class GuestReservationViewModel
    {
        // Guest Information

        [Required]
        public string FirstName { get; set; } = "";

        [Required]
        public string LastName { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string ContactNumber { get; set; } = "";

        public string? Address { get; set; }

        // Reservation Information

        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        public DateTime CheckOutDate { get; set; }

        [Required]
        public int Adults { get; set; }

        public int Children { get; set; }

        public bool SmokingPreference { get; set; }

        public string? PreferredBedType { get; set; }

        public string? PreferredViewType { get; set; }

        public string? SpecialRequest { get; set; }
    }
}