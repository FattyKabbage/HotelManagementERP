using HotelManagementERP.Data;
using HotelManagementERP.Models.CheckIn;
using HotelManagementERP.Models.Reservation;
using HotelManagementERP.Models.Room;
using HotelManagementERP.Services.Realtime;
using HotelManagementERP.ViewModel.Reservation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace HotelManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin,Manager,Receptionist")]
    public class ReservationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public ReservationController(
            ApplicationDbContext context,
            IRealtimeNotifier realtimeNotifier)
        {
            _context = context;
            _realtimeNotifier = realtimeNotifier;
        }

        //index
        // Index

        [HttpGet]
        public IActionResult Index(
            string searchTerm = "",
            string status = "All")
        {
            var query = _context.Reservations

                .Include(x => x.Guest)

                .Include(x => x.Room)

                .AsQueryable();

            // Hide completed reservations

            query = query.Where(x =>
                x.Status != "CheckedIn" &&
                x.Status != "CheckedOut");

            // Filter status

            if (status != "All")
            {
                query = query.Where(x =>
                    x.Status == status);
            }

            // Search

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(x =>

                    x.ReservationNumber.Contains(searchTerm)

                    ||

                    x.Guest!.FirstName.Contains(searchTerm)

                    ||

                    x.Guest.LastName.Contains(searchTerm)

                    ||

                    x.Room!.RoomNumber.Contains(searchTerm)

                );
            }

            // Reservation list

            var reservations = query

                .OrderByDescending(x => x.CreatedDate)

                .Select(x => new ReservationViewModel
                {
                    Id = x.Id,

                    ReservationNumber =
                        x.ReservationNumber,

                    GuestName =
                        x.Guest!.FirstName + " " +
                        x.Guest.LastName,

                    RoomNumber =
                        x.Room!.RoomNumber,

                    CheckInDate =
                        x.CheckInDate,

                    CheckOutDate =
                        x.CheckOutDate,

                    Adults =
                        x.Adults,

                    Children =
                        x.Children,

                    Status =
                        x.Status,

                    TotalAmount =
                        x.TotalAmount,

                    DownPayment =
                        x.DownPayment,

                    PaymentStatus =
                        x.PaymentStatus,

                    PaymentDate =
                        x.PaymentDate,

                    PaymentDueDate =
                        x.PaymentDueDate,

                    ReservationSource =
                        x.ReservationSource,

                    CreatedDate =
                        x.CreatedDate
                })

                .ToList();

            // Dashboard

            var model = new ReservationDashboardViewModel
            {
                Reservations = reservations,
                TotalReservations =
                _context.Reservations.Count(x =>
                    x.Status != "CheckedIn" &&
                    x.Status != "CheckedOut" &&
                    x.Status != "Cancelled"),

                PendingReservations =
                    _context.Reservations.Count(x =>
                        x.Status == "Pending"),

                ConfirmedReservations =
                    _context.Reservations.Count(x =>
                        x.Status == "Confirmed"),

                CheckedInReservations =
                    _context.Reservations.Count(x =>
                        x.Status == "CheckedIn"),

                CheckedOutReservations =
                    _context.Reservations.Count(x =>
                        x.Status == "CheckedOut"),

                CancelledReservations =
                    _context.Reservations.Count(x =>
                        x.Status == "Cancelled")
            };

            ViewBag.SearchTerm =
                searchTerm;

            ViewBag.Status =
                status;

            ViewBag.CurrentDateTime =
                DateTime.Now;

            return View(model);
        }

        //reservation get (display )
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

        //reservation post

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateReservationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Guests = _context.Guests.ToList();
                ViewBag.Rooms = _context.Rooms.ToList();

                return View(model);
            }

            if (model.CheckOutDate <= model.CheckInDate)
            {
                ModelState.AddModelError(
                    "",
                    "Check-out date must be after check-in date.");

                ViewBag.Guests = _context.Guests.ToList();
                ViewBag.Rooms = _context.Rooms.ToList();

                return View(model);
            }

            var room = await _context.Rooms
                .FirstOrDefaultAsync(x => x.Id == model.RoomId);

            if (room == null)
            {
                return NotFound();
            }

            bool roomConflict =
                await _context.Reservations.AnyAsync(x =>
                    x.RoomId == model.RoomId &&
                    x.Status != "Cancelled" &&
                    model.CheckInDate < x.CheckOutDate &&
                    model.CheckOutDate > x.CheckInDate);

            if (roomConflict)
            {
                ModelState.AddModelError(
                    "",
                    "Room is already reserved for selected dates.");

                ViewBag.Guests = _context.Guests.ToList();
                ViewBag.Rooms = _context.Rooms.ToList();

                return View(model);
            }

            int nights =
                (model.CheckOutDate -
                 model.CheckInDate).Days;

            decimal totalAmount =
                room.Price * nights;

            decimal downPayment =
                totalAmount * 0.30m;

            string reservationNumber =
                $"RSV-{DateTime.Now:yyyyMMddHHmmss}";

            Reservation reservation =
                new Reservation
                {
                    ReservationNumber = reservationNumber,

                    GuestId = model.GuestId,

                    RoomId = model.RoomId,
                    ReservationSource = "Reception",

                    CheckInDate = model.CheckInDate,

                    CheckOutDate = model.CheckOutDate,

                    Adults = model.Adults,

                    Children = model.Children,

                    SpecialRequest = model.SpecialRequest,

                    Status = "Pending",

                    PaymentStatus = "Unpaid",

                    TotalAmount = totalAmount,

                    DownPayment = downPayment,

                    CreatedDate = DateTime.Now,

                    CreatedBy = User.Identity?.Name,

                   
                };

            _context.Reservations.Add(reservation);

            await _context.SaveChangesAsync();

            await _realtimeNotifier.ReservationStatusUpdated(
                reservation.Id,
                reservation.Status);

            TempData["Success"] =
                "Reservation created successfully.";

            return RedirectToAction(nameof(Index));
        }

        //Details
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var reservation = await _context.Reservations
                .Include(x => x.Guest)
                .Include(x => x.Room)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (reservation == null)
            {
                return NotFound();
            }

            var model = new ReservationViewModel
            {
                Id = reservation.Id,
                ReservationNumber = reservation.ReservationNumber,
                GuestName = reservation.Guest!.FirstName + " " + reservation.Guest.LastName,
                RoomNumber = reservation.Room!.RoomNumber,
                CheckInDate = reservation.CheckInDate,
                CheckOutDate = reservation.CheckOutDate,
                Adults = reservation.Adults,
                Children = reservation.Children,
                Status = reservation.Status,
                TotalAmount = reservation.TotalAmount,
                CreatedDate = reservation.CreatedDate
            };

            return View(model);
        }

        // Assign Room
        // Assign Room

        [HttpGet]
        public async Task<IActionResult> AssignRoom(int id)
        {
            var reservation = await _context.Reservations

                .Include(x => x.Guest)

                .Include(x => x.Room)
                    .ThenInclude(x => x.RoomType)

                .Include(x => x.AssignedRoom)

                .FirstOrDefaultAsync(x => x.Id == id);

            if (reservation == null)
                return NotFound();

            bool desiredRoomAvailable =
                reservation.Room!.Status == "Available";

            var rooms = await _context.Rooms

                .Include(x => x.RoomType)

                .Where(x =>
                    x.IsActive &&
                    x.Status == "Available" &&
                    x.RoomType!.MaxAdults >= reservation.Adults &&
                    x.RoomType.MaxChildren >= reservation.Children)

                .Select(x => new SelectRoomViewModel
                {
                    Id = x.Id,

                    RoomNumber = x.RoomNumber,

                    RoomType = x.RoomType!.Name,

                    Price = x.Price,

                    IsDesiredRoom =
                        x.Id == reservation.RoomId,

                    IsSameRoomType =
                        x.RoomTypeId ==
                        reservation.Room.RoomTypeId,

                    IsUpgrade =
                        x.RoomTypeId !=
                        reservation.Room.RoomTypeId
                })

                .ToListAsync();

            var model = new AssignRoomViewModel
            {
                ReservationId =
                    reservation.Id,

                ReservationNumber =
                    reservation.ReservationNumber,

                GuestName =
                    reservation.Guest!.FirstName +
                    " " +
                    reservation.Guest.LastName,

                DesiredRoomId =
                    reservation.RoomId,

                DesiredRoomNumber =
                    reservation.Room.RoomNumber,

                DesiredRoomType =
                    reservation.Room.RoomType!.Name,

                ReservedPrice =
                    reservation.TotalAmount,

                DesiredRoomAvailable =
                    desiredRoomAvailable,

                SelectedRoomId =
                    desiredRoomAvailable
                        ? reservation.RoomId
                        : rooms.FirstOrDefault()?.Id ?? 0,

                ReservedRoom =
                    rooms.Where(x =>
                        x.IsDesiredRoom)
                    .ToList(),

                SameRoomType =
                    rooms.Where(x =>
                        x.IsSameRoomType &&
                        !x.IsDesiredRoom)
                    .OrderBy(x => x.RoomNumber)
                    .ToList(),

                UpgradedRooms =
                    rooms.Where(x =>
                        x.IsUpgrade &&
                        !x.IsSameRoomType)
                    .OrderBy(x => x.Price)
                    .ToList()
            };

            return View(model);
        }

        // Assign Room
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRoom(AssignRoomViewModel model)
        {
            if (!ModelState.IsValid)
                return RedirectToAction(nameof(AssignRoom), new { id = model.ReservationId });

            var reservation = await _context.Reservations
                .Include(x => x.Room)
                .Include(x => x.Guest)
                .FirstOrDefaultAsync(x => x.Id == model.ReservationId);

            if (reservation == null)
                return NotFound();

            if (reservation.Status != "Confirmed")
            {
                TempData["Error"] = "Only confirmed reservations can be checked in.";
                return RedirectToAction(nameof(Index));
            }

            var room = await _context.Rooms
                .FirstOrDefaultAsync(x => x.Id == model.SelectedRoomId);

            if (room == null)
            {
                TempData["Error"] = "Selected room not found.";
                return RedirectToAction(nameof(AssignRoom), new { id = model.ReservationId });
            }

            if (room.Status != "Available")
            {
                TempData["Error"] = "Selected room is no longer available.";
                return RedirectToAction(nameof(AssignRoom), new { id = model.ReservationId });
            }

            reservation.AssignedRoomId = room.Id;

            var checkIn = new CheckIn
            {
                GuestId = reservation.GuestId,
                RoomId = room.Id,
                ReservationId = reservation.Id,
                CheckInDate = DateTime.Now,
                ExpectedCheckOutDate = reservation.CheckOutDate,
                Status = "CheckedIn",
                CheckInType = "Reservation",
                CreatedDate = DateTime.Now,
                CreatedBy = User.Identity?.Name
            };

            _context.CheckIns.Add(checkIn);

            room.Status = "Occupied";
            room.UpdatedDate = DateTime.Now;

            reservation.Status = "CheckedIn";
            reservation.UpdatedDate = DateTime.Now;
            reservation.UpdatedBy = User.Identity?.Name;

            _context.RoomStatusHistories.Add(new RoomStatusHistory
            {
                RoomId = room.Id,
                OldStatus = "Available",
                NewStatus = "Occupied",
                ChangedDate = DateTime.Now,
                ChangedBy = User.Identity?.Name
            });

            await _context.SaveChangesAsync();

            await _realtimeNotifier.CheckInStatusUpdated(
                checkIn.Id,
                checkIn.Status);

            await _realtimeNotifier.RoomStatusUpdated(
                room.Id,
                room.RoomNumber,
                room.Status);

            await _realtimeNotifier.ReservationStatusUpdated(
                reservation.Id,
                reservation.Status);

            TempData["Success"] = "Guest successfully checked in.";

            return RedirectToAction("Index", "CheckIn");
        }


        //edit reservation:
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(x => x.Id == id);

            if (reservation == null)
            {
                return NotFound();
            }

            ViewBag.Guests = _context.Guests.ToList();

            ViewBag.Rooms = _context.Rooms
                .Where(x => x.IsActive)
                .ToList();

            var model = new EditReservationViewModel
            {
                Id = reservation.Id,
                GuestId = reservation.GuestId,
                RoomId = reservation.RoomId,
                CheckInDate = reservation.CheckInDate,
                CheckOutDate = reservation.CheckOutDate,
                Adults = reservation.Adults,
                Children = reservation.Children,
                SpecialRequest = reservation.SpecialRequest,
                
            };

            return View(model);
        }

        // CONFIRM RESERVATION

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirm(int id)
        {
            var reservation = await _context.Reservations
                .FirstOrDefaultAsync(x => x.Id == id);

            if (reservation == null)
            {
                return NotFound();
            }

            if (reservation.Status != "Pending")
            {
                TempData["Error"] =
                    "Only pending reservations can be confirmed.";

                return RedirectToAction(nameof(Index));
            }
            if (reservation.PaymentStatus != "Paid")
            {
                TempData["Error"] =
                    "Reservation cannot be confirmed until the required downpayment has been paid.";

                return RedirectToAction(nameof(Index));
            }

            reservation.Status = "Confirmed";

            reservation.UpdatedDate = DateTime.Now;

            reservation.UpdatedBy = User.Identity?.Name;

            await _context.SaveChangesAsync();

            await _realtimeNotifier.ReservationStatusUpdated(
                reservation.Id,
                reservation.Status);

            TempData["Success"] =
                "Reservation confirmed successfully.";

            return RedirectToAction(nameof(Index));
        }

        //cancel reservation:
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var reservation =
                await _context.Reservations
                .FirstOrDefaultAsync(x => x.Id == id);

            if (reservation == null)
            {
                return NotFound();
            }

            reservation.Status = "Cancelled";

            reservation.UpdatedDate = DateTime.Now;
            reservation.UpdatedBy = User.Identity?.Name;
            await _context.SaveChangesAsync();

            await _realtimeNotifier.ReservationStatusUpdated(
                reservation.Id,
                reservation.Status);

            TempData["Success"] =
                "Reservation cancelled successfully.";

            return RedirectToAction(nameof(Index));
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> CheckIn(int id)
        //{
        //    var reservation = await _context.Reservations
        //        .Include(x => x.Room)
        //        .FirstOrDefaultAsync(x => x.Id == id);

        //    if (reservation == null)
        //    {
        //        return NotFound();
        //    }

        //    if (reservation.Status != "Confirmed")
        //    {
        //        TempData["Error"] =
        //            "Only confirmed reservations can be checked in.";

        //        return RedirectToAction(nameof(Index));
        //    }

        //    var room = await _context.Rooms
        //        .FirstOrDefaultAsync(x => x.Id == reservation.RoomId);

        //    if (room == null)
        //    {
        //        return NotFound();
        //    }

        //    if (room.Status != "Available")
        //    {
        //        TempData["Error"] =
        //            "Selected room is no longer available.";

        //        return RedirectToAction(nameof(Index));
        //    }
         

        //    var checkIn = new CheckIn
        //    {
        //        GuestId = reservation.GuestId,

        //        RoomId = reservation.RoomId,

        //        ReservationId = reservation.Id,

        //        CheckInDate = DateTime.Now,

        //        ExpectedCheckOutDate =
        //            reservation.CheckOutDate,

        //        Status = "CheckedIn",

        //        CreatedDate = DateTime.Now,

        //        CreatedBy = User.Identity?.Name
        //    };

        //    _context.CheckIns.Add(checkIn);

        //    room.Status = "Occupied";

        //    room.UpdatedDate = DateTime.Now;

        //    reservation.Status = "CheckedIn";

        //    reservation.UpdatedDate = DateTime.Now;

        //    reservation.UpdatedBy = User.Identity?.Name;

        //    _context.RoomStatusHistories.Add(new RoomStatusHistory
        //    {
        //        RoomId = room.Id,

        //        OldStatus = "Available",

        //        NewStatus = "Occupied",

        //        ChangedDate = DateTime.Now,

        //        ChangedBy = User.Identity?.Name
        //    });

        //    await _context.SaveChangesAsync();

        //    TempData["Success"] =
        //        "Guest successfully checked in.";

        //    return RedirectToAction("Index", "CheckIn");
        //}

      


    }
}