using HotelManagementERP.Data;
using HotelManagementERP.Models.Identity;
using HotelManagementERP.Services.Email;
using HotelManagementERP.ViewModel.UserManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace HotelManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class UserManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IEmailService _emailService;
        private readonly ILogger<UserManagementController> _logger;

        public UserManagementController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IEmailService emailService,
            ILogger<UserManagementController> logger)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _emailService = emailService;
            _logger = logger;
        }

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

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CreateUserViewModel
            {
                EmployeeNo = await GenerateEmployeeNo(),
                HireDate = DateTime.Today,
                Roles = GetAssignableRoles()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            model.Roles = GetAssignableRoles();

            if (!ModelState.IsValid)
                return View(model);

            model.Email = model.Email.Trim();

            if (await _userManager.Users.AnyAsync(x => x.EmployeeNo == model.EmployeeNo))
            {
                ModelState.AddModelError(nameof(model.EmployeeNo), "Employee Number already exists.");
                return View(model);
            }

            if (await _userManager.FindByEmailAsync(model.Email) != null)
            {
                ModelState.AddModelError(nameof(model.Email), "Email already exists.");
                return View(model);
            }

            if (!await _roleManager.RoleExistsAsync(model.Role))
            {
                ModelState.AddModelError(nameof(model.Role), "Selected role does not exist.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = false,
                EmployeeNo = model.EmployeeNo,
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                PhoneNumber = model.PhoneNumber,
                Address = model.Address,
                HireDate = model.HireDate,
                IsActive = false,
                IsOnDuty = false,
                CreatedDate = DateTime.Now,
                CreatedBy = User.Identity?.Name
            };

            var result = await _userManager.CreateAsync(user);

            if (!result.Succeeded)
            {
                TempData["IdentityError"] = string.Join("\n", result.Errors.Select(x => x.Description));
                return RedirectToAction(nameof(Create));
            }

            var roleResult = await _userManager.AddToRoleAsync(user, model.Role);

            if (!roleResult.Succeeded)
            {
                TempData["IdentityError"] = string.Join("\n", roleResult.Errors.Select(x => x.Description));
                return RedirectToAction(nameof(Index));
            }

            var activationLink = await GenerateActivationLink(user);

            try
            {
                await _emailService.SendAccountActivation(user.Id, activationLink);

                TempData["Success"] = "User account created successfully. An activation email was sent to the employee.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Activation email failed for user {UserId}.", user.Id);

                TempData["Error"] = "User account was created, but the activation email failed to send. Please check SMTP settings.";
            }

            return RedirectToAction(nameof(Index));
        }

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
                status = user.IsActive ? "Active" : user.EmailConfirmed ? "Inactive" : "Pending Activation",
                lastLogin = user.LastLogin?.ToString("MMM dd, yyyy hh:mm tt"),
                lastLogout = user.LastLogout?.ToString("MMM dd, yyyy hh:mm tt"),
                passwordChangedDate = user.PasswordChangedDate?.ToString("MMM dd, yyyy hh:mm tt"),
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
                if (!user.EmailConfirmed)
                {
                    TempData["Error"] = "This user has not activated the account yet. Activation must be completed through the email link.";
                    return RedirectToAction(nameof(Index));
                }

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
        }

        private async Task<string> GenerateEmployeeNo()
        {
            var users = await _userManager.Users
                .Select(x => x.EmployeeNo)
                .ToListAsync();

            var nextNumber = 1;

            if (users.Any())
            {
                nextNumber = users
                    .Select(x =>
                    {
                        if (string.IsNullOrWhiteSpace(x))
                            return 0;

                        return int.TryParse(x.Replace("EMP-", ""), out var n)
                            ? n
                            : 0;
                    })
                    .Max() + 1;
            }

            return $"EMP-{nextNumber:0000}";
        }

        private List<SelectListItem> GetAssignableRoles()
        {
            return new()
            {
                new SelectListItem("Manager", "Manager"),
                new SelectListItem("Receptionist", "Receptionist"),
                new SelectListItem("Housekeeping", "Housekeeping")
            };
        }

        private async Task<string> GenerateActivationLink(ApplicationUser user)
        {
            var emailToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var passwordToken = await _userManager.GeneratePasswordResetTokenAsync(user);

            var encodedEmailToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(emailToken));
            var encodedPasswordToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(passwordToken));

            return Url.Action(
                "ActivateAccount",
                "Account",
                new
                {
                    userId = user.Id,
                    emailToken = encodedEmailToken,
                    passwordToken = encodedPasswordToken
                },
                Request.Scheme)!;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendResetLink(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            if (!user.EmailConfirmed)
            {
                TempData["Error"] = "This account is not activated yet. The user must activate the account first.";
                return RedirectToAction(nameof(Index));
            }

            if (!user.IsActive)
            {
                TempData["Error"] = "Password reset link cannot be sent to a deactivated account.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(user.Email))
            {
                TempData["Error"] = "This user has no email address.";
                return RedirectToAction(nameof(Index));
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var encodedToken = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(token));

            var resetLink = Url.Action(
                "ResetPassword",
                "Account",
                new
                {
                    userId = user.Id,
                    token = encodedToken
                },
                Request.Scheme)!;

            try
            {
                await _emailService.SendPasswordReset(user.Id, resetLink);

                TempData["Success"] = "Password reset link was sent successfully.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SuperAdmin password reset link failed for user {UserId}.", user.Id);

                TempData["Error"] = "Unable to send password reset link. Please check SMTP settings.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}