namespace HotelManagementERP.ViewModel.Dashboard;

public class AdminDashboardViewModel
{
    public DashboardFilterViewModel Filter { get; set; } = new();
    public List<DashboardKPIViewModel> ExecutiveKPIs { get; set; } = new();
    public List<DashboardKPIViewModel> OperationalKPIs { get; set; } = new();
    public List<DashboardKPIViewModel> ManagementKPIs { get; set; } = new();
    public ChartDataViewModel RevenueChart { get; set; } = new();
    public ChartDataViewModel OccupancyTrendChart { get; set; } = new();
    public ChartDataViewModel ReservationSourceChart { get; set; } = new();
    public ChartDataViewModel ReservationStatusChart { get; set; } = new();
    public ChartDataViewModel RoomTypeOccupancyChart { get; set; } = new();
    public ChartDataViewModel MonthlyRevenueChart { get; set; } = new();
    public ChartDataViewModel PaymentStatusChart { get; set; } = new();
    public List<BusinessInsightViewModel> BusinessInsights { get; set; } = new();
    public List<BusinessInsightViewModel> OperationalInsights { get; set; } = new();
    public List<NotificationViewModel> Notifications { get; set; } = new();
    public List<QuickActionViewModel> QuickActions { get; set; } = new();
    public List<RecentReservationViewModel> RecentReservations { get; set; } = new();
    public List<RecentActivityViewModel> RecentCheckIns { get; set; } = new();
    public List<RecentActivityViewModel> RecentCheckOuts { get; set; } = new();
    public List<RecentActivityViewModel> RecentBillings { get; set; } = new();
    public List<RecentActivityViewModel> RecentHousekeepingTasks { get; set; } = new();
}