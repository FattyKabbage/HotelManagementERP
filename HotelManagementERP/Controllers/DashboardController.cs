using HotelManagementERP.Data;
using HotelManagementERP.ViewModel.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementERP.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        if (User.IsInRole("Manager") || User.IsInRole("SuperAdmin")) return RedirectToAction(nameof(Admin));
        if (User.IsInRole("Receptionist")) return RedirectToAction(nameof(Receptionist));
        if (User.IsInRole("Housekeeping")) return RedirectToAction(nameof(Housekeeping));
        return RedirectToAction("AccessDenied", "Account");
    }

    [Authorize(Roles = "Admin,SuperAdmin,Manager")]
    [HttpGet]
    public async Task<IActionResult> Admin(string range = "Today", DateTime? startDate = null, DateTime? endDate = null)
    {
        var (from, to) = GetRange(range, startDate, endDate);
        var filter = new DashboardFilterViewModel { Range = range, StartDate = startDate, EndDate = endDate };
        var days = Math.Max(1, (to.Date - from.Date).Days);

        var roomSnapshot = await _context.Rooms.AsNoTracking()
            .Where(x => x.IsActive)
            .GroupBy(x => 1)
            .Select(g => new { Total = g.Count(), Occupied = g.Count(x => x.Status == "Occupied") })
            .FirstOrDefaultAsync();

        var totalRooms = roomSnapshot?.Total ?? 0;
        var occupiedRooms = roomSnapshot?.Occupied ?? 0;
        var occupancyRate = totalRooms == 0 ? 0 : (decimal)occupiedRooms / totalRooms * 100;

        var revenueByDay = await _context.Billings.AsNoTracking()
        .Where(x => x.PaymentStatus == "Paid" && x.PaymentDate.HasValue && x.PaymentDate.Value >= from && x.PaymentDate.Value < to)
        .GroupBy(x => x.PaymentDate.Value.Date)
        .Select(g => new { Date = g.Key, Total = g.Sum(x => x.TotalAmount) })
        .ToListAsync();

        var revenue = revenueByDay.Sum(x => x.Total);
        var avgDailyRevenue = revenue / days;

        var pendingPayments = await _context.Reservations.AsNoTracking()
            .CountAsync(x => x.CreatedDate >= from && x.CreatedDate < to && x.PaymentStatus != "Paid");

        var activeGuests = await _context.CheckIns.AsNoTracking()
            .CountAsync(x => x.Status == "CheckedIn");

        var topRoomType = await _context.Reservations.AsNoTracking()
            .Where(x => x.CreatedDate >= from && x.CreatedDate < to && x.Room != null && x.Room.RoomType != null)
            .GroupBy(x => x.Room!.RoomType!.Name)
            .Select(g => new { Name = g.Key, Revenue = g.Sum(x => x.TotalAmount) })
            .OrderByDescending(x => x.Revenue)
            .Select(x => x.Name)
            .FirstOrDefaultAsync();

        var leastOccupied = await _context.Rooms.AsNoTracking()
            .Where(x => x.IsActive && x.RoomType != null)
            .GroupBy(x => x.RoomType!.Name)
            .Select(g => new { Name = g.Key, Total = g.Count(), Occupied = g.Count(x => x.Status == "Occupied") })
            .Select(x => new { x.Name, Rate = x.Total == 0 ? 0 : (decimal)x.Occupied / x.Total * 100 })
            .OrderBy(x => x.Rate)
            .Select(x => x.Name)
            .FirstOrDefaultAsync();

        var mostRequestedView = await _context.Reservations.AsNoTracking()
            .Where(x => x.CreatedDate >= from && x.CreatedDate < to && x.Room != null && x.Room.RoomType != null)
            .GroupBy(x => x.Room!.RoomType!.ViewType)
            .Select(g => new { Value = g.Key ?? "Unknown", Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Select(x => x.Value)
            .FirstOrDefaultAsync();

        var mostRequestedBed = await _context.Reservations.AsNoTracking()
            .Where(x => x.CreatedDate >= from && x.CreatedDate < to && x.Room != null && x.Room.RoomType != null)
            .GroupBy(x => x.Room!.RoomType!.BedType)
            .Select(g => new { Value = g.Key ?? "Unknown", Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Select(x => x.Value)
            .FirstOrDefaultAsync();

        var mostCancelledRoomType = await _context.Reservations.AsNoTracking()
            .Where(x => x.CreatedDate >= from && x.CreatedDate < to && x.Status == "Cancelled" && x.Room != null && x.Room.RoomType != null)
            .GroupBy(x => x.Room!.RoomType!.Name)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Select(x => x.Name)
            .FirstOrDefaultAsync();

        var avgLeadTime = await _context.Reservations.AsNoTracking()
            .Where(x => x.CreatedDate >= from && x.CreatedDate < to)
            .Select(x => (double?)EF.Functions.DateDiffDay(x.CreatedDate, x.CheckInDate))
            .AverageAsync() ?? 0;

        var revenueChart = BuildDateChart("Revenue Trend", from, to, revenueByDay.ToDictionary(x => x.Date.Date, x => x.Total));
        var occupancyChart = new ChartDataViewModel { Title = "Occupancy Trend" };

        for (var date = from.Date; date < to.Date; date = date.AddDays(1))
        {
            occupancyChart.Labels.Add(date.ToString("MMM dd"));
            occupancyChart.Values.Add(occupancyRate);
        }

        var recentReservations = await _context.Reservations.AsNoTracking()
            .OrderByDescending(x => x.CreatedDate)
            .Select(x => new RecentReservationViewModel
            {
                ReservationNo = x.ReservationNumber,
                Guest = x.Guest != null ? x.Guest.FirstName + " " + x.Guest.LastName : "-",
                Room = x.Room != null ? x.Room.RoomNumber : "-",
                Status = x.Status,
                CheckIn = x.CheckInDate
            })
            .Take(20)
            .ToListAsync();
        var reservationStatus = await _context.Reservations.AsNoTracking()
    .Where(x => x.CreatedDate >= from && x.CreatedDate < to)
    .GroupBy(x => x.Status)
    .Select(g => new { Label = g.Key, Value = g.Count() })
    .OrderByDescending(x => x.Value)
    .ToListAsync();

        var model = new AdminDashboardViewModel
        {
            ReservationStatusChart = new ChartDataViewModel
            {
                Title = "Reservation Status",
                Labels = reservationStatus.Select(x => x.Label).ToList(),
                Values = reservationStatus.Select(x => (decimal)x.Value).ToList()
            },

            Filter = filter,
            ExecutiveKPIs = new()
            {
                Kpi("Total Revenue", $"₱{revenue:N2}", "bi-cash-stack", "success", $"₱{avgDailyRevenue:N2} average daily"),
                Kpi("Occupancy Rate", $"{occupancyRate:N1}%", "bi-house-door", "primary", $"{occupiedRooms:N0} of {totalRooms:N0} rooms occupied"),
                Kpi("Pending Payments", pendingPayments.ToString("N0"), "bi-credit-card", "warning", "Reservations needing payment follow-up"),
                Kpi("Active Check-Ins", activeGuests.ToString("N0"), "bi-box-arrow-in-right", "info", "Current in-house guests")
            },
            RevenueChart = revenueChart,
            OccupancyTrendChart = occupancyChart,
            BusinessInsights = new()
            {
                Insight("Top Room Type", topRoomType ?? "N/A", "bi-star", "success"),
                Insight("Least Occupied Type", leastOccupied ?? "N/A", "bi-graph-down", "danger"),
                Insight("Most Requested View", mostRequestedView ?? "N/A", "bi-eye", "info"),
                Insight("Most Requested Bed", mostRequestedBed ?? "N/A", "bi-heart", "secondary"),
                Insight("Average Lead Time", $"{Math.Round(avgLeadTime, 1):N1} days", "bi-clock-history", "primary"),
                Insight("Most Cancelled Type", mostCancelledRoomType ?? "N/A", "bi-x-octagon", "danger")
            },
            QuickActions = BuildOperationsQuickActions(),
            RecentReservations = recentReservations
        };

        return View(model);
    }

    [Authorize(Roles = "Receptionist")]
    [HttpGet]
    public async Task<IActionResult> Receptionist(string range = "Today", DateTime? startDate = null, DateTime? endDate = null)
    {
        var (from, to) = GetRange(range, startDate, endDate);
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var filter = new DashboardFilterViewModel { Range = range, StartDate = startDate, EndDate = endDate };

        var arrivalsToday = await _context.Reservations.AsNoTracking()
            .CountAsync(x => x.Status == "Confirmed" && x.CheckInDate >= today && x.CheckInDate < tomorrow);

        var departuresToday = await _context.CheckIns.AsNoTracking()
            .CountAsync(x => x.ExpectedCheckOutDate >= today && x.ExpectedCheckOutDate < tomorrow && x.Status == "CheckedIn");

        var walkInsToday = await _context.CheckIns.AsNoTracking()
            .CountAsync(x => x.CheckInDate >= today && x.CheckInDate < tomorrow && x.CheckInType == "WalkIn");

        var pendingPayments = await _context.Reservations.AsNoTracking()
            .CountAsync(x => x.CreatedDate >= from && x.CreatedDate < to && x.PaymentStatus != "Paid");

        var todayArrivals = await _context.Reservations.AsNoTracking()
            .Where(x => x.Status == "Confirmed" && x.CheckInDate >= today && x.CheckInDate < tomorrow)
            .OrderBy(x => x.CheckInDate)
            .Select(x => new RecentActivityViewModel
            {
                Title = x.Guest != null ? x.Guest.FirstName + " " + x.Guest.LastName : "Guest",
                Subtitle = x.Room != null ? x.Room.RoomNumber : "Room",
                Status = x.Status,
                Date = x.CheckInDate.ToString("yyyy-MM-dd")
            })
            .Take(20)
            .ToListAsync();

        var todayDepartures = await _context.CheckIns.AsNoTracking()
            .Where(x => x.ExpectedCheckOutDate >= today && x.ExpectedCheckOutDate < tomorrow && x.Status == "CheckedIn")
            .OrderBy(x => x.ExpectedCheckOutDate)
            .Select(x => new RecentActivityViewModel
            {
                Title = x.Guest != null ? x.Guest.FirstName + " " + x.Guest.LastName : "Guest",
                Subtitle = x.Room != null ? x.Room.RoomNumber : "Room",
                Status = "Due Out",
                Date = x.ExpectedCheckOutDate.ToString("yyyy-MM-dd")
            })
            .Take(20)
            .ToListAsync();

        var paymentFollowUps = await _context.Reservations.AsNoTracking()
            .Where(x => x.CreatedDate >= from && x.CreatedDate < to && x.PaymentStatus != "Paid")
            .OrderByDescending(x => x.CreatedDate)
            .Select(x => new RecentActivityViewModel
            {
                Title = x.Guest != null ? x.Guest.FirstName + " " + x.Guest.LastName : "Guest",
                Subtitle = x.Room != null ? x.Room.RoomNumber : "Room",
                Status = x.PaymentStatus,
                Date = x.CreatedDate.ToString("yyyy-MM-dd")
            })
            .Take(20)
            .ToListAsync();

        var recentReservations = await _context.Reservations.AsNoTracking()
            .OrderByDescending(x => x.CreatedDate)
            .Select(x => new RecentActivityViewModel
            {
                Title = x.Guest != null ? x.Guest.FirstName + " " + x.Guest.LastName : "Guest",
                Subtitle = x.Room != null ? x.Room.RoomNumber : "Room",
                Status = x.Status,
                Date = x.CreatedDate.ToString("yyyy-MM-dd")
            })
            .Take(20)
            .ToListAsync();

        var model = new ReceptionistDashboardViewModel
        {
            Filter = filter,
            KPIs = new()
        {
            Kpi("Arrivals Today", arrivalsToday.ToString("N0"), "bi-person-plus", "primary", "Confirmed check-ins today"),
            Kpi("Departures Today", departuresToday.ToString("N0"), "bi-person-dash", "warning", "Expected check-outs today"),
            Kpi("Walk-In Guests", walkInsToday.ToString("N0"), "bi-door-open", "success", "Walk-in arrivals today"),
            Kpi("Pending Payments", pendingPayments.ToString("N0"), "bi-credit-card", "danger", "Reservations needing payment")
        },
            TodayArrivals = todayArrivals,
            TodayDepartures = todayDepartures,
            PaymentFollowUps = paymentFollowUps,
            RecentReservations = recentReservations,
            QuickActions = new()
        {
            new(){Title="Reservations",Icon="bi-calendar-plus",Controller="Reservation",Action="Index",Color="primary"},
            new(){Title="Check In",Icon="bi-box-arrow-in-right",Controller="CheckIn",Action="Index",Color="success"},
            new(){Title="Check Out",Icon="bi-box-arrow-right",Controller="Checkout",Action="Index",Color="warning"},
            new(){Title="Billing",Icon="bi-cash-stack",Controller="Billing",Action="Index",Color="secondary"}
        }
        };

        return View(model);
    }

    [Authorize(Roles = "Housekeeping")]
    [HttpGet]
    public async Task<IActionResult> Housekeeping(string range = "Today", DateTime? startDate = null, DateTime? endDate = null)
    {
        var (from, to) = GetRange(range, startDate, endDate);
        var filter = new DashboardFilterViewModel { Range = range, StartDate = startDate, EndDate = endDate };

        var cleaningQueue = await _context.HousekeepingTasks.AsNoTracking()
            .CountAsync(x => x.Status == "Pending" || x.Status == "Cleaning");

        var inspectionQueue = await _context.HousekeepingTasks.AsNoTracking()
            .CountAsync(x => x.Status == "Inspection" || !x.InspectionCompleted);

        var completedTasks = await _context.HousekeepingTasks.AsNoTracking()
            .CountAsync(x => x.Status == "Completed" && x.AssignedDate >= from && x.AssignedDate < to);

        var assignedRooms = await _context.Rooms.AsNoTracking()
            .CountAsync(x => x.IsActive && x.Status == "Occupied");

        var recentTasks = await _context.HousekeepingTasks.AsNoTracking()
            .OrderByDescending(x => x.AssignedDate)
            .Select(x => new RecentActivityViewModel
            {
                Title = x.Room != null ? x.Room.RoomNumber : "Room",
                Subtitle = x.Room != null && x.Room.RoomType != null ? x.Room.RoomType.Name : "Room Type",
                Status = x.Status,
                Date = x.AssignedDate.ToString("yyyy-MM-dd")
            })
            .Take(20)
            .ToListAsync();

        var inspectionRooms = await _context.HousekeepingTasks.AsNoTracking()
            .Where(x => x.Status == "Inspection" || !x.InspectionCompleted)
            .OrderByDescending(x => x.AssignedDate)
            .Select(x => new RecentActivityViewModel
            {
                Title = x.Room != null ? x.Room.RoomNumber : "Room",
                Subtitle = x.Room != null && x.Room.RoomType != null ? x.Room.RoomType.Name : "Room Type",
                Status = x.Status,
                Date = x.AssignedDate.ToString("yyyy-MM-dd")
            })
            .Take(20)
            .ToListAsync();

        var roomDisplays = await _context.Rooms.AsNoTracking()
            .Where(x => x.IsActive && (x.Status == "Occupied" || x.Status == "Available"))
            .OrderBy(x => x.Floor)
            .ThenBy(x => x.RoomNumber)
            .Select(x => new HousekeepingRoomDisplayViewModel
            {
                Id = x.Id,
                RoomNumber = x.RoomNumber,
                RoomType = x.RoomType != null ? x.RoomType.Name : "Room Type",
                Status = x.Status,
                ImagePath = x.ImagePath ?? "",
                Floor = x.Floor,
                Capacity = x.RoomType != null ? x.RoomType.MaxAdults + x.RoomType.MaxChildren : 0,
              
            })
            .Take(12)
            .ToListAsync();

        var model = new HousekeepingDashboardViewModel
        {
            Filter = filter,
            KPIs = new()
        {
            Kpi("Cleaning Queue", cleaningQueue.ToString("N0"), "bi-brush", "primary", "Rooms waiting or in cleaning"),
            Kpi("Assigned Rooms", assignedRooms.ToString("N0"), "bi-door-open", "success", "Occupied rooms requiring service"),
            Kpi("Inspection Queue", inspectionQueue.ToString("N0"), "bi-search", "warning", "Rooms needing review"),
            Kpi("Completed Tasks", completedTasks.ToString("N0"), "bi-check-circle", "secondary", "Finished within selected period")
        },
            RecentTasks = recentTasks,
            RoomsNeedingInspection = inspectionRooms,
            RoomDisplays = roomDisplays
        };

        return View(model);
    }


    private static ChartDataViewModel BuildDateChart(string title, DateTime from, DateTime to, Dictionary<DateTime, decimal> source)
    {
        var chart = new ChartDataViewModel { Title = title };

        for (var date = from.Date; date < to.Date; date = date.AddDays(1))
        {
            chart.Labels.Add(date.ToString("MMM dd"));
            chart.Values.Add(source.TryGetValue(date.Date, out var value) ? value : 0);
        }

        return chart;
    }

    private static DashboardKPIViewModel Kpi(string title, string value, string icon, string color, string description)
    {
        return new DashboardKPIViewModel { Title = title, Value = value, Icon = icon, Color = color, Description = description };
    }

    private static BusinessInsightViewModel Insight(string title, string value, string icon, string color)
    {
        return new BusinessInsightViewModel { Title = title, Value = value, Icon = icon, Color = color };
    }

    private static List<QuickActionViewModel> BuildOperationsQuickActions()
    {
        return new()
        {
            new(){Title="Rooms",Icon="bi-door-open",Controller="Room",Action="Index",Color="success"},
            new(){Title="Check In",Icon="bi-box-arrow-in-right",Controller="CheckIn",Action="Index",Color="info"},
            new(){Title="Check Out",Icon="bi-box-arrow-right",Controller="Checkout",Action="Index",Color="warning"},
            new(){Title="Billing",Icon="bi-cash-stack",Controller="Billing",Action="Index",Color="secondary"}
        };
    }

    private static (DateTime from, DateTime to) GetRange(string range, DateTime? startDate, DateTime? endDate)
    {
        return range switch
        {
            "Yesterday" => (DateTime.Today.AddDays(-1), DateTime.Today),
            "Last7Days" => (DateTime.Today.AddDays(-6), DateTime.Today.AddDays(1)),
            "Last30Days" => (DateTime.Today.AddDays(-29), DateTime.Today.AddDays(1)),
            "ThisMonth" => (new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today.AddDays(1)),
            "LastMonth" => (new DateTime(DateTime.Today.AddMonths(-1).Year, DateTime.Today.AddMonths(-1).Month, 1), new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)),
            "Custom" => (startDate ?? DateTime.Today, (endDate ?? startDate ?? DateTime.Today).AddDays(1)),
            _ => (DateTime.Today, DateTime.Today.AddDays(1))
        };
    }
}