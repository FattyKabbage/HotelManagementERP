namespace HotelManagementERP.ViewModel.Staff
{
    public class StaffViewModel
    {
        public string Id { get; set; } = "";
        public string EmployeeNo { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "";
        public string Email { get; set; } = "";
        public string ContactNumber { get; set; } = "";
        public bool IsActive { get; set; }
        public bool IsOnDuty { get; set; }
        public DateTime? LastLogin { get; set; }
    }
}