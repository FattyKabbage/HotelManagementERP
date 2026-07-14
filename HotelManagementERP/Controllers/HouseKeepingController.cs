using HotelManagementERP.Data;
using HotelManagementERP.Models.Housekeeping;
using HotelManagementERP.Models.Identity;
using HotelManagementERP.Services.Realtime;
using HotelManagementERP.ViewModel.Housekeeping;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin,Manager,Admin,Receptionist,Housekeeping")]
    public class HousekeepingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public HousekeepingController(
         ApplicationDbContext context,
         UserManager<ApplicationUser> userManager,
         IRealtimeNotifier realtimeNotifier)
        {
            _context = context;
            _userManager = userManager;
            _realtimeNotifier = realtimeNotifier;
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin,Manager,Admin,Receptionist")]
        public async Task<IActionResult> Monitor()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            var activeStatuses = new[] { "Pending", "Inspection", "Cleaning" };

            var activeTasks = await _context.HousekeepingTasks
                .AsNoTracking()
                .Include(x => x.Room)
                    .ThenInclude(x => x!.RoomType)
                .Include(x => x.Guest)
                .Where(x => activeStatuses.Contains(x.Status))
                .OrderBy(x => x.AssignedDate)
                .ToListAsync();

            var recentTasks = await _context.HousekeepingTasks
                .AsNoTracking()
                .Include(x => x.Room)
                    .ThenInclude(x => x!.RoomType)
                .Include(x => x.Guest)
                .OrderByDescending(x => x.AssignedDate)
                .Take(30)
                .ToListAsync();

            var housekeepers = await _userManager.GetUsersInRoleAsync("Housekeeping");

            var busyHousekeeperIds = activeTasks
                .Where(x => !string.IsNullOrEmpty(x.AssignedHousekeeperId))
                .Select(x => x.AssignedHousekeeperId!)
                .Distinct()
                .ToHashSet();

            var rooms = await _context.Rooms
                .AsNoTracking()
                .Include(x => x.RoomType)
                .Where(x => x.IsActive &&
                    (x.Status == "Cleaning" ||
                     x.Status == "Maintenance" ||
                     x.Status == "Occupied" ||
                     x.Status == "Available"))
                .OrderBy(x => x.Status == "Maintenance" ? 0 :
                              x.Status == "Cleaning" ? 1 :
                              x.Status == "Occupied" ? 2 : 3)
                .ThenBy(x => x.Floor)
                .ThenBy(x => x.RoomNumber)
                .Take(24)
                .Select(x => new HousekeepingRoomMonitorViewModel
                {
                    Id = x.Id,
                    RoomNumber = x.RoomNumber,
                    RoomType = x.RoomType != null ? x.RoomType.Name : "Room Type",
                    Status = x.Status,
                    ImagePath = x.ImagePath ?? "",
                    Floor = x.Floor
                })
                .ToListAsync();

            var model = new HousekeepingMonitorViewModel
            {
                TotalTasks = await _context.HousekeepingTasks.AsNoTracking().CountAsync(),

                PendingInspection = await _context.HousekeepingTasks.AsNoTracking()
                    .CountAsync(x => x.Status == "Pending" || x.Status == "Inspection"),

                Cleaning = await _context.HousekeepingTasks.AsNoTracking()
                    .CountAsync(x => x.Status == "Cleaning"),

                CompletedToday = await _context.HousekeepingTasks.AsNoTracking()
                    .CountAsync(x =>
                        x.Status == "Completed" &&
                        x.CompletedCleaningDate.HasValue &&
                        x.CompletedCleaningDate.Value >= today &&
                        x.CompletedCleaningDate.Value < tomorrow),

                AvailableHousekeepers = housekeepers.Count(x =>
                    x.IsActive &&
                    x.IsOnDuty &&
                    !busyHousekeeperIds.Contains(x.Id)),

                BusyHousekeepers = housekeepers.Count(x =>
                    x.IsActive &&
                    busyHousekeeperIds.Contains(x.Id)),

                CleaningRooms = await _context.Rooms.AsNoTracking()
                    .CountAsync(x => x.IsActive && x.Status == "Cleaning"),

                MaintenanceRooms = await _context.Rooms.AsNoTracking()
                    .CountAsync(x => x.IsActive && x.Status == "Maintenance"),

                ActiveTasks = activeTasks.Select(ToTaskViewModel).ToList(),

                RecentTasks = recentTasks.Select(ToTaskViewModel).ToList(),

                Rooms = rooms,

                Housekeepers = housekeepers
                    .Select(x =>
                    {
                        var currentTask = activeTasks.FirstOrDefault(t => t.AssignedHousekeeperId == x.Id);

                        return new HousekeeperStatusViewModel
                        {
                            Id = x.Id,
                            FullName = $"{x.FirstName} {x.LastName}",
                            Email = x.Email ?? "",
                            IsActive = x.IsActive,
                            IsOnDuty = x.IsOnDuty,
                            ActiveTaskCount = activeTasks.Count(t => t.AssignedHousekeeperId == x.Id),
                            CurrentRoom = currentTask?.Room?.RoomNumber ?? "-",
                            CurrentTaskStatus = currentTask != null
                                ? currentTask.Status
                                : x.IsOnDuty ? "Available" : "Offline"
                        };
                    })
                    .OrderBy(x => x.IsActive ? 0 : 1)
                    .ThenByDescending(x => x.IsOnDuty)
                    .ThenByDescending(x => x.ActiveTaskCount)
                    .ThenBy(x => x.FullName)
                    .ToList()
            };

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Housekeeping")]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Challenge();

            var tasks = await _context.HousekeepingTasks
                .Include(x => x.Room)
                .Include(x => x.Guest)
                .Where(x => x.AssignedHousekeeperId == user.Id)
                .OrderBy(x => x.AssignedDate)
                .ToListAsync();

            var model = new HousekeepingDashboardViewModel
            {
                Tasks = tasks.Select(x => new HousekeepingTaskViewModel
                {
                    Id = x.Id,
                    CheckInId = x.CheckInId,
                    GuestName = x.Guest != null ? $"{x.Guest.FirstName} {x.Guest.LastName}" : "Guest",
                    RoomNumber = x.Room != null ? x.Room.RoomNumber : "Room",
                    AssignedHousekeeper = x.AssignedHousekeeperName ?? "",
                    AssignedDate = x.AssignedDate,
                    Status = x.Status,
                    HasDamage = x.HasDamage
                }).ToList(),

                PendingInspection = tasks.Count(x => x.Status == "Pending"),
                Cleaning = tasks.Count(x => x.Status == "Cleaning"),
                Completed = tasks.Count(x => x.Status == "Completed"),
                TotalTasks = tasks.Count
            };

            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "Housekeeping")]
        public async Task<IActionResult> Details(int id)
        {
            var task = await _context.HousekeepingTasks
                .Include(x => x.Room)
                .Include(x => x.Guest)
                .Include(x => x.CheckIn)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (task == null)
                return NotFound();

            var model = new HousekeepingDetailsViewModel
            {
                Id = task.Id,
                CheckInId = task.CheckInId,
                GuestId = task.GuestId,
                RoomId = task.RoomId,
                GuestName = task.Guest != null ? $"{task.Guest.FirstName} {task.Guest.LastName}" : "Guest",
                RoomNumber = task.Room != null ? task.Room.RoomNumber : "Room",
                AssignedHousekeeper = task.AssignedHousekeeperName ?? "",
                AssignedDate = task.AssignedDate,
                Status = task.Status,
                HasDamage = task.HasDamage,
                DamageCharges = task.DamageCharges,
                Remarks = task.Remarks,
                InspectionCompleted = task.InspectionCompleted,
                InspectionDate = task.InspectionDate,
                InspectionRemarks = task.InspectionRemarks
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Housekeeping")]
        public async Task<IActionResult> CompleteInspection(CompleteInspectionViewModel model)
        {
            var task = await _context.HousekeepingTasks
                .Include(x => x.Room)
                .FirstOrDefaultAsync(x => x.Id == model.HousekeepingTaskId);

            if (task == null)
                return NotFound();

            var now = DateTime.Now;

            task.HasDamage = model.HasDamage;
            task.InspectionCompleted = true;
            task.InspectionDate = now;
            task.InspectionRemarks = model.InspectionRemarks;
            task.DamageCharges = model.HasDamage ? model.DamageCharges : 0;
            task.Status = "Inspection";
            task.UpdatedDate = now;
            task.UpdatedBy = User.Identity?.Name;

            var checkout = await _context.Checkouts
                .FirstOrDefaultAsync(x => x.CheckInId == task.CheckInId);

            if (checkout != null)
            {
                checkout.DamageCharges = task.DamageCharges;
                checkout.TotalCharge = checkout.RoomCharge +
                                       checkout.LateCheckoutFee +
                                       checkout.DamageCharges +
                                       checkout.OtherCharges;

                checkout.Status = "ReadyForBilling";
                checkout.UpdatedDate = now;
                checkout.UpdatedBy = User.Identity?.Name;
            }

            if (task.Room != null)
            {
                task.Room.Status = model.HasDamage ? "Maintenance" : "Cleaning";
                task.Room.UpdatedDate = now;
            }

            await _context.SaveChangesAsync();
            await _realtimeNotifier.HousekeepingTaskUpdated(task.Id, task.Status);

            if (checkout != null)
            {
                await _realtimeNotifier.CheckoutStatusUpdated(checkout.Id, checkout.Status);
            }

            if (task.Room != null)
            {
                await _realtimeNotifier.RoomStatusUpdated(
                    task.Room.Id,
                    task.Room.RoomNumber,
                    task.Room.Status);
            }

            TempData["Success"] = "Room inspection completed successfully. Checkout is now ready for billing.";

            return RedirectToAction(nameof(Details), new { id = task.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Housekeeping")]
        public async Task<IActionResult> StartCleaning(int id)
        {
            var task = await _context.HousekeepingTasks
                .Include(x => x.Room)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (task == null)
                return NotFound();

            if (!task.InspectionCompleted)
            {
                TempData["Error"] = "Room inspection must be completed first.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var now = DateTime.Now;

            task.Status = "Cleaning";
            task.StartedCleaningDate = now;
            task.UpdatedDate = now;
            task.UpdatedBy = User.Identity?.Name;

            if (task.Room != null)
            {
                task.Room.Status = "Cleaning";
                task.Room.UpdatedDate = now;
            }

            await _context.SaveChangesAsync();
            await _realtimeNotifier.HousekeepingTaskUpdated(task.Id, task.Status);

            if (task.Room != null)
            {
                await _realtimeNotifier.RoomStatusUpdated(
                    task.Room.Id,
                    task.Room.RoomNumber,
                    task.Room.Status);
            }

            TempData["Success"] = "Cleaning has started.";

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Housekeeping")]
        public async Task<IActionResult> CompleteCleaning(int id)
        {
            var task = await _context.HousekeepingTasks
                .Include(x => x.Room)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (task == null)
                return NotFound();

            var now = DateTime.Now;

            task.Status = "Completed";
            task.CompletedCleaningDate = now;
            task.UpdatedDate = now;
            task.UpdatedBy = User.Identity?.Name;

            if (task.Room != null)
            {
                task.Room.Status = "Available";
                task.Room.UpdatedDate = now;
            }

            await _context.SaveChangesAsync();
            await _realtimeNotifier.HousekeepingTaskUpdated(task.Id, task.Status);

            if (task.Room != null)
            {
                await _realtimeNotifier.RoomStatusUpdated(
                    task.Room.Id,
                    task.Room.RoomNumber,
                    task.Room.Status);
            }

            TempData["Success"] = "Cleaning completed successfully.";

            return RedirectToAction(nameof(Index));
        }

        private static HousekeepingTaskViewModel ToTaskViewModel(HousekeepingTask task)
        {
            return new HousekeepingTaskViewModel
            {
                Id = task.Id,
                CheckInId = task.CheckInId,
                GuestName = task.Guest != null ? $"{task.Guest.FirstName} {task.Guest.LastName}" : "Guest",
                RoomNumber = task.Room != null ? task.Room.RoomNumber : "Room",
                AssignedHousekeeper = task.AssignedHousekeeperName ?? "",
                AssignedDate = task.AssignedDate,
                Status = task.Status,
                HasDamage = task.HasDamage
            };
        }
    }
}