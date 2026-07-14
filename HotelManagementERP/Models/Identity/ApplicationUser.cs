using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.Models.Identity
{
    public class ApplicationUser : IdentityUser
    {
        [MaxLength(30)]
        public string EmployeeNo { get; set; } = "";

        [MaxLength(100)]
        public string FirstName { get; set; } = "";

        [MaxLength(100)]
        public string LastName { get; set; } = "";

        [MaxLength(255)]
        public string? Address { get; set; }

        public string? ProfilePicture { get; set; }

        public DateTime? HireDate { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsOnDuty { get; set; } = false;

        public DateTime? LastLogin { get; set; }

        public DateTime? LastLogout { get; set; }
        public DateTime? PasswordChangedDate { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        [MaxLength(100)]
        public string? CreatedBy { get; set; }

        [MaxLength(100)]
        public string? UpdatedBy { get; set; }

        public string FullName => $"{FirstName} {LastName}";
        public string? DeactivationReason { get; set; }

 

        public DateTime? DeactivatedDate { get; set; }

        public string? DeactivatedBy { get; set; }
    }
}