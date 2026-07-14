namespace HotelManagementERP.ViewModel.UserManagement
{
    public class UserViewModel
    {
        public string Id { get; set; } = "";

        public string EmployeeNo { get; set; } = "";

        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public string? PhoneNumber { get; set; }

        public string Role { get; set; } = "";

        public bool IsActive { get; set; }

        public bool IsOnDuty { get; set; }

        public DateTime? LastLogin { get; set; }

        public string? ProfilePicture { get; set; }
    }
}