using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.Staff
{
    public class ResetPasswordViewModel
    {
        public string Id { get; set; } = "";

        [Required]
        public string NewPassword { get; set; } = "";

        [Required]
        [Compare(nameof(NewPassword))]
        public string ConfirmPassword { get; set; } = "";
        public DateTime? PasswordChangedDate { get; set; }
    }
}