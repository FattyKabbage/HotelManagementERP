using HotelManagementERP.Data;
using HotelManagementERP.Services.Payment;
using HotelManagementERP.Services.Realtime;
using HotelManagementERP.Services.Security;
using HotelManagementERP.ViewModel.LandingPage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementERP.Controllers
    {
        public class LandingPageController : Controller
        {
        private readonly ApplicationDbContext _context;
        private readonly IRealtimeNotifier _realtimeNotifier;
        private readonly IConfiguration _configuration;
        private readonly ITurnstileService _turnstileService;

        public LandingPageController(
       ApplicationDbContext context,
           IPaymentService paymentService,
           IRealtimeNotifier realtimeNotifier,
           IConfiguration configuration,
           ITurnstileService turnstileService)
        {
            _context = context;
            _realtimeNotifier = realtimeNotifier;
            _configuration = configuration;
            _turnstileService = turnstileService;
        }

        //recaptcha
        private void LoadTurnstileSiteKey()
        {
            ViewBag.TurnstileSiteKey = _configuration["Turnstile:SiteKey"];
        }

        private async Task<bool> ValidateTurnstileAsync()
        {
            var token = Request.Form["cf-turnstile-response"].FirstOrDefault();
            var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();

            return await _turnstileService.VerifyAsync(token ?? "", remoteIp);
        }


        // Home
        [HttpGet]
            public IActionResult Index()
            {
                var model = new SearchRoomViewModel
                {
                    CheckInDate = DateTime.Today,
                    CheckOutDate = DateTime.Today.AddDays(1),
                    Adults = 1,
                    Children = 0,
                    Rooms = 1
                };

                return View(model);
            }

            // Rooms
            [HttpGet]
            public async Task<IActionResult> Rooms(SearchRoomViewModel search)
            {
                if (search.CheckInDate == default)
                    search.CheckInDate = DateTime.Today;

                if (search.CheckOutDate == default)
                    search.CheckOutDate = DateTime.Today.AddDays(1);

                var rooms = await _context.Rooms

                .Include(x => x.RoomType)

                .Where(x =>
                    x.IsActive &&
                    x.Status == "Available")

                .OrderBy(x => x.Price)

                .Select(x => new RoomCardViewModel
                {
                    Id = x.Id,

                    RoomNumber = x.RoomNumber,
                    RoomType = x.RoomType!.Name,
                    DownPayment = 0,
                    Capacity = x.Capacity,
                    MaxAdults = x.RoomType.MaxAdults,
                    MaxChildren = x.RoomType.MaxChildren,
                    BedType = x.RoomType.BedType,
                    ViewType = x.RoomType.ViewType,
                    ImagePath = x.ImagePath!,
                    IsSmoking = x.IsSmoking
                }).ToListAsync();

                ViewBag.Search = search;

                return View(rooms);
            }

            // Reservation
            [HttpGet]
            public IActionResult Reservation()
            {
            LoadTurnstileSiteKey();
            var model = new GuestReservationViewModel
                {
                    CheckInDate = DateTime.Today,
                    CheckOutDate = DateTime.Today.AddDays(1),
                    Adults = 1,
                    Children = 0
                };

                return View(model);
            }

        // Recommended Rooms
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecommendedRooms(GuestReservationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                LoadTurnstileSiteKey();
                return View("Reservation", model);
            }

            if (!await ValidateTurnstileAsync())
            {
                ModelState.AddModelError("", "Security verification failed. Please try again.");
                LoadTurnstileSiteKey();
                return View("Reservation", model);
            }

            var settings = await _context.HotelSettings.FirstAsync();

            var rooms = await _context.Rooms
                .Include(x => x.RoomType)
                .Where(x =>
                    x.IsActive &&
                    x.Status == "Available" &&
                    x.RoomType.MaxAdults >= model.Adults &&
                    x.RoomType.MaxChildren >= model.Children &&
                    !_context.Reservations.Any(r =>
                        r.RoomId == x.Id &&
                        r.Status != "Cancelled" &&
                        model.CheckInDate < r.CheckOutDate &&
                        model.CheckOutDate > r.CheckInDate))
                .OrderBy(x => x.Price)
                .Select(x => new RecommendedRoomViewModel
                {
                    Id = x.Id,
                    RoomNumber = x.RoomNumber,
                    RoomType = x.RoomType.Name,
                    DownPayment = x.Price * (settings.DownPaymentPercentage / 100m),
                    MaxAdults = x.RoomType.MaxAdults,
                    MaxChildren = x.RoomType.MaxChildren,
                    BedType = x.RoomType.BedType,
                    ViewType = x.RoomType.ViewType,
                    ImagePath = x.ImagePath!,
                    IsSmoking = x.IsSmoking,
                    RecommendationScore = 0
                })
                .ToListAsync();

            const int CapacityWeight = 5;
            const int ChildrenWeight = 5;
            const int SmokingWeight = 10;
            const int BedWeight = 10;
            const int ViewWeight = 10;

            foreach (var room in rooms)
            {
                int score = 100;

                if (room.MaxAdults > model.Adults)
                    score -= CapacityWeight;

                if (room.MaxChildren > model.Children)
                    score -= ChildrenWeight;

                if (model.SmokingPreference != room.IsSmoking)
                    score -= SmokingWeight;

                if (!string.IsNullOrWhiteSpace(model.PreferredBedType) &&
                    room.BedType != model.PreferredBedType)
                    score -= BedWeight;

                if (!string.IsNullOrWhiteSpace(model.PreferredViewType) &&
                    room.ViewType != model.PreferredViewType)
                    score -= ViewWeight;

                room.RecommendationScore = score;
            }

            ViewBag.Reservation = model;

            return View(rooms
                .OrderByDescending(x => x.RecommendationScore)
                .ThenBy(x => x.DownPayment)
                .ToList());
        }
        private async Task LoadReservationSummaryData(int roomId)
        {
            var room = await _context.Rooms
                .Include(x => x.RoomType)
                .FirstOrDefaultAsync(x => x.Id == roomId);

            ViewBag.Room = room;

            if (room != null)
                ViewBag.DownPayment = await CalculateDownPayment(room.Price);

            LoadTurnstileSiteKey();
        }


        // Reservation Summary

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReservationSummary(ReservationSummaryViewModel model)
        {
            await LoadReservationSummaryData(model.RoomId);

            if (ViewBag.Room == null)
                return NotFound();

            return View(model);
        }

        // Confirm Reservation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmReservation(ReservationSummaryViewModel model)
        {
            if (!await ValidateTurnstileAsync())
            {
                ModelState.AddModelError("", "Security verification failed. Please try again.");
                await LoadReservationSummaryData(model.RoomId);
                return View("ReservationSummary", model);
            }

            if (!ModelState.IsValid)
            {
                await LoadReservationSummaryData(model.RoomId);
                return View("ReservationSummary", model);
            }

            var roomEntity = await _context.Rooms
                .Include(x => x.RoomType)
                .FirstOrDefaultAsync(x => x.Id == model.RoomId);

            if (roomEntity == null)
                return NotFound();

            if (model.CheckOutDate <= model.CheckInDate)
            {
                ModelState.AddModelError("", "Check-out date must be after check-in date.");
                await LoadReservationSummaryData(model.RoomId);
                return View("ReservationSummary", model);
            }

            bool roomUnavailable = await _context.Reservations.AnyAsync(x =>
                x.RoomId == model.RoomId &&
                x.Status != "Cancelled" &&
                model.CheckInDate < x.CheckOutDate &&
                model.CheckOutDate > x.CheckInDate);

            if (roomUnavailable)
            {
                ModelState.AddModelError("", "The selected room is no longer available for your chosen dates.");
                await LoadReservationSummaryData(model.RoomId);
                return View("ReservationSummary", model);
            }

            var guest = await _context.Guests
                .FirstOrDefaultAsync(x => x.Email == model.Email);

            if (guest == null)
            {
                guest = new Models.Guest.Guest
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    ContactNumber = model.ContactNumber,
                    Address = model.Address,
                    CreatedDate = DateTime.Now
                };

                _context.Guests.Add(guest);
                await _context.SaveChangesAsync();
            }

            decimal totalAmount = roomEntity.Price * (decimal)(model.CheckOutDate.Date - model.CheckInDate.Date).TotalDays;
            decimal downPayment = await CalculateDownPayment(roomEntity.Price);

            var reservation = new Models.Reservation.Reservation
            {
                ReservationNumber = $"RSV-{DateTime.Now:yyyyMMddHHmmss}",
                GuestId = guest.Id,
                RoomId = roomEntity.Id,
                CheckInDate = model.CheckInDate,
                CheckOutDate = model.CheckOutDate,
                Adults = model.Adults,
                Children = model.Children,
                SpecialRequest = model.SpecialRequest,
                Status = "Pending",
                TotalAmount = totalAmount,
                DownPayment = downPayment,
                PaymentStatus = "Pending",
                ReservationSource = "Online",
                CreatedDate = DateTime.Now,
                PaymentDueDate = DateTime.Now.AddMinutes(30),
                CreatedBy = "Guest"
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            await _realtimeNotifier.ReservationStatusUpdated(reservation.Id, reservation.Status);

            TempData["Success"] = "Reservation created successfully.";

            return RedirectToAction(nameof(ReservationCreated), new { reservationId = reservation.Id });
        }
        // Reservation Created
        [HttpGet]
        public async Task<IActionResult> ReservationCreated(int reservationId)
        {
            var reservation = await _context.Reservations
                .Include(x => x.Guest)
                .Include(x => x.Room)
                    .ThenInclude(x => x.RoomType)
                .FirstOrDefaultAsync(x => x.Id == reservationId);

            if (reservation == null)
                return RedirectToAction(nameof(Index));

            return View(reservation);
        }

        // Calculate Downpayment
        private async Task<decimal> CalculateDownPayment(decimal roomPrice)
            {
                var settings = await _context.HotelSettings
                    .FirstAsync();

                return roomPrice *
                    (settings.DownPaymentPercentage / 100m);
            }



        [HttpGet]
        public IActionResult ReservationStatus()

        {
            LoadTurnstileSiteKey();
            return View(new ReservationStatusSearchViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("ReservationStatusLimit")]
        public async Task<IActionResult> ReservationStatus(ReservationStatusSearchViewModel model)
        {
            if (!ModelState.IsValid)
            {
                LoadTurnstileSiteKey();
                return View(model);
            }

            if (!await ValidateTurnstileAsync())
            {
                ModelState.AddModelError("", "Security verification failed. Please try again.");
                LoadTurnstileSiteKey();
                return View(model);
            }

            var reservationNumber = model.ReservationNumber.Trim().ToUpperInvariant();
            var email = model.Email.Trim().ToLowerInvariant();

            var reservation = await _context.Reservations
                .AsNoTracking()
                .Include(x => x.Guest)
                .Include(x => x.Room)
                    .ThenInclude(x => x.RoomType)
                .FirstOrDefaultAsync(x =>
                    x.ReservationNumber == reservationNumber &&
                    x.Guest != null &&
                    x.Guest.Email.ToLower() == email);

            if (reservation == null)
            {
                ModelState.AddModelError(
                    "",
                    "No reservation was found using the provided reservation number and email address.");
                LoadTurnstileSiteKey();
                return View(model);
            }

            model.Result = new ReservationStatusResultViewModel
            {
                ReservationNumber = reservation.ReservationNumber,
                GuestName = $"{reservation.Guest!.FirstName} {reservation.Guest.LastName}",
                RoomType = reservation.Room!.RoomType!.Name,
                CheckInDate = reservation.CheckInDate,
                CheckOutDate = reservation.CheckOutDate,
                ReservationStatus = reservation.Status,
                PaymentStatus = reservation.PaymentStatus,
                TotalAmount = reservation.TotalAmount,
                DownPayment = reservation.DownPayment,
                CheckInReminder = "Please check in before 2:00 PM on your scheduled check-in date."
            };

            LoadTurnstileSiteKey();
            return View(model);
        }
    }


    }       