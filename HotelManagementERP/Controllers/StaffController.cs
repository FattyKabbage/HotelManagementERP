using HotelManagementERP.Models.Identity;
using HotelManagementERP.ViewModel.Staff;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin,Manager")]
    public class StaffController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public StaffController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // INDEX
        [HttpGet]
        public async Task<IActionResult> Index(string searchTerm = "")
        {
            var users = await _userManager.Users.OrderBy(x => x.FirstName).ToListAsync();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                users = users.Where(x =>
                    x.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    x.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    x.Email!.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var staffs = new List<StaffViewModel>();

            foreach (var user in users)
            {
                var role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? "";

                staffs.Add(new StaffViewModel
                {
                    Id = user.Id,
                    EmployeeNo = user.EmployeeNo,
                    FullName = user.FullName,
                    Role = role,
                    Email = user.Email ?? "",
                    ContactNumber = user.PhoneNumber ?? "",
                    IsActive = user.IsActive,
                    IsOnDuty = user.IsOnDuty,
                    LastLogin = user.LastLogin
                });
            }

            var model = new StaffDashboardViewModel
            {
                Staffs = staffs,
                TotalEmployees = staffs.Count,
                ActiveEmployees = staffs.Count(x => x.IsActive),
                OnDutyEmployees = staffs.Count(x => x.IsOnDuty),
                InactiveEmployees = staffs.Count(x => !x.IsActive)
            };

            ViewBag.SearchTerm = searchTerm;

            return View(model);
        }

        // DETAILS
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var user = await _userManager.Users.FirstOrDefaultAsync(x => x.Id == id);

            if (user == null)
                return NotFound();

            var role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? "";

            var model = new StaffDetailsViewModel
            {
                Id = user.Id,
                EmployeeNo = user.EmployeeNo,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? "",
                ContactNumber = user.PhoneNumber ?? "",
                Address = user.Address ?? "",
                HireDate = user.HireDate,
                Role = role,
                IsActive = user.IsActive,
                IsOnDuty = user.IsOnDuty,
                CreatedDate = user.CreatedDate,
                UpdatedDate = user.UpdatedDate,
                CreatedBy = user.CreatedBy,
                UpdatedBy = user.UpdatedBy,
                LastLogin = user.LastLogin,
                LastLogout = user.LastLogout
            };

            return View(model);
        }

        // CREATE
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CreateStaffViewModel
            {
                Roles = await GetRoles()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateStaffViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Roles = await GetRoles();
                return View(model);
            }

            var existingUser = await _userManager.FindByEmailAsync(model.Email);

            if (existingUser != null)
            {
                ModelState.AddModelError("Email", "Email already exists.");
                model.Roles = await GetRoles();
                return View(model);
            }
            var employeeNo = await GenerateEmployeeNumber(model.Role);

            var user = new ApplicationUser
            {
                EmployeeNo = employeeNo,
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.ContactNumber,
                Address = model.Address,
                IsActive = true,
                IsOnDuty = false,
                CreatedDate = DateTime.Now,
                CreatedBy = User.Identity?.Name
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                model.Roles = await GetRoles();
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, model.Role);

            TempData["Success"] = "Staff created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // EDIT
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            var role = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? "";

            var model = new EditStaffViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? "",
                ContactNumber = user.PhoneNumber ?? "",
                Address = user.Address,
                IsActive = user.IsActive,
                IsOnDuty = user.IsOnDuty,
                Role = role,
                Roles = await GetRoles()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditStaffViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Roles = await GetRoles();
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);

            if (user == null)
                return NotFound();

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Email = model.Email;
            user.UserName = model.Email;
            user.PhoneNumber = model.ContactNumber;
            user.Address = model.Address;
            user.IsActive = model.IsActive;
            user.IsOnDuty = model.IsOnDuty;
            user.UpdatedDate = DateTime.Now;
            user.UpdatedBy = User.Identity?.Name;

            var currentRoles = await _userManager.GetRolesAsync(user);

            if (currentRoles.Any())
                await _userManager.RemoveFromRolesAsync(user, currentRoles);

            await _userManager.AddToRoleAsync(user, model.Role);
            await _userManager.UpdateAsync(user);

            TempData["Success"] = "Staff updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // ACTIVATE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            user.IsActive = true;
            user.UpdatedDate = DateTime.Now;
            user.UpdatedBy = User.Identity?.Name;

            await _userManager.UpdateAsync(user);

            TempData["Success"] = "Staff activated successfully.";

            return RedirectToAction(nameof(Index));
        }

        //D`eactvate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deactivate(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            user.IsActive = false;
            user.IsOnDuty = false;
            user.UpdatedDate = DateTime.Now;
            user.UpdatedBy = User.Identity?.Name;

            await _userManager.UpdateAsync(user);

            TempData["Success"] = "Staff deactivated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // RESET PASSWORD
        [HttpGet]
        public async Task<IActionResult> ResetPassword(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            return View(new ResetPasswordViewModel
            {
                Id = user.Id
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(model.Id);

            if (user == null)
                return NotFound();

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
            user.UpdatedDate = DateTime.Now;
            user.UpdatedBy = User.Identity?.Name;

            await _userManager.UpdateAsync(user);



            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            TempData["Success"] = "Password reset successfully.";

            return RedirectToAction(nameof(Index));
        }
        // PRIVATE METHODS
        private async Task<List<SelectListItem>> GetRoles()
        {
            return await _roleManager.Roles
                .Where(x => x.Name != "SuperAdmin")
                .OrderBy(x => x.Name)
                .Select(x => new SelectListItem
                {
                    Value = x.Name!,
                    Text = x.Name!
                })
                .ToListAsync();
        }

        private async Task<string> GenerateEmployeeNumber(string role)
        {
            var prefix = role switch
            {
                "Manager" => "MGR",
                "Receptionist" => "REC",
                "Housekeeping" => "HK",
                "SuperAdmin" => "ADM",
                _ => "EMP"
            };

            var count = await _userManager.Users.CountAsync(x => x.EmployeeNo.StartsWith(prefix));

            return $"{prefix}-{(count + 1):D3}";
        }
    }
}