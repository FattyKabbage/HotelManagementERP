using HotelManagementERP.Data;
using HotelManagementERP.Services.Realtime;
using HotelManagementERP.ViewModel.Room;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementERP.Controllers
{
    [Authorize]
    public class RoomController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public RoomController(
            ApplicationDbContext context,
            IRealtimeNotifier realtimeNotifier)
        {
            _context = context;
            _realtimeNotifier = realtimeNotifier;
        }
        public IActionResult Index()
        {
            var rooms = _context.Rooms
                .Include(r => r.RoomType)
                .Select(r => new RoomViewModel
                {
                    Id = r.Id,
                    RoomNumber = r.RoomNumber,
                    RoomTypeId = r.RoomTypeId,
                    RoomType = r.RoomType != null
                        ? r.RoomType.Name
                        : "",

                    Floor = r.Floor,
                    Capacity = r.Capacity,
                    Price = r.Price,
                    Status = r.Status,
                    Description = r.Description ?? "",
                    ImagePath = r.ImagePath ?? "",
                    IsSmoking = r.IsSmoking,
                    IsActive = r.IsActive
                })
                .ToList();

            var model = new RoomDashboardViewModel
            {
                Rooms = rooms,

                TotalRooms =
                    _context.Rooms.Count(),

                AvailableRooms =
                    _context.Rooms.Count(x =>
                        x.Status == "Available"),

                OccupiedRooms =
                    _context.Rooms.Count(x =>
                        x.Status == "Occupied"),

                ReservedRooms =
                    _context.Rooms.Count(x =>
                        x.Status == "Reserved"),

                CleaningRooms =
                    _context.Rooms.Count(x =>
                        x.Status == "Cleaning"),

                MaintenanceRooms =
                    _context.Rooms.Count(x =>
                        x.Status == "Maintenance")
            };

            return View(model);
        }

        public IActionResult Details(int id)
        {
            return View();
        }



        // GET: Room/Create
        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult Create()
        {
            ViewBag.RoomTypes = _context.RoomTypes
                .OrderBy(x => x.Name)
                .ToList();

            var model = new CreateRoomViewModel();

            return View(model);
        }
        //Post room/create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create(CreateRoomViewModel model)
        {
            ViewBag.RoomTypes = _context.RoomTypes
                .OrderBy(x => x.Name)
                .ToList();

            if (!ModelState.IsValid)
                return View(model);

            model.RoomNumber = model.RoomNumber.Trim();

            bool roomExists = await _context.Rooms
                .AnyAsync(x => x.RoomNumber == model.RoomNumber);

            if (roomExists)
            {
                ModelState.AddModelError(
                    "RoomNumber",
                    "Room number already exists.");

                return View(model);
            }

            var roomType = await _context.RoomTypes
                .FirstOrDefaultAsync(x => x.Id == model.RoomTypeId);

            if (roomType == null)
            {
                ModelState.AddModelError(
                    "RoomTypeId",
                    "Invalid room type.");

                return View(model);
            }

            string imagePath = "/images/default-room.jpg";

            if (model.ImageFile != null)
            {
                string[] allowed =
                {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

                string extension = Path.GetExtension(model.ImageFile.FileName)
                    .ToLower();

                if (!allowed.Contains(extension))
                {
                    ModelState.AddModelError(
                        "ImageFile",
                        "Only JPG, JPEG, PNG and WEBP are allowed.");

                    return View(model);
                }

                if (model.ImageFile.Length > 5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        "ImageFile",
                        "Maximum file size is 5MB.");

                    return View(model);
                }

                string fileName = $"{Guid.NewGuid()}{extension}";

                string folder = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images/rooms");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fullPath = Path.Combine(folder, fileName);

                using var stream = new FileStream(
                    fullPath,
                    FileMode.Create);

                await model.ImageFile.CopyToAsync(stream);

                imagePath = "/images/rooms/" + fileName;
            }

            var room = new Models.Room.Room
            {
                RoomNumber = model.RoomNumber,

                RoomTypeId = roomType.Id,

                Floor = model.Floor,

                Capacity = roomType.MaxAdults + roomType.MaxChildren,

                Price = roomType.BaseRate ?? 0,

                Description = roomType.Description,

                Status = "Available",

                ImagePath = imagePath,

                IsSmoking = model.IsSmoking,

                IsActive = true,

                CreatedDate = DateTime.Now
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            await _realtimeNotifier.RoomStatusUpdated(
                room.Id,
                room.RoomNumber,
                room.Status);

            TempData["Success"] =
                $"Room {room.RoomNumber} created successfully.";

            return RedirectToAction(nameof(Index));
        }
        //generate room number
        [HttpGet]
        public async Task<IActionResult> GenerateRoomNumber(int floor)
        {
            var roomNumbers = await _context.Rooms
                .Where(x => x.Floor == floor)
                .Select(x => x.RoomNumber)
                .ToListAsync();

            int next = 1;

            if (roomNumbers.Any())
            {
                next = roomNumbers
                    .Select(x => int.Parse(x.Substring(1)))
                    .Max() + 1;
            }

            string roomNumber = $"{floor}{next:00}";

            return Json(roomNumber);
        }

        [HttpGet]
        public async Task<IActionResult> GetRoomType(int id)
        {
            var roomType = await _context.RoomTypes
                .FirstOrDefaultAsync(x => x.Id == id);

            if (roomType == null)
                return NotFound();

            return Json(new
            {
                price = roomType.BaseRate,

                capacity = $"{roomType.MaxAdults} Adult(s) / {roomType.MaxChildren} Child(ren)",

                bedType = roomType.BedType,

                viewType = roomType.ViewType,

                description = roomType.Description
            });
        }

        // EDIT ROOM (GET)

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult Edit(int id)
        {
            var room = _context.Rooms
                .FirstOrDefault(x => x.Id == id);

            if (room == null)
                return NotFound();

            ViewBag.RoomTypes = _context.RoomTypes
                .OrderBy(x => x.Name)
                .ToList();

            var model = new EditRoomViewModel
            {
                Id = room.Id,

                RoomNumber = room.RoomNumber,

                RoomTypeId = room.RoomTypeId,

                Floor = room.Floor,

                Status = room.Status,

                IsSmoking = room.IsSmoking,

                IsActive = room.IsActive,

                CurrentImagePath = room.ImagePath
            };

            return View(model);
        }

        // EDIT ROOM (POST)


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(
            EditRoomViewModel model)
        {
            ViewBag.RoomTypes =
                _context.RoomTypes
                .OrderBy(x => x.Name)
                .ToList();

            if (!ModelState.IsValid)
                return View(model);

            var room =
                await _context.Rooms
                .FirstOrDefaultAsync(x =>
                    x.Id == model.Id);

            if (room == null)
                return NotFound();

            bool duplicateRoom =
                await _context.Rooms.AnyAsync(x =>
                    x.RoomNumber == model.RoomNumber &&
                    x.Id != model.Id);

            if (duplicateRoom)
            {
                ModelState.AddModelError(
                    "RoomNumber",
                    "Room number already exists.");

                return View(model);
            }

            string imagePath =
                room.ImagePath ??
                "/images/default-room.jpg";

            if (model.ImageFile != null)
            {
                string[] allowed =
                {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

                string extension =
                    Path.GetExtension(
                        model.ImageFile.FileName)
                    .ToLower();

                if (!allowed.Contains(extension))
                {
                    ModelState.AddModelError(
                        "ImageFile",
                        "Only JPG, JPEG, PNG and WEBP files are allowed.");

                    return View(model);
                }

                if (model.ImageFile.Length >
                    5 * 1024 * 1024)
                {
                    ModelState.AddModelError(
                        "ImageFile",
                        "Maximum file size is 5 MB.");

                    return View(model);
                }

                string fileName =
                    $"{Guid.NewGuid()}{extension}";

                string folder =
                    Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/images/rooms");

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string fullPath =
                    Path.Combine(folder, fileName);

                using (var stream =
                    new FileStream(
                        fullPath,
                        FileMode.Create))
                {
                    await model.ImageFile
                        .CopyToAsync(stream);
                }

                imagePath =
                    "/images/rooms/" + fileName;
            }

            room.RoomNumber = model.RoomNumber;
            room.RoomTypeId = model.RoomTypeId;
            room.Floor = model.Floor;
            room.Capacity = model.Capacity;
            room.Price = model.Price;
            room.Status = model.Status;
            room.Description = model.Description;
            room.IsSmoking = model.IsSmoking;
            room.IsActive = model.IsActive;
            room.ImagePath = imagePath;

            room.UpdatedDate =
                DateTime.Now;

            await _context.SaveChangesAsync();

            await _realtimeNotifier.RoomStatusUpdated(
                room.Id,
                room.RoomNumber,
                room.Status);

            TempData["Success"] =
                $"Room {room.RoomNumber} updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            return View();
        }

        //RoomDetails
        [HttpGet]
        public IActionResult GetRoomDetails(int id)
        {
            var room = _context.Rooms
                .Include(x => x.RoomType)
                .Where(x => x.Id == id)
                .Select(x => new RoomDetailsViewModel
                {
                    Id = x.Id,
                    RoomNumber = x.RoomNumber,
                    RoomType = x.RoomType != null
    ? x.RoomType.Name
    : "",
                    Floor = x.Floor,
                    Capacity = x.Capacity,
                    Price = x.Price,
                    Status = x.Status,
                    Description = x.Description,
                    ImagePath = string.IsNullOrEmpty(x.ImagePath)
    ? "/images/default-room.jpg"
    : x.ImagePath,
                    IsSmoking = x.IsSmoking,
                    IsActive = x.IsActive
                })
                .FirstOrDefault();

            if (room == null)
                return NotFound();

            return Json(room);
        }

     
    }
}