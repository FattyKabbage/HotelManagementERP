namespace HotelManagementERP.ViewModel.Dashboard;

public class DashboardFilterViewModel
{
    public string Range { get; set; } = "Today";
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    public DateTime FilterStart
    {
        get
        {
            if (StartDate.HasValue) return StartDate.Value.Date;

            return Range switch
            {
                "Yesterday" => DateTime.Today.AddDays(-1),
                "Last7Days" => DateTime.Today.AddDays(-6),
                "Last30Days" => DateTime.Today.AddDays(-29),
                "ThisMonth" => new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1),
                "LastMonth" => new DateTime(DateTime.Today.AddMonths(-1).Year, DateTime.Today.AddMonths(-1).Month, 1),
                _ => DateTime.Today
            };
        }
    }

    public DateTime FilterEnd
    {
        get
        {
            if (EndDate.HasValue) return EndDate.Value.Date.AddDays(1).AddTicks(-1);

            return Range switch
            {
                "Yesterday" => DateTime.Today.AddTicks(-1),
                "LastMonth" => new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddTicks(-1),
                _ => DateTime.Today.AddDays(1).AddTicks(-1)
            };
        }
    }
}