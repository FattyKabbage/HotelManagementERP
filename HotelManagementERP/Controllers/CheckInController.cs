using HotelManagementERP.Data;
using HotelManagementERP.Models.CheckIn;
using HotelManagementERP.Models.Identity;
using HotelManagementERP.Services.Realtime;
using HotelManagementERP.ViewModel.CheckIn;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin,Manager,Receptionist")]
    public class CheckInController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IRealtimeNotifier _realtimeNotifier;


        public CheckInController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IRealtimeNotifier realtimeNotifier)
        {
            _context = context;
            //_userManager = userManager;
            _realtimeNotifier = realtimeNotifier;
        }
        // INDEX        
        [HttpGet]
        public IActionResult Index(
            string searchTerm = "",
            string type = "All")
        {
            var query = _context.CheckIns
            .Include(x => x.Guest)
            .Include(x => x.Room)
            .Include(x => x.Reservation)
            .Where(x =>
                x.Status == "CheckedIn" &&
                !_context.Checkouts.Any(c => c.CheckInId == x.Id))
            .AsQueryable();

            // Search

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(x =>

                    x.Guest!.FirstName.Contains(searchTerm) ||

                    x.Guest.LastName.Contains(searchTerm) ||

                    x.Room!.RoomNumber.Contains(searchTerm));
            }

            // Filter

            if (type != "All")
            {
                query = query.Where(x =>
                    x.CheckInType == type);
            }

            var model = new CheckInDashboardViewModel
            {
                CheckIns = query
                    .OrderByDescending(x => x.CheckInDate)
                    .Select(x => new CheckInViewModel
                    {
                        Id = x.Id,

                        GuestName =
                            x.Guest!.FirstName + " " +
                            x.Guest.LastName,

                        RoomNumber =
                            x.Room!.RoomNumber,

                        CheckInType =
                            x.CheckInType,

                        CheckInDate =
                            x.CheckInDate,

                        ExpectedCheckOutDate =
                        x.ExpectedCheckOutDate,

                        RemainingTime =
                        x.ExpectedCheckOutDate <= DateTime.Now
                            ? "Overdue"
                            : EF.Functions.DateDiffHour(
                                DateTime.Now,
                                x.ExpectedCheckOutDate
                              ) + " hour(s)",

                        Status =
                            x.Status,

                        CreatedBy =
                            x.CreatedBy
                    })
                    .ToList(),

                TotalCheckedIn =
                _context.CheckIns.Count(x =>
                    x.Status == "CheckedIn" &&
                    !_context.Checkouts.Any(c => c.CheckInId == x.Id)),

                TodayCheckIns =
                _context.CheckIns.Count(x =>
                    x.CheckInDate.Date == DateTime.Today &&
                    !_context.Checkouts.Any(c => c.CheckInId == x.Id)),

                WalkInGuests =
                _context.CheckIns.Count(x =>
                    x.CheckInType == "WalkIn" &&
                    !_context.Checkouts.Any(c => c.CheckInId == x.Id)),

                ReservationGuests =
                _context.CheckIns.Count(x =>
                    x.CheckInType == "Reservation" &&
                    !_context.Checkouts.Any(c => c.CheckInId == x.Id)),
                        };

            ViewBag.SearchTerm = searchTerm;
            ViewBag.Type = type;

            return View(model);
        }

        // CREATE GET (WALK-IN)

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Guests = _context.Guests
                .OrderBy(x => x.LastName)
                .ToList();

            ViewBag.Rooms = _context.Rooms
                .Where(x => x.IsActive)
                .Where(x => x.Status == "Available")
                .OrderBy(x => x.RoomNumber)
                .ToList();

            return View();
        }

        // CREATE POST (WALK-IN)

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateCheckInViewModel model)
        {
            var settings = await _context.HotelSettings.FirstOrDefaultAsync();

            if (settings == null)
            {
                return BadRequest("Hotel settings not configured.");
            }
            if (!ModelState.IsValid)
            {
                ViewBag.Guests = _context.Guests
                    .OrderBy(x => x.LastName)
                    .ToList();

                ViewBag.Rooms = _context.Rooms
                    .Where(x => x.IsActive)
                    .Where(x => x.Status == "Available")
                    .OrderBy(x => x.RoomNumber)
                    .ToList();

                return View(model);
            }

            var guest = await _context.Guests
                .FirstOrDefaultAsync(x =>
                    x.Id == model.GuestId);

            if (guest == null)
            {
                return NotFound();
            }

            var room = await _context.Rooms
                .FirstOrDefaultAsync(x =>
                    x.Id == model.RoomId);

            bool alreadyCheckedIn = await _context.CheckIns.AnyAsync(x =>x.GuestId == model.GuestId && x.Status=="CheckedIn");

            if (alreadyCheckedIn)
            {
                ModelState.AddModelError(
                    "",
                    "Guest is already checked in.");

                ViewBag.Guests = _context.Guests
                    .OrderBy(x => x.LastName)
                    .ToList();

                ViewBag.Rooms = _context.Rooms
                    .Where(x => x.IsActive)
                    .Where(x => x.Status == "Available")
                    .OrderBy(x => x.RoomNumber)
                    .ToList();

                return View(model);
            }

            if (room == null)
            {
                return NotFound();
            }

            if (room.Status != "Available")
            {
                ModelState.AddModelError(
                    "",
                    "Selected room is no longer available.");

                ViewBag.Guests = _context.Guests.ToList();

                ViewBag.Rooms = _context.Rooms
                    .Where(x => x.IsActive)
                    .Where(x => x.Status == "Available")
                    .ToList();

                return View(model);
            }


            if (model.ExpectedCheckOutDate.Date <= DateTime.Today)
            {
                ModelState.AddModelError(
                    "ExpectedCheckOutDate",
                    "Expected check out date must be greater than today.");

                ViewBag.Guests = _context.Guests.ToList();

                ViewBag.Rooms = _context.Rooms
                    .Where(x => x.IsActive)
                    .Where(x => x.Status == "Available")
                    .ToList();

                return View(model);
            }

            var checkIn = new CheckIn
            {
                GuestId = model.GuestId,
                RoomId = model.RoomId,
                ReservationId = null,

                CheckInType = "WalkIn",

                CheckInDate = DateTime.Now,
                ExpectedCheckOutDate =
    model.ExpectedCheckOutDate.Date
        .Add(settings.StandardCheckOutTime),

                Status = "CheckedIn",

                CreatedDate = DateTime.Now,
                CreatedBy = User.Identity?.Name
            };

            // Room becomes occupied

            room.Status = "Occupied";

            room.UpdatedDate = DateTime.Now;

            _context.CheckIns.Add(checkIn);

            await _context.SaveChangesAsync();

            await _realtimeNotifier.CheckInStatusUpdated(
                checkIn.Id,
                checkIn.Status);

            await _realtimeNotifier.RoomStatusUpdated(
                room.Id,
                room.RoomNumber,
                room.Status);

            TempData["Success"] =
                "Guest checked in successfully.";

            return RedirectToAction(nameof(Index));
        }

        //details
        public async Task<IActionResult> Details(int id)
        {
            var checkIn = await _context.CheckIns
                .Include(x => x.Guest)
                .Include(x => x.Room)
                    .ThenInclude(r => r.RoomType)
                .Include(x => x.Reservation)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (checkIn == null)
            {
                return NotFound();
            }

            var model = new CheckInDetailsViewModel
            {
                Id = checkIn.Id,

                GuestName = checkIn.Guest!.FirstName + " " + checkIn.Guest.LastName,

                ContactNumber = checkIn.Guest.ContactNumber,

                Email = checkIn.Guest.Email,

                Address = checkIn.Guest.Address,

                RoomNumber = checkIn.Room!.RoomNumber,

                RoomType = checkIn.Room.RoomType!.Name,

                Floor = checkIn.Room.Floor.ToString(),

                CheckInType = checkIn.CheckInType,

                Status = checkIn.Status,

                CheckInDate = checkIn.CheckInDate,

                ExpectedCheckOutDate = checkIn.ExpectedCheckOutDate,

                ActualCheckOutDate = checkIn.ActualCheckOutDate,

                CreatedDate = checkIn.CreatedDate,

                UpdatedDate = checkIn.UpdatedDate,

                CreatedBy = checkIn.CreatedBy,

                UpdatedBy = checkIn.UpdatedBy
            };
            if (checkIn.Reservation != null)
            {
                model.ReservationNumber =
                    checkIn.Reservation.ReservationNumber;

                model.ReservationSource =
                    checkIn.Reservation.ReservationSource;

                model.Adults =
                    checkIn.Reservation.Adults;

                model.Children =
                    checkIn.Reservation.Children;

                model.SpecialRequest =
                    checkIn.Reservation.SpecialRequest;
            }
            return View(model);
        }

    }

}
