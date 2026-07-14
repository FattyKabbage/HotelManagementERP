namespace HotelManagementERP.ViewModel.Dashboard;

public class HousekeepingDashboardViewModel
{
    public DashboardFilterViewModel Filter { get; set; } = new();
    public List<DashboardKPIViewModel> KPIs { get; set; } = new();
    public List<BusinessInsightViewModel> Insights { get; set; } = new();
    public List<RecentActivityViewModel> RecentTasks { get; set; } = new();
    public List<RecentActivityViewModel> RoomsNeedingInspection { get; set; } = new();
    public List<QuickActionViewModel> QuickActions { get; set; } = new();
    public List<NotificationViewModel> Notifications { get; set; } = new();

    public ChartDataViewModel TaskStatusChart { get; set; } = new();
    public ChartDataViewModel RoomAvailabilityChart { get; set; } = new();
    public List<HousekeepingRoomDisplayViewModel> RoomDisplays { get; set; } = new();
}
