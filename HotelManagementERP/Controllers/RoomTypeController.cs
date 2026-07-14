using HotelManagementERP.Data;
using HotelManagementERP.Services.Realtime;
using HotelManagementERP.ViewModel.RoomType;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class RoomTypeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public RoomTypeController(
            ApplicationDbContext context,
            IRealtimeNotifier realtimeNotifier)
        {
            _context = context;
            _realtimeNotifier = realtimeNotifier;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = await _context.RoomTypes
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new RoomTypeViewModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    BaseRate = x.BaseRate,
                    MaxAdults = x.MaxAdults,
                    MaxChildren = x.MaxChildren,
                    BedType = x.BedType,
                    ViewType = x.ViewType
                })
                .ToListAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(RoomTypeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Unable to update room type. Please check the submitted information.";
                return RedirectToAction(nameof(Index));
            }

            var roomType = await _context.RoomTypes
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (roomType == null)
                return NotFound();

            var name = Clean(model.Name);
            var description = Clean(model.Description);
            var bedType = Clean(model.BedType);
            var viewType = Clean(model.ViewType);

            var hasChanges =
                Clean(roomType.Name) != name ||
                Clean(roomType.Description) != description ||
                roomType.BaseRate != model.BaseRate ||
                roomType.MaxAdults != model.MaxAdults ||
                roomType.MaxChildren != model.MaxChildren ||
                Clean(roomType.BedType) != bedType ||
                Clean(roomType.ViewType) != viewType;

            if (!hasChanges)
            {
                TempData["Error"] = "No changes were made.";
                return RedirectToAction(nameof(Index));
            }

            roomType.Name = name;
            roomType.Description = description;
            roomType.BaseRate = model.BaseRate;
            roomType.MaxAdults = model.MaxAdults;
            roomType.MaxChildren = model.MaxChildren;
            roomType.BedType = bedType;
            roomType.ViewType = viewType;

            var rooms = await _context.Rooms
                .Where(x => x.RoomTypeId == roomType.Id)
                .ToListAsync();

            foreach (var room in rooms)
            {
                room.Price = roomType.BaseRate ?? 0;
                room.Capacity = roomType.MaxAdults + roomType.MaxChildren;
                room.Description = roomType.Description;
                room.UpdatedDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            await _realtimeNotifier.RoomTypeUpdated(
                roomType.Id,
                roomType.Name);

            TempData["Success"] = $"'{roomType.Name}' updated successfully. Existing rooms were synchronized automatically.";

            return RedirectToAction(nameof(Index));
        }

        private static string Clean(string? value)
        {
            return value?.Trim() ?? "";
        }
    }
}