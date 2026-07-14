using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.Staff
{
    public class CreateStaffViewModel
    {

        public List<SelectListItem> Roles { get; set; } = new();
        [Required]
        public string FirstName { get; set; } = "";

        [Required]
        public string LastName { get; set; } = "";

        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string ContactNumber { get; set; } = "";

        public string Address { get; set; } = "";

        [Required]
        public string Role { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";

        [Required]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = "";
    }
}