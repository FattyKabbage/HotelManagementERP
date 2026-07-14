namespace HotelManagementERP.ViewModel.Staff
{
    public class StaffDashboardViewModel
    {
        public List<StaffViewModel> Staffs { get; set; } = new();

        public int TotalEmployees { get; set; }

        public int ActiveEmployees { get; set; }

        public int OnDutyEmployees { get; set; }

        public int InactiveEmployees { get; set; }
    }
}