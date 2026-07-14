using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.Account
{
    public class ActivateAccountViewModel
    {
        [Required]
        public string UserId { get; set; } = "";

        [Required]
        public string EmailToken { get; set; } = "";

        [Required]
        public string PasswordToken { get; set; } = "";

        [Required]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8)]
        public string Password { get; set; } = "";

        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = "";
    }
}