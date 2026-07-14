using HotelManagementERP.Data;
using HotelManagementERP.Models.Guest;
using HotelManagementERP.ViewModel.Guest;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin,Manager,Receptionist")]
    public class GuestController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GuestController(ApplicationDbContext context)
        {
            _context = context;
        }

       
        // INDEX
        

        [HttpGet]
        public IActionResult Index(string searchTerm = "")
        {
            var query = _context.Guests.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(x =>
                    x.FirstName.Contains(searchTerm) ||
                    x.LastName.Contains(searchTerm) ||
                    x.Email.Contains(searchTerm) ||
                    x.ContactNumber.Contains(searchTerm));
            }

            var guests = query
                .OrderByDescending(x => x.CreatedDate)
                .Select(x => new GuestViewModel
                {
                    Id = x.Id,
                    FullName = x.FirstName + " " + x.LastName,
                    Email = x.Email,
                    ContactNumber = x.ContactNumber,
                    Address = x.Address,
                    CreatedDate = x.CreatedDate
                })
                .ToList();

            var model = new GuestDashboardViewModel
            {
                Guests = guests,

                TotalGuests = _context.Guests.Count(),

                GuestsAddedToday =
                    _context.Guests.Count(x =>
                        x.CreatedDate.Date ==
                        DateTime.Today),

                GuestsAddedThisMonth =
                    _context.Guests.Count(x =>
                        x.CreatedDate.Month ==
                        DateTime.Today.Month &&
                        x.CreatedDate.Year ==
                        DateTime.Today.Year)
            };

            ViewBag.SearchTerm = searchTerm;

            return View(model);
        }


        // DETAILS
       

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var guest = await _context.Guests
                .FirstOrDefaultAsync(x => x.Id == id);

            if (guest == null)
            {
                return NotFound();
            }

            var model = new GuestViewModel
            {
                Id = guest.Id,
                FullName = guest.FirstName + " " + guest.LastName,
                Email = guest.Email,
                ContactNumber = guest.ContactNumber,
                Address = guest.Address,
                CreatedDate = guest.CreatedDate
            };

            return View(model);
        }

       
        // CREATE GET
       

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        
        // CREATE POST
        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateGuestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool emailExists =
                await _context.Guests.AnyAsync(x =>
                    x.Email == model.Email);

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email",
                    "Email already exists.");

                return View(model);
            }

            bool contactExists =
                await _context.Guests.AnyAsync(x =>
                    x.ContactNumber ==
                    model.ContactNumber);

            if (contactExists)
            {
                ModelState.AddModelError(
                    "ContactNumber",
                    "Contact number already exists.");

                return View(model);
            }

            var guest = new Guest
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                Email = model.Email.Trim(),
                ContactNumber = model.ContactNumber.Trim(),
                Address = model.Address?.Trim(),
                CreatedDate = DateTime.Now
            };

            _context.Guests.Add(guest);

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Guest created successfully.";

            return RedirectToAction(nameof(Index));
        }

        
        // EDIT GET Guests 
      

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var guest = await _context.Guests
                .FirstOrDefaultAsync(x => x.Id == id);

            if (guest == null)
            {
                return NotFound();
            }

            var model = new EditGuestViewModel
            {
                Id = guest.Id,
                FirstName = guest.FirstName,
                LastName = guest.LastName,
                Email = guest.Email,
                ContactNumber = guest.ContactNumber,
                Address = guest.Address
            };

            return View(model);
        }

        // EDIT POST
       

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            EditGuestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var guest =
                await _context.Guests
                .FirstOrDefaultAsync(x =>
                    x.Id == model.Id);

            if (guest == null)
            {
                return NotFound();
            }

            bool emailExists =
                await _context.Guests.AnyAsync(x =>
                    x.Email == model.Email &&
                    x.Id != model.Id);

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email",
                    "Email already exists.");

                return View(model);
            }

            bool contactExists =
                await _context.Guests.AnyAsync(x =>
                    x.ContactNumber ==
                    model.ContactNumber &&
                    x.Id != model.Id);

            if (contactExists)
            {
                ModelState.AddModelError(
                    "ContactNumber",
                    "Contact number already exists.");

                return View(model);
            }

            guest.FirstName =
                model.FirstName.Trim();

            guest.LastName =
                model.LastName.Trim();

            guest.Email =
                model.Email.Trim();

            guest.ContactNumber =
                model.ContactNumber.Trim();

            guest.Address =
                model.Address?.Trim();

            guest.UpdatedDate =
                DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Guest updated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}