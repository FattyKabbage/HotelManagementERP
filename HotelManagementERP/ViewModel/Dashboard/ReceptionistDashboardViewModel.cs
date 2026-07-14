namespace HotelManagementERP.ViewModel.Dashboard;

public class ReceptionistDashboardViewModel
{
    public DashboardFilterViewModel Filter { get; set; } = new();
    public List<DashboardKPIViewModel> KPIs { get; set; } = new();
    public ChartDataViewModel OccupancyTrend { get; set; } = new();
    public ChartDataViewModel ReservationStatusChart { get; set; } = new();
    public List<BusinessInsightViewModel> Insights { get; set; } = new();
    public List<RecentActivityViewModel> RecentReservations { get; set; } = new();
    public List<RecentActivityViewModel> RecentCheckIns { get; set; } = new();
    public List<RecentActivityViewModel> RecentCheckOuts { get; set; } = new();
    public List<QuickActionViewModel> QuickActions { get; set; } = new();
    public List<NotificationViewModel> Notifications { get; set; } = new();
    public List<RecentActivityViewModel> TodayArrivals { get; set; } = new();
    public List<RecentActivityViewModel> TodayDepartures { get; set; } = new();
    public List<RecentActivityViewModel> PaymentFollowUps { get; set; } = new();
}
