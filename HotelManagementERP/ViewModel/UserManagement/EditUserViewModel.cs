using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.UserManagement
{
    public class EditUserViewModel
    {
        public string Id { get; set; } = "";

        [Required]
        public string EmployeeNo { get; set; } = "";

        [Required]
        public string FirstName { get; set; } = "";

        [Required]
        public string LastName { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        public DateTime? HireDate { get; set; }

        [Required]
        public string Role { get; set; } = "";

        public List<SelectListItem> Roles { get; set; } = new();
    }
}