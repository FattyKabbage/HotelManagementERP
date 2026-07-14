namespace HotelManagementERP.ViewModel.UserManagement
{
    public class UserDetailsViewModel
    {
        public string Id { get; set; } = "";

        public string EmployeeNo { get; set; } = "";

        public string FirstName { get; set; } = "";

        public string LastName { get; set; } = "";

        public string FullName => $"{FirstName} {LastName}";

        public string Email { get; set; } = "";

        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        public DateTime? HireDate { get; set; }

        public string Role { get; set; } = "";

        public bool IsActive { get; set; }

        public bool IsOnDuty { get; set; }

        public string? ProfilePicture { get; set; }

        public DateTime? LastLogin { get; set; }

        public DateTime? LastLogout { get; set; }

        public string? DeactivationReason { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public string? UpdatedBy { get; set; }

        public string? DeactivatedBy { get; set; }

        public DateTime? DeactivatedDate { get; set; }
    }
}