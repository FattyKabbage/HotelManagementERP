using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.LandingPage
{
    public class GuestReservationViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Check-in date is required.")]
        [DataType(DataType.Date)]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "Check-out date is required.")]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; }

        [Required(ErrorMessage = "Number of adults is required.")]
        [Range(1, 10, ErrorMessage = "Adults must be between 1 and 10.")]
        public int Adults { get; set; } = 1;

        [Required(ErrorMessage = "Number of children is required.")]
        [Range(0, 10, ErrorMessage = "Children must be between 0 and 10.")]
        public int Children { get; set; } = 0;

        public bool SmokingPreference { get; set; }

        [StringLength(50, ErrorMessage = "Preferred bed type is too long.")]
        public string? PreferredBedType { get; set; }

        [StringLength(50, ErrorMessage = "Preferred view type is too long.")]
        public string? PreferredViewType { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be 2 to 50 characters.")]
        [RegularExpression(@"^[A-Za-z\s.'-]+$", ErrorMessage = "First name may only contain letters and basic name symbols.")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be 2 to 50 characters.")]
        [RegularExpression(@"^[A-Za-z\s.'-]+$", ErrorMessage = "Last name may only contain letters and basic name symbols.")]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(100, ErrorMessage = "Email address is too long.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Contact number is required.")]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Contact number must contain exactly 10 digits.")]
        public string ContactNumber { get; set; } = "";

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(255, MinimumLength = 5, ErrorMessage = "Address must be 5 to 255 characters.")]
        public string Address { get; set; } = "";

        [StringLength(500, ErrorMessage = "Additional request must not exceed 500 characters.")]
        public string? SpecialRequest { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (CheckInDate.Date < DateTime.Today)
                yield return new ValidationResult("Check-in date cannot be in the past.", new[] { nameof(CheckInDate) });

            if (CheckOutDate.Date <= CheckInDate.Date)
                yield return new ValidationResult("Check-out date must be after check-in date.", new[] { nameof(CheckOutDate) });
        }
    }
}