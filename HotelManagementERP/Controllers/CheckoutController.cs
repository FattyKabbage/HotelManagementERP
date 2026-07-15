
using HotelManagementERP.Data;
using HotelManagementERP.Models.CheckIn;
using HotelManagementERP.Models.Housekeeping;
using HotelManagementERP.Models.Identity;
using HotelManagementERP.Services.Realtime;
using HotelManagementERP.ViewModel.Checkout;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin,Manager,Receptionist")]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public CheckoutController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IRealtimeNotifier realtimeNotifier)
        {
            _context = context;
            _userManager = userManager;
            _realtimeNotifier = realtimeNotifier;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string searchTerm = "", string filter = "All")
        {
            var now = DateTime.Now;
            var today = DateTime.Today;

            var query = _context.Checkouts
                .Include(x => x.Guest)
                .Include(x => x.Room)
                .Where(x =>
                    x.Status != "Billing" &&
                    x.Status != "Completed" &&
                    x.PaymentStatus != "Paid")
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var search = searchTerm.Trim();

                query = query.Where(x =>
                    x.Guest!.FirstName.Contains(search) ||
                    x.Guest.LastName.Contains(search) ||
                    x.Room!.RoomNumber.Contains(search));
            }

            switch (filter)
            {
                case "Today":
                    query = query.Where(x => x.ExpectedCheckOutDate.Date == today);
                    break;

                case "Overdue":
                    query = query.Where(x => x.ExpectedCheckOutDate < now);
                    break;

                case "Future":
                    query = query.Where(x => x.ExpectedCheckOutDate.Date > today);
                    break;

                case "ReadyForBilling":
                    query = query.Where(x => x.Status == "ReadyForBilling");
                    break;

                case "Pending":
                    query = query.Where(x => x.Status == "Pending");
                    break;

                case "Housekeeping":
                    query = query.Where(x =>
                        x.Status == "Housekeeping" ||
                        x.Status == "WaitingInspection");
                    break;
            }

            var checkouts = await query
                .OrderBy(x =>
                    x.Status == "ReadyForBilling" ? 0 :
                    x.Status == "Pending" ||
                    x.Status == "Housekeeping" ||
                    x.Status == "WaitingInspection" ? 1 :
                    x.ExpectedCheckOutDate >= now ? 2 : 3)
                .ThenBy(x => x.ExpectedCheckOutDate)
                .ThenBy(x => x.CreatedDate)
                .ToListAsync();

            var dashboardQuery = _context.Checkouts
                .AsNoTracking()
                .Where(x =>
                    x.Status != "Billing" &&
                    x.Status != "Completed" &&
                    x.PaymentStatus != "Paid");

            var model = new CheckoutDashboardViewModel
            {
                Checkouts = checkouts.Select(x => new CheckoutViewModel
                {
                    Id = x.Id,
                    CheckoutId = x.Id,
                    CheckInId = x.CheckInId,
                    GuestName = $"{x.Guest!.FirstName} {x.Guest.LastName}",
                    RoomNumber = x.Room!.RoomNumber,
                    CheckoutType = x.CheckoutType,
                    CheckInDate = x.CheckInDate,
                    ExpectedCheckOutDate = x.ExpectedCheckOutDate,
                    RemainingTime = GetRemainingTime(x.ExpectedCheckOutDate),
                    IsDueToday = x.ExpectedCheckOutDate.Date == today,
                    IsOverdue = x.ExpectedCheckOutDate < now,
                    Status = x.Status
                }).ToList(),

                TotalCheckedIn = await dashboardQuery.CountAsync(),
                DueToday = await dashboardQuery.CountAsync(x => x.ExpectedCheckOutDate.Date == today),
                Overdue = await dashboardQuery.CountAsync(x => x.ExpectedCheckOutDate < now),
                FutureCheckout = await dashboardQuery.CountAsync(x => x.ExpectedCheckOutDate.Date > today)
            };

            ViewBag.SearchTerm = searchTerm;
            ViewBag.Filter = filter;

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int checkInId)
        {
            var checkIn = await _context.CheckIns
                .Include(x => x.Room)
                .Include(x => x.Guest)
                .Include(x => x.Reservation)
                .FirstOrDefaultAsync(x => x.Id == checkInId);

            if (checkIn == null)
                return NotFound();

            var checkout = await _context.Checkouts
                .FirstOrDefaultAsync(x => x.CheckInId == checkIn.Id);

            if (checkout == null)
            {
                var now = DateTime.Now;
                var roomCharge = checkIn.Room?.Price ?? 0;
                var lateFee = await CalculateLateCheckoutFee(checkIn);

                checkout = new Models.Checkout.Checkout
                {
                    CheckInId = checkIn.Id,
                    GuestId = checkIn.GuestId,
                    RoomId = checkIn.RoomId,
                    ReservationId = checkIn.ReservationId,
                    CheckInDate = checkIn.CheckInDate,
                    ExpectedCheckOutDate = checkIn.ExpectedCheckOutDate,
                    ActualCheckOutDate = now,
                    CheckoutType = checkIn.CheckInType,
                    RoomCharge = roomCharge,
                    LateCheckoutFee = lateFee,
                    OtherCharges = 0,
                    DamageCharges = 0,
                    TotalCharge = roomCharge + lateFee,
                    PaymentStatus = "Pending",
                    Status = "Pending",
                    CreatedDate = now,
                    CreatedBy = User.Identity?.Name
                };

                _context.Checkouts.Add(checkout);

                checkIn.Status = "CheckedOut";
                checkIn.ActualCheckOutDate = now;
                checkIn.UpdatedDate = now;
                checkIn.UpdatedBy = User.Identity?.Name;

                if (checkIn.Room != null)
                {
                    checkIn.Room.Status = "Cleaning";
                    checkIn.Room.UpdatedDate = now;
                }

                await _context.SaveChangesAsync();
              

                await _realtimeNotifier.CheckInStatusUpdated(
                    checkIn.Id,
                    checkIn.Status);

                await _realtimeNotifier.CheckoutStatusUpdated(
                    checkout.Id,
                    checkout.Status);

                if (checkIn.Room != null)
                {
                    await _realtimeNotifier.RoomStatusUpdated(
                        checkIn.Room.Id,
                        checkIn.Room.RoomNumber,
                        checkIn.Room.Status);
                }

                if (checkIn.ReservationId.HasValue)
                {
                    await _realtimeNotifier.ReservationStatusUpdated(
                        checkIn.ReservationId.Value,
                        "CheckedOut");
                }
            }

            return RedirectToAction(nameof(Details), new { id = checkout.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var checkout = await _context.Checkouts
                .FirstOrDefaultAsync(x => x.Id == id);

            if (checkout == null)
                return NotFound();

            var checkIn = await _context.CheckIns
                .Include(x => x.Guest)
                .Include(x => x.Room)
                    .ThenInclude(x => x.RoomType)
                .Include(x => x.Reservation)
                .FirstOrDefaultAsync(x => x.Id == checkout.CheckInId);

            if (checkIn == null)
                return NotFound();

            var housekeepingTask = await _context.HousekeepingTasks
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync(x => x.CheckoutId == checkout.Id);

            var model = new CheckoutDetailsViewModel
            {
                CheckoutId = checkout.Id,
                Id = checkIn.Id,
                CheckInId = checkIn.Id,
                GuestId = checkIn.GuestId,
                RoomId = checkIn.RoomId,
                ReservationId = checkIn.ReservationId,

                GuestName = $"{checkIn.Guest!.FirstName} {checkIn.Guest.LastName}",
                ContactNumber = checkIn.Guest.ContactNumber,
                Email = checkIn.Guest.Email,
                Address = checkIn.Guest.Address,

                RoomNumber = checkIn.Room!.RoomNumber,
                RoomType = checkIn.Room.RoomType?.Name ?? "",
                Floor = checkIn.Room.Floor.ToString(),
                RoomStatus = checkIn.Room.Status,

                ReservationNumber = checkIn.Reservation?.ReservationNumber,
                CheckoutType = checkout.CheckoutType,
                ReservationSource = checkIn.Reservation?.ReservationSource,
                Adults = checkIn.Reservation?.Adults ?? 0,
                Children = checkIn.Reservation?.Children ?? 0,
                SpecialRequest = checkIn.Reservation?.SpecialRequest,

                CheckInDate = checkout.CheckInDate,
                ExpectedCheckOutDate = checkout.ExpectedCheckOutDate,
                ActualCheckOutDate = checkout.ActualCheckOutDate,
                RemainingTime = GetRemainingTime(checkout.ExpectedCheckOutDate),
                IsOverdue = DateTime.Now > checkout.ExpectedCheckOutDate,

                RoomCharge = checkout.RoomCharge,
                LateCheckoutFee = checkout.LateCheckoutFee,
                DamageCharges = housekeepingTask?.DamageCharges ?? checkout.DamageCharges,
                OtherCharges = checkout.OtherCharges,
                EstimatedTotal = checkout.RoomCharge +
                                 checkout.LateCheckoutFee +
                                 checkout.OtherCharges +
                                 (housekeepingTask?.DamageCharges ?? checkout.DamageCharges),

                AssignedHousekeeperId = housekeepingTask?.AssignedHousekeeperId ?? "",
                AssignedHousekeeperName = housekeepingTask?.AssignedHousekeeperName,
                InspectionStatus = housekeepingTask == null
                    ? "Not Assigned"
                    : housekeepingTask.InspectionCompleted ? "Completed" : housekeepingTask.Status,

                CheckoutStatus = checkout.Status,

                CreatedDate = checkout.CreatedDate,
                UpdatedDate = checkout.UpdatedDate,
                CreatedBy = checkout.CreatedBy,
                UpdatedBy = checkout.UpdatedBy,

                AvailableHousekeepers = (await GetAvailableHousekeepers())
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id,
                        Text = $"{x.FirstName} {x.LastName}"
                    })
                    .ToList()
            };

            return View(model);
        }
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignHousekeeper([FromForm] int CheckoutId, [FromForm] string AssignedHousekeeperId)
        {
            if (CheckoutId <= 0)
            {
                TempData["Error"] = "Invalid checkout record.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(AssignedHousekeeperId))
            {
                TempData["Error"] = "Please select a housekeeper.";
                return RedirectToAction(nameof(Details), new { id = CheckoutId });
            }

            var checkout = await _context.Checkouts.FirstOrDefaultAsync(x => x.Id == CheckoutId);

            if (checkout == null)
            {
                TempData["Error"] = "Checkout record was not found.";
                return RedirectToAction(nameof(Index));
            }

            if (checkout.Status == "Billing" || checkout.Status == "Completed")
            {
                TempData["Error"] = "This checkout can no longer be assigned to housekeeping.";
                return RedirectToAction(nameof(Details), new { id = CheckoutId });
            }

            var checkIn = await _context.CheckIns
                .Include(x => x.Room)
                .Include(x => x.Guest)
                .FirstOrDefaultAsync(x => x.Id == checkout.CheckInId);

            if (checkIn == null)
            {
                TempData["Error"] = "Linked check-in record was not found.";
                return RedirectToAction(nameof(Index));
            }

            var existingCheckoutTask = await _context.HousekeepingTasks.AnyAsync(x => x.CheckoutId == checkout.Id && x.Status != "Completed");

            if (existingCheckoutTask)
            {
                TempData["Error"] = "This checkout already has an active housekeeping task.";
                return RedirectToAction(nameof(Details), new { id = CheckoutId });
            }

            var housekeeper = await _userManager.FindByIdAsync(AssignedHousekeeperId);

            if (housekeeper == null)
            {
                TempData["Error"] = "Selected housekeeper was not found.";
                return RedirectToAction(nameof(Details), new { id = CheckoutId });
            }

            if (!housekeeper.IsActive)
            {
                TempData["Error"] = "Selected housekeeper is inactive.";
                return RedirectToAction(nameof(Details), new { id = CheckoutId });
            }

            if (!housekeeper.IsOnDuty)
            {
                TempData["Error"] = "Selected housekeeper is currently unavailable.";
                return RedirectToAction(nameof(Details), new { id = CheckoutId });
            }

            var existingHousekeeperTask = await _context.HousekeepingTasks.AnyAsync(x =>
                x.AssignedHousekeeperId == housekeeper.Id &&
                (x.Status == "Pending" || x.Status == "Inspection" || x.Status == "Cleaning"));

            if (existingHousekeeperTask)
            {
                TempData["Error"] = "This housekeeper already has an active task.";
                return RedirectToAction(nameof(Details), new { id = CheckoutId });
            }

            var now = DateTime.Now;

            var housekeepingTask = new HousekeepingTask
            {
                RoomId = checkout.RoomId,
                GuestId = checkout.GuestId,
                CheckInId = checkout.CheckInId,
                CheckoutId = checkout.Id,
                AssignedHousekeeperId = housekeeper.Id,
                AssignedHousekeeperName = $"{housekeeper.FirstName} {housekeeper.LastName}",
                AssignedDate = now,
                Status = "Pending",
                InspectionCompleted = false,
                HasDamage = false,
                DamageCharges = 0,
                Remarks = "Waiting for room inspection.",
                CreatedDate = now,
                CreatedBy = User.Identity?.Name
            };

            _context.HousekeepingTasks.Add(housekeepingTask);

            checkout.Status = "Housekeeping";
            checkout.UpdatedDate = now;
            checkout.UpdatedBy = User.Identity?.Name;

            if (checkIn.Room != null)
            {
                checkIn.Room.Status = "Cleaning";
                checkIn.Room.UpdatedDate = now;
            }

            await _context.SaveChangesAsync();

            await _realtimeNotifier.HousekeepingTaskUpdated(housekeepingTask.Id, housekeepingTask.Status);
            await _realtimeNotifier.CheckoutStatusUpdated(checkout.Id, checkout.Status);

            if (checkIn.Room != null)
                await _realtimeNotifier.RoomStatusUpdated(checkIn.Room.Id, checkIn.Room.RoomNumber, checkIn.Room.Status);

            TempData["Success"] = "Housekeeper assigned successfully.";

            return RedirectToAction(nameof(Details), new { id = CheckoutId });
        }

        private string GetRemainingTime(DateTime checkoutDate)
        {
            var remaining = checkoutDate - DateTime.Now;

            if (remaining.TotalSeconds <= 0)
                return "Overdue";

            if (remaining.TotalDays >= 1)
                return $"{remaining.Days} day(s) {remaining.Hours} hr(s)";

            return $"{remaining.Hours} hr(s) {remaining.Minutes} min(s)";
        }

        private async Task<decimal> CalculateLateCheckoutFee(CheckIn checkIn)
        {
            var settings = await _context.HotelSettings.FirstOrDefaultAsync();

            if (settings == null)
                return 0;

            if (DateTime.Now <= checkIn.ExpectedCheckOutDate)
                return 0;

            var overtime = DateTime.Now - checkIn.ExpectedCheckOutDate;
            var hours = Math.Ceiling(overtime.TotalHours);

            return (decimal)hours * settings.LateCheckoutFeePerHour;
        }

        private async Task<List<ApplicationUser>> GetAvailableHousekeepers()
        {
            var users = await _userManager.GetUsersInRoleAsync("Housekeeping");
            var activeStatuses = new[] { "Pending", "Inspection", "Cleaning" };

            var busyHousekeepers = await _context.HousekeepingTasks
                .Where(x =>
                    !string.IsNullOrEmpty(x.AssignedHousekeeperId) &&
                    activeStatuses.Contains(x.Status))
                .Select(x => x.AssignedHousekeeperId)
                .Distinct()
                .ToListAsync();

            return users
                .Where(x =>
                    x.IsActive &&
                    x.IsOnDuty &&
                    !busyHousekeepers.Contains(x.Id))
                .OrderBy(x => x.FirstName)
                .ThenBy(x => x.LastName)
                .ToList();
        }
    }
}