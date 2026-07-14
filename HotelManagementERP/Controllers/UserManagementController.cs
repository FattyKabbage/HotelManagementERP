using HotelManagementERP.Data;
using HotelManagementERP.Models.Identity;
using HotelManagementERP.ViewModel.UserManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace HotelManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class UserManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserManagementController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        //Dashboard
        [HttpGet]
        public async Task<IActionResult> Index(
        string searchTerm = "",
        string role = "All",
        string status = "All")
        {
            var users = await _userManager.Users.ToListAsync();

            var userList = new List<UserViewModel>();

            foreach (var user in users)
            {
                var userRole = (await _userManager.GetRolesAsync(user))
                    .FirstOrDefault() ?? "No Role";

                userList.Add(new UserViewModel
                {
                    Id = user.Id,
                    EmployeeNo = user.EmployeeNo,
                    FullName = $"{user.FirstName} {user.LastName}",
                    Email = user.Email ?? "",
                    PhoneNumber = user.PhoneNumber,
                    Role = userRole,
                    IsActive = user.IsActive,
                    IsOnDuty = user.IsOnDuty,
                    LastLogin = user.LastLogin,
                    ProfilePicture = user.ProfilePicture
                });
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                userList = userList.Where(x =>
                    x.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    x.EmployeeNo.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    x.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (role != "All")
                userList = userList.Where(x => x.Role == role).ToList();

            if (status == "Active")
                userList = userList.Where(x => x.IsActive).ToList();

            if (status == "Inactive")
                userList = userList.Where(x => !x.IsActive).ToList();

            var model = new UserDashboardViewModel
            {
                Users = userList.OrderBy(x => x.FullName).ToList(),

                TotalUsers = users.Count,

                ActiveUsers = users.Count(x => x.IsActive),

                InactiveUsers = users.Count(x => !x.IsActive),

                OnDutyUsers = users.Count(x => x.IsOnDuty)
            };

            ViewBag.SearchTerm = searchTerm;
            ViewBag.Role = role;
            ViewBag.Status = status;

            return View(model);
        }

        //Create User
        // GET
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CreateUserViewModel
            {
                EmployeeNo = await GenerateEmployeeNo(),

                HireDate = DateTime.Today,

                Password = "Hotel@123",

                Roles = new()
                {
                    new("Manager","Manager"),
                    new("Receptionist","Receptionist"),
                    new("Housekeeping","Housekeeping")
                }
            };

            return View(model);
        }

        //post create user
        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {

            model.Roles = new()
            {
                new("Manager","Manager"),
                new("Receptionist","Receptionist"),
                new("Housekeeping","Housekeeping")
            };

            if (!ModelState.IsValid)
                return View(model);

            if (await _userManager.Users.AnyAsync(x => x.EmployeeNo == model.EmployeeNo))
            {
                ModelState.AddModelError(nameof(model.EmployeeNo),
                    "Employee Number already exists.");

                return View(model);
            }

            if (await _userManager.FindByEmailAsync(model.Email) != null)
            {
                ModelState.AddModelError(nameof(model.Email),
                    "Email already exists.");

                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,

                EmployeeNo = model.EmployeeNo,

                FirstName = model.FirstName,
                LastName = model.LastName,

                PhoneNumber = model.PhoneNumber,
                Address = model.Address,

                HireDate = model.HireDate,

                IsActive = true,
                IsOnDuty = false,

                CreatedDate = DateTime.Now,
                CreatedBy = User.Identity?.Name
            };

            var result = await _userManager.CreateAsync(user, "Hotel@123");

            if (!result.Succeeded)
            {
                var errors = string.Join("\n", result.Errors.Select(x => x.Description));

                TempData["IdentityError"] = errors;

                return RedirectToAction(nameof(Create));
            }

            await _userManager.AddToRoleAsync(user, model.Role);

            TempData["Success"] = "User account created successfully.";

            return RedirectToAction(nameof(Index));
        }

        //generate employee num
        private async Task<string> GenerateEmployeeNo()
        {
            var users = await _userManager.Users
                .Select(x => x.EmployeeNo)
                .ToListAsync();

            int nextNumber = 1;

            if (users.Any())
            {
                nextNumber = users
                    .Select(x =>
                    {
                        if (string.IsNullOrWhiteSpace(x))
                            return 0;

                        return int.TryParse(x.Replace("EMP-", ""), out int n)
                            ? n
                            : 0;
                    })
                    .Max() + 1;
            }

            return $"EMP-{nextNumber:0000}";
        }

        //details modal:
        [HttpGet]
        public async Task<IActionResult> GetUser(string id)
        {
            var user = await _userManager.Users
                .FirstOrDefaultAsync(x => x.Id == id);

            if (user == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            return Json(new
            {
                employeeNo = user.EmployeeNo,
                fullName = $"{user.FirstName} {user.LastName}",
                username = user.UserName,
                email = user.Email,
                phone = user.PhoneNumber,
                address = user.Address,
                hireDate = user.HireDate?.ToString("MMM dd, yyyy"),
                role = roles.FirstOrDefault() ?? "-",
                status = user.IsActive ? "Active" : "Inactive",
                lastLogin = user.LastLogin?.ToString("MMM dd, yyyy hh:mm tt"),
                lastLogout = user.LastLogout?.ToString("MMM dd, yyyy hh:mm tt"),
                createdBy = user.CreatedBy,
                createdDate = user.CreatedDate.ToString("MMM dd, yyyy hh:mm tt")
            });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(string id, string? reason)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            if (user.IsActive)
            {
                user.IsActive = false;
                user.IsOnDuty = false;

                user.DeactivatedBy = User.Identity?.Name;
                user.DeactivatedDate = DateTime.Now;
                user.DeactivationReason = reason;

                TempData["Success"] = "User deactivated successfully.";
            }
            else
            {
                user.IsActive = true;

                user.DeactivatedBy = null;
                user.DeactivatedDate = null;
                user.DeactivationReason = null;

                TempData["Success"] = "User activated successfully.";
            }

            user.UpdatedBy = User.Identity?.Name;
            user.UpdatedDate = DateTime.Now;

            await _userManager.UpdateAsync(user);

            return RedirectToAction(nameof(Index));

            user.UpdatedBy = User.Identity?.Name;
            user.UpdatedDate = DateTime.Now;

            await _userManager.UpdateAsync(user);

            return RedirectToAction(nameof(Index));
        }

    }
}