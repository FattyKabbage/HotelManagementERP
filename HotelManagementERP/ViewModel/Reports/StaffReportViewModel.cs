namespace HotelManagementERP.ViewModel.Reports
{
    public class StaffReportViewModel : ReportFilterViewModel
    {
        public string EmployeeNo { get; set; } = "";
        public string StaffName { get; set; } = "";
        public string Role { get; set; } = "";
        public bool IsActive { get; set; }
    }
}