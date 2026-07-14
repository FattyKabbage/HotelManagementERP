using ClosedXML.Excel;
using HotelManagementERP.Data;
using HotelManagementERP.Models.Identity;
using HotelManagementERP.Services.Export;
using HotelManagementERP.ViewModel.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin,Manager")]
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IExportService _exportService;

        public ReportController(
         ApplicationDbContext context,
         UserManager<ApplicationUser> userManager,
         IExportService exportService)
        {
            _context = context;
            _userManager = userManager;
            _exportService = exportService;
        }


        // DASHBOARD


        public async Task<IActionResult> Index()
        {
            var model = new ReportDashboardViewModel
            {
                TotalReservations = await _context.Reservations.CountAsync(),
                TotalCheckIns = await _context.CheckIns.CountAsync(),
                TotalCheckOuts = await _context.Checkouts.CountAsync(),
                TotalBillings = await _context.Billings.CountAsync(),
                TotalRevenue = await _context.Billings
                    .Where(x => x.PaymentStatus == "Paid")
                    .SumAsync(x => (decimal?)x.TotalAmount) ?? 0
            };

            return View(model);
        }

        // FINANCIAL REPORTS

        public async Task<IActionResult> Revenue(RevenueReportPageViewModel model)
        {
            var query = _context.Billings
                .Include(x => x.Checkout)
                    .ThenInclude(x => x.Guest)
                .Include(x => x.Checkout)
                    .ThenInclude(x => x.Room)
                .Where(x => x.PaymentStatus == "Paid")
                .AsQueryable();

            if (model.StartDate.HasValue)
                query = query.Where(x => x.PaymentDate >= model.StartDate.Value);

            if (model.EndDate.HasValue)
                query = query.Where(x => x.PaymentDate <= model.EndDate.Value.AddDays(1).AddSeconds(-1));

            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                model.SearchTerm = model.SearchTerm.Trim();

                query = query.Where(x =>
                    x.ReceiptNumber.Contains(model.SearchTerm) ||
                    x.Checkout!.Guest!.FirstName.Contains(model.SearchTerm) ||
                    x.Checkout.Guest.LastName.Contains(model.SearchTerm) ||
                    x.Checkout.Room!.RoomNumber.Contains(model.SearchTerm));
            }

            var records = await query
                .OrderByDescending(x => x.PaymentDate)
                .Select(x => new RevenueReportViewModel
                {
                    ReceiptNumber = x.ReceiptNumber,
                    GuestName = x.Checkout!.Guest!.FirstName + " " + x.Checkout.Guest.LastName,
                    RoomNumber = x.Checkout.Room!.RoomNumber,
                    TotalAmount = x.TotalAmount,
                    PaymentDate = x.PaymentDate
                })
                .ToListAsync();

            model.Records = records;
            model.TotalRevenue = records.Sum(x => x.TotalAmount);
            model.TotalTransactions = records.Count;
            model.TotalTax = await query.SumAsync(x => (decimal?)x.TaxAmount) ?? 0;
            model.TotalServiceCharge = await query.SumAsync(x => (decimal?)x.ServiceChargeAmount) ?? 0;

            return View(model);
        }
        //Billing
        public async Task<IActionResult> Billing(BillingReportPageViewModel model)
        {
            var query = _context.Billings
                .Include(x => x.Checkout)
                    .ThenInclude(x => x.Guest)
                .Include(x => x.Checkout)
                    .ThenInclude(x => x.Room)
                .AsQueryable();

            if (model.StartDate.HasValue)
                query = query.Where(x => x.PaymentDate >= model.StartDate.Value);

            if (model.EndDate.HasValue)
                query = query.Where(x => x.PaymentDate <= model.EndDate.Value.AddDays(1).AddSeconds(-1));

            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                var search = model.SearchTerm.Trim();

                query = query.Where(x =>
                    x.ReceiptNumber.Contains(search) ||
                    (x.Checkout != null &&
                     x.Checkout.Guest != null &&
                     (x.Checkout.Guest.FirstName.Contains(search) ||
                      x.Checkout.Guest.LastName.Contains(search))) ||
                    (x.Checkout != null &&
                     x.Checkout.Room != null &&
                     x.Checkout.Room.RoomNumber.Contains(search)));
            }

            model.Records = await query
                .OrderByDescending(x => x.PaymentDate)
                .Select(x => new BillingReportViewModel
                {
                    ReceiptNumber = x.ReceiptNumber,
                    GuestName = x.Checkout != null && x.Checkout.Guest != null
                        ? x.Checkout.Guest.FirstName + " " + x.Checkout.Guest.LastName
                        : "",
                    PaymentMethod = x.PaymentMethod,
                    TotalAmount = x.TotalAmount,
                    PaymentStatus = x.PaymentStatus,
                    PaymentDate = x.PaymentDate
                })
                .ToListAsync();

            model.TotalCollected = model.Records
                .Where(x => x.PaymentStatus == "Paid")
                .Sum(x => x.TotalAmount);

            model.PaidTransactions = model.Records.Count(x => x.PaymentStatus == "Paid");
            model.PendingTransactions = model.Records.Count(x => x.PaymentStatus == "Pending");

            return View(model);
        }

        //rrecipt
        public async Task<IActionResult> ReceiptHistory(ReceiptHistoryPageViewModel model)
        {
            var query = _context.Billings
                .Include(x => x.Checkout)
                 .ThenInclude(x => x.Guest)
                .Where(x => x.PaymentStatus == "Paid")
                .AsQueryable();

            if (model.StartDate.HasValue)
                query = query.Where(x => x.PaymentDate >= model.StartDate.Value);

            if (model.EndDate.HasValue)
                query = query.Where(x => x.PaymentDate <= model.EndDate.Value.AddDays(1).AddSeconds(-1));

            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                var search = model.SearchTerm.Trim();

                query = query.Where(x =>
                    x.ReceiptNumber.Contains(search) ||
                    (x.Checkout != null &&
                     x.Checkout.Guest != null &&
                     (x.Checkout.Guest.FirstName.Contains(search) ||
                      x.Checkout.Guest.LastName.Contains(search))));
            }

            //model.Records = await query
            //    .OrderByDescending(x => x.PaymentDate)
            //    .Select(x => new ReceiptHistoryViewModel
            //    {
            //        ReceiptNumber = x.ReceiptNumber,
            //        GuestName = x.Checkout != null && x.Checkout.Guest != null
            //            ? x.Checkout.Guest.FirstName + " " + x.Checkout.Guest.LastName
            //            : "",
            //        TotalAmount = x.TotalAmount,
            //        PaymentDate = x.PaymentDate
            //    })
            //    .ToListAsync();
            model.Records = await query
                .OrderByDescending(x => x.PaymentDate)
                .Select(x => new ReceiptHistoryViewModel
                {
                    BillingId = x.Id,
                    ReceiptNumber = x.ReceiptNumber,
                    GuestName = x.Checkout != null && x.Checkout.Guest != null
                        ? x.Checkout.Guest.FirstName + " " + x.Checkout.Guest.LastName
                        : "",
                    TotalAmount = x.TotalAmount,
                    PaymentDate = x.PaymentDate
                })
                .ToListAsync();

            model.TotalCollected = model.Records.Sum(x => x.TotalAmount);
            model.TotalReceipts = model.Records.Count;

            return View(model);
        }

        // OPERATIONAL REPORTS

        //reservation
        public async Task<IActionResult> Reservation(ReservationReportPageViewModel model)
        {
            var query = _context.Reservations
                .Include(x => x.Guest)
                .Include(x => x.Room)
                .AsQueryable();

            if (model.StartDate.HasValue)
                query = query.Where(x => x.CheckInDate >= model.StartDate.Value);

            if (model.EndDate.HasValue)
                query = query.Where(x => x.CheckInDate <= model.EndDate.Value.AddDays(1).AddSeconds(-1));

            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                var search = model.SearchTerm.Trim();

                query = query.Where(x =>
                    x.ReservationNumber.Contains(search) ||
                    (x.Guest != null &&
                        (x.Guest.FirstName.Contains(search) ||
                         x.Guest.LastName.Contains(search))) ||
                    (x.Room != null &&
                        x.Room.RoomNumber.Contains(search)));
            }

            model.Records = await query
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new ReservationReportViewModel
                {
                    ReservationNumber = x.ReservationNumber,
                    GuestName = x.Guest != null
                        ? x.Guest.FirstName + " " + x.Guest.LastName
                        : "",
                    RoomNumber = x.Room != null
                        ? x.Room.RoomNumber
                        : "",
                    CheckInDate = x.CheckInDate,
                    CheckOutDate = x.CheckOutDate,
                    Status = x.Status
                })
                .ToListAsync();

            model.TotalReservations = model.Records.Count;
            model.ConfirmedReservations = model.Records.Count(x => x.Status == "Confirmed");
            model.CancelledReservations = model.Records.Count(x => x.Status == "Cancelled");

            return View(model);
        }

        //occupancy
        public async Task<IActionResult> Occupancy(OccupancyReportPageViewModel model)
        {
            var query = _context.Rooms
                .Include(x => x.RoomType)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                var search = model.SearchTerm.Trim();

                query = query.Where(x =>
                    x.RoomNumber.Contains(search) ||
                    x.RoomType.Name.Contains(search) ||
                    x.Status.Contains(search));
            }

            model.Records = await query
                .OrderBy(x => x.RoomNumber)
                .Select(x => new OccupancyReportViewModel
                {
                    RoomNumber = x.RoomNumber,
                    RoomType = x.RoomType.Name,
                    Status = x.Status
                })
                .ToListAsync();

            model.OccupiedRooms = model.Records.Count(x => x.Status == "Occupied");
            model.VacantRooms = model.Records.Count(x => x.Status == "Available");

            var totalRooms = model.Records.Count;

            model.OccupancyRate = totalRooms == 0
                ? 0
                : (decimal)model.OccupiedRooms / totalRooms * 100;

            return View(model);
        }

        //chicken
        public async Task<IActionResult> CheckIn(CheckInReportPageViewModel model)
        {
            var query = _context.CheckIns
                .Include(x => x.Guest)
                .Include(x => x.Room)
                .AsQueryable();

            if (model.StartDate.HasValue)
                query = query.Where(x => x.CheckInDate >= model.StartDate.Value);

            if (model.EndDate.HasValue)
                query = query.Where(x => x.CheckInDate <= model.EndDate.Value.AddDays(1).AddSeconds(-1));

            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                var search = model.SearchTerm.Trim();

                query = query.Where(x =>
                    (x.Guest != null &&
                        (x.Guest.FirstName.Contains(search) ||
                         x.Guest.LastName.Contains(search))) ||
                    (x.Room != null &&
                        x.Room.RoomNumber.Contains(search)));
            }

            model.Records = await query
                .OrderByDescending(x => x.CheckInDate)
                .Select(x => new CheckInReportViewModel
                {
                    GuestName = x.Guest != null
                        ? x.Guest.FirstName + " " + x.Guest.LastName
                        : "",
                    RoomNumber = x.Room != null
                        ? x.Room.RoomNumber
                        : "",
                    CheckInDate = x.CheckInDate
                })
                .ToListAsync();

            model.TotalCheckIns = model.Records.Count;

            return View(model);
        }

        //checkout
        public async Task<IActionResult> CheckOut(CheckOutReportPageViewModel model)
        {
            var query = _context.Checkouts
                .Include(x => x.Guest)
                .Include(x => x.Room)
                .AsQueryable();

            if (model.StartDate.HasValue)
                query = query.Where(x => x.ActualCheckOutDate >= model.StartDate.Value);

            if (model.EndDate.HasValue)
                query = query.Where(x => x.ActualCheckOutDate <= model.EndDate.Value.AddDays(1).AddSeconds(-1));

            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                var search = model.SearchTerm.Trim();

                query = query.Where(x =>
                    (x.Guest != null &&
                        (x.Guest.FirstName.Contains(search) ||
                         x.Guest.LastName.Contains(search))) ||
                    (x.Room != null &&
                        x.Room.RoomNumber.Contains(search)));
            }

            model.Records = await query
                .OrderByDescending(x => x.ActualCheckOutDate)
                .Select(x => new CheckOutReportViewModel
                {
                    GuestName = x.Guest != null
                        ? x.Guest.FirstName + " " + x.Guest.LastName
                        : "",
                    RoomNumber = x.Room != null
                        ? x.Room.RoomNumber
                        : "",
                    CheckOutDate = x.ActualCheckOutDate
                })
                .ToListAsync();

            model.TotalCheckOuts = model.Records.Count;
            model.TotalLateFees = await query.SumAsync(x => (decimal?)x.LateCheckoutFee) ?? 0;

            return View(model);
        }

        //housekeeping
        public async Task<IActionResult> Housekeeping(HousekeepingReportPageViewModel model)
        {
            var query = _context.HousekeepingTasks
                .Include(x => x.Room)
                .AsQueryable();

            if (model.StartDate.HasValue)
                query = query.Where(x => x.CreatedDate >= model.StartDate.Value);

            if (model.EndDate.HasValue)
                query = query.Where(x => x.CreatedDate <= model.EndDate.Value.AddDays(1).AddSeconds(-1));

            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                var search = model.SearchTerm.Trim();

                query = query.Where(x =>
                (x.Room != null ? x.Room.RoomNumber.Contains(search) : false) ||
                (x.AssignedHousekeeperName != null && x.AssignedHousekeeperName.Contains(search)) ||
                x.Status.Contains(search));
                        }

            model.Records = await query
                .OrderByDescending(x => x.AssignedDate)
                .Select(x => new HousekeepingReportViewModel
                {
                    RoomNumber = x.Room != null ? x.Room.RoomNumber : "",
                    Housekeeper = x.AssignedHousekeeperName ?? "",
                    AssignedDate = x.AssignedDate,
                    Status = x.Status,
                    
                })
                .ToListAsync();

            model.CompletedTasks = model.Records.Count(x => x.Status == "Completed");
            model.PendingTasks = model.Records.Count(x => x.Status != "Completed");

            return View(model);
        }

        //late
        public async Task<IActionResult> LateCheckout(LateCheckoutReportPageViewModel model)
        {
            var query = _context.Checkouts
                .Include(x => x.Guest)
                .Include(x => x.Room)
                .Where(x => x.LateCheckoutFee > 0)
                .AsQueryable();

            if (model.StartDate.HasValue)
                query = query.Where(x => x.ActualCheckOutDate >= model.StartDate.Value);

            if (model.EndDate.HasValue)
                query = query.Where(x => x.ActualCheckOutDate <= model.EndDate.Value.AddDays(1).AddSeconds(-1));

            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                var search = model.SearchTerm.Trim();

                query = query.Where(x =>
                    (x.Guest != null &&
                        (x.Guest.FirstName.Contains(search) ||
                         x.Guest.LastName.Contains(search))) ||
                    (x.Room != null &&
                        x.Room.RoomNumber.Contains(search)));
            }

            model.Records = await query
                .OrderByDescending(x => x.ActualCheckOutDate)
                .Select(x => new LateCheckoutReportViewModel
                {
                    GuestName = x.Guest != null
                        ? x.Guest.FirstName + " " + x.Guest.LastName
                        : "",
                    RoomNumber = x.Room != null
                        ? x.Room.RoomNumber
                        : "",
                    ExpectedCheckout = x.ExpectedCheckOutDate,
                    ActualCheckout = x.ActualCheckOutDate,
                    LateFee = x.LateCheckoutFee
                })
                .ToListAsync();

            model.TotalLateCheckouts = model.Records.Count;
            model.TotalLateFees = model.Records.Sum(x => x.LateFee);

            return View(model);
        }


        // EMPLOYEE REPORTS
        //staff
        public async Task<IActionResult> Staff(StaffReportPageViewModel model)
        {
            var users = _userManager.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(model.SearchTerm))
            {
                var search = model.SearchTerm.Trim();

                users = users.Where(x =>
                    x.EmployeeNo.Contains(search) ||
                    x.FirstName.Contains(search) ||
                    x.LastName.Contains(search) ||
                    x.Email!.Contains(search));
            }

            model.Records = await users
                .OrderBy(x => x.LastName)
                .ThenBy(x => x.FirstName)
                .Select(x => new StaffReportViewModel
                {
                    EmployeeNo = x.EmployeeNo,
                    StaffName = x.FirstName + " " + x.LastName,
                    Role = "",
                    IsActive = x.IsActive
                })
                .ToListAsync();

            var allUsers = await _userManager.Users.ToListAsync();

            foreach (var user in allUsers)
            {
                var record = model.Records.FirstOrDefault(x => x.EmployeeNo == user.EmployeeNo);

                if (record == null)
                    continue;

                var roles = await _userManager.GetRolesAsync(user);

                record.Role = roles.FirstOrDefault() ?? "";
            }

            model.TotalEmployees = model.Records.Count;
            model.ActiveEmployees = model.Records.Count(x => x.IsActive);
            model.InactiveEmployees = model.Records.Count(x => !x.IsActive);

            return View(model);
        }

        // EXPORT
        [HttpGet]
        public async Task<IActionResult> ExportRevenue(string format, DateTime? startDate, DateTime? endDate, string searchTerm = "")
        {
            var headers = new List<string> { "Receipt", "Guest", "Room", "Total", "Payment Date" };
            var rows = await GetRevenueRows(startDate, endDate, searchTerm);

            return ExportReport(format, "Revenue Report", "Revenue_Report", headers, rows);
        }

        [HttpGet]
        public async Task<IActionResult> ExportBilling(string format, DateTime? startDate, DateTime? endDate, string searchTerm = "")
        {
            var headers = new List<string> { "Receipt", "Guest", "Payment Method", "Total", "Status", "Payment Date" };
            var rows = await GetBillingRows(startDate, endDate, searchTerm);

            return ExportReport(format, "Billing Report", "Billing_Report", headers, rows);
        }

        [HttpGet]
        public async Task<IActionResult> ExportReservation(string format, DateTime? startDate, DateTime? endDate, string searchTerm = "")
        {
            var headers = new List<string> { "Reservation No.", "Guest", "Room", "Check-In", "Check-Out", "Status" };
            var rows = await GetReservationRows(startDate, endDate, searchTerm);

            return ExportReport(format, "Reservation Report", "Reservation_Report", headers, rows);
        }

        [HttpGet]
        public async Task<IActionResult> ExportCheckIn(string format, DateTime? startDate, DateTime? endDate, string searchTerm = "")
        {
            var headers = new List<string> { "Guest", "Room", "Check-In Date" };
            var rows = await GetCheckInRows(startDate, endDate, searchTerm);

            return ExportReport(format, "Check-In Report", "CheckIn_Report", headers, rows);
        }

        [HttpGet]
        public async Task<IActionResult> ExportCheckOut(string format, DateTime? startDate, DateTime? endDate, string searchTerm = "")
        {
            var headers = new List<string> { "Guest", "Room", "Check-Out Date", "Late Fee" };
            var rows = await GetCheckOutRows(startDate, endDate, searchTerm);

            return ExportReport(format, "Check-Out Report", "CheckOut_Report", headers, rows);
        }

        private FileResult ExportReport(string format, string title, string filename, List<string> headers, List<List<object>> rows)
        {
            format = format?.ToLower() ?? "excel";

            return format switch
            {
                "pdf" => ExportPdfFile(title, filename, headers, rows),
                "csv" => ExportCsvFile(filename, headers, rows),
                _ => ExportExcelFile(title, filename, headers, rows)
            };
        }

        private async Task<List<List<object>>> GetRevenueRows(DateTime? startDate, DateTime? endDate, string searchTerm)
        {
            var query = _context.Billings
                .AsNoTracking()
                .Include(x => x.Checkout)
                    .ThenInclude(x => x!.Guest)
                .Include(x => x.Checkout)
                    .ThenInclude(x => x!.Room)
                .Where(x => x.PaymentStatus == "Paid")
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(x => x.PaymentDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(x => x.PaymentDate <= endDate.Value.AddDays(1).AddSeconds(-1));

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.Trim();

                query = query.Where(x =>
                    x.ReceiptNumber.Contains(search) ||
                    x.Checkout!.Guest!.FirstName.Contains(search) ||
                    x.Checkout.Guest.LastName.Contains(search) ||
                    x.Checkout.Room!.RoomNumber.Contains(search));
            }

            var data = await query
                .OrderByDescending(x => x.PaymentDate)
                .Select(x => new
                {
                    x.ReceiptNumber,
                    GuestName = x.Checkout!.Guest!.FirstName + " " + x.Checkout.Guest.LastName,
                    RoomNumber = x.Checkout.Room!.RoomNumber,
                    x.TotalAmount,
                    x.PaymentDate
                })
                .ToListAsync();

            return data.Select(x => new List<object>
    {
        x.ReceiptNumber,
        x.GuestName,
        x.RoomNumber,
        x.TotalAmount.ToString("N2"),
        x.PaymentDate?.ToString("MMM dd, yyyy hh:mm tt") ?? "-"
    }).ToList();
        }

        private async Task<List<List<object>>> GetBillingRows(DateTime? startDate, DateTime? endDate, string searchTerm)
        {
            var query = _context.Billings
                .AsNoTracking()
                .Include(x => x.Checkout)
                    .ThenInclude(x => x!.Guest)
                .Include(x => x.Checkout)
                    .ThenInclude(x => x!.Room)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(x => x.PaymentDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(x => x.PaymentDate <= endDate.Value.AddDays(1).AddSeconds(-1));

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.Trim();

                query = query.Where(x =>
                    x.ReceiptNumber.Contains(search) ||
                    x.Checkout!.Guest!.FirstName.Contains(search) ||
                    x.Checkout.Guest.LastName.Contains(search) ||
                    x.Checkout.Room!.RoomNumber.Contains(search));
            }

            var data = await query
                .OrderByDescending(x => x.PaymentDate)
                .Select(x => new
                {
                    x.ReceiptNumber,
                    GuestName = x.Checkout!.Guest!.FirstName + " " + x.Checkout.Guest.LastName,
                    x.PaymentMethod,
                    x.TotalAmount,
                    x.PaymentStatus,
                    x.PaymentDate
                })
                .ToListAsync();

            return data.Select(x => new List<object>
    {
        x.ReceiptNumber,
        x.GuestName,
        string.IsNullOrWhiteSpace(x.PaymentMethod) ? "-" : x.PaymentMethod,
        x.TotalAmount.ToString("N2"),
        x.PaymentStatus,
        x.PaymentDate?.ToString("MMM dd, yyyy hh:mm tt") ?? "-"
    }).ToList();
        }

        private async Task<List<List<object>>> GetReservationRows(DateTime? startDate, DateTime? endDate, string searchTerm)
        {
            var query = _context.Reservations
                .AsNoTracking()
                .Include(x => x.Guest)
                .Include(x => x.Room)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(x => x.CheckInDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(x => x.CheckInDate <= endDate.Value.AddDays(1).AddSeconds(-1));

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.Trim();

                query = query.Where(x =>
                    x.ReservationNumber.Contains(search) ||
                    x.Guest!.FirstName.Contains(search) ||
                    x.Guest.LastName.Contains(search) ||
                    x.Room!.RoomNumber.Contains(search));
            }

            var data = await query
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new
                {
                    x.ReservationNumber,
                    GuestName = x.Guest!.FirstName + " " + x.Guest.LastName,
                    RoomNumber = x.Room!.RoomNumber,
                    x.CheckInDate,
                    x.CheckOutDate,
                    x.Status
                })
                .ToListAsync();

            return data.Select(x => new List<object>
    {
        x.ReservationNumber,
        x.GuestName,
        x.RoomNumber,
        x.CheckInDate.ToString("MMM dd, yyyy"),
        x.CheckOutDate.ToString("MMM dd, yyyy"),
        x.Status
    }).ToList();
        }

        private async Task<List<List<object>>> GetCheckInRows(DateTime? startDate, DateTime? endDate, string searchTerm)
        {
            var query = _context.CheckIns
                .AsNoTracking()
                .Include(x => x.Guest)
                .Include(x => x.Room)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(x => x.CheckInDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(x => x.CheckInDate <= endDate.Value.AddDays(1).AddSeconds(-1));

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.Trim();

                query = query.Where(x =>
                    x.Guest!.FirstName.Contains(search) ||
                    x.Guest.LastName.Contains(search) ||
                    x.Room!.RoomNumber.Contains(search));
            }

            var data = await query
                .OrderByDescending(x => x.CheckInDate)
                .Select(x => new
                {
                    GuestName = x.Guest!.FirstName + " " + x.Guest.LastName,
                    RoomNumber = x.Room!.RoomNumber,
                    x.CheckInDate
                })
                .ToListAsync();

            return data.Select(x => new List<object>
    {
        x.GuestName,
        x.RoomNumber,
        x.CheckInDate.ToString("MMM dd, yyyy hh:mm tt")
    }).ToList();
        }

        private async Task<List<List<object>>> GetCheckOutRows(DateTime? startDate, DateTime? endDate, string searchTerm)
        {
            var query = _context.Checkouts
                .AsNoTracking()
                .Include(x => x.Guest)
                .Include(x => x.Room)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(x => x.ActualCheckOutDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(x => x.ActualCheckOutDate <= endDate.Value.AddDays(1).AddSeconds(-1));

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.Trim();

                query = query.Where(x =>
                    x.Guest!.FirstName.Contains(search) ||
                    x.Guest.LastName.Contains(search) ||
                    x.Room!.RoomNumber.Contains(search));
            }

            var data = await query
                .OrderByDescending(x => x.ActualCheckOutDate)
                .Select(x => new
                {
                    GuestName = x.Guest!.FirstName + " " + x.Guest.LastName,
                    RoomNumber = x.Room!.RoomNumber,
                    x.ActualCheckOutDate,
                    x.LateCheckoutFee
                })
                .ToListAsync();

            return data.Select(x => new List<object>
    {
        x.GuestName,
        x.RoomNumber,
        x.ActualCheckOutDate.ToString("MMM dd, yyyy hh:mm tt"),
        x.LateCheckoutFee.ToString("N2")
    }).ToList();
        }



        //pdf
        private FileResult ExportExcelFile(
         string worksheet,
         string filename,
         List<string> headers,
         List<List<object>> rows)
        {
            var workbook = _exportService.CreateWorkbook(
                worksheet,
                headers,
                rows);

            var file = _exportService.ExportToExcel(workbook);

            return File(
                file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"{filename}_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        private FileResult ExportPdfFile(
            string title,
            string filename,
            List<string> headers,
            List<List<object>> rows)
        {
            var file = _exportService.ExportToPdf(
                title,
                headers,
                rows);

            return File(
                file,
                "application/pdf",
                $"{filename}_{DateTime.Now:yyyyMMddHHmmss}.pdf");
        }

        private FileResult ExportCsvFile(
            string filename,
            List<string> headers,
            List<List<object>> rows)
        {
            var file = _exportService.ExportToCsv(
                headers,
                rows);

            return File(
                file,
                "text/csv",
                $"{filename}_{DateTime.Now:yyyyMMddHHmmss}.csv");
        }

      
    }
}