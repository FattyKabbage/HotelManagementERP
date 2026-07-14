namespace HotelManagementERP.ViewModel.UserManagement
{
    public class UserDashboardViewModel
    {
        public List<UserViewModel> Users { get; set; } = new();

        public int TotalUsers { get; set; }

        public int ActiveUsers { get; set; }

        public int InactiveUsers { get; set; }

        public int OnDutyUsers { get; set; }
    }
}