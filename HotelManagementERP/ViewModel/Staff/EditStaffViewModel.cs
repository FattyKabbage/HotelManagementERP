using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelManagementERP.ViewModel.Staff
{
    public class EditStaffViewModel
    {
        public string Id { get; set; } = "";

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

        public bool IsActive { get; set; }

        public bool IsOnDuty { get; set; }
    }
}