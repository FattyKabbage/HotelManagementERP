using HotelManagementERP.Models;
using HotelManagementERP.Models.Identity;
using HotelManagementERP.Services.Email;
using HotelManagementERP.ViewModel.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace HotelManagementERP.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager,
            IEmailService emailService,
            ILogger<AccountController> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _emailService = emailService;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Dashboard");

            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            ApplicationUser? user = model.Login.Contains("@")
                ? await _userManager.FindByEmailAsync(model.Login)
                : await _userManager.FindByNameAsync(model.Login);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(model);
            }

            if (!user.EmailConfirmed)
            {
                ModelState.AddModelError("", "Please activate your account through the email link sent by the administrator.");
                return View(model);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError("", "Your account has been deactivated.");
                return View(model);
            }

            if (await _userManager.IsLockedOutAsync(user))
            {
                ModelState.AddModelError("", "Too many failed login attempts. Please try again after 3 minutes.");
                return View(model);
            }

            await _signInManager.SignOutAsync();

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                user.LastLogin = DateTime.Now;
                user.IsOnDuty = true;

                await _userManager.ResetAccessFailedCountAsync(user);
                await _userManager.UpdateAsync(user);

                return RedirectToAction("Index", "Dashboard");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Too many failed login attempts. Please try again after 3 minutes.");
                return View(model);
            }

            ModelState.AddModelError("", "Invalid username or password.");

            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ActivateAccount(
            string userId,
            string emailToken,
            string passwordToken)
        {
            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(emailToken) ||
                string.IsNullOrWhiteSpace(passwordToken))
            {
                TempData["Error"] = "Invalid activation link.";
                return RedirectToAction(nameof(Login));
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                TempData["Error"] = "Account was not found.";
                return RedirectToAction(nameof(Login));
            }

            if (user.EmailConfirmed && user.IsActive)
            {
                TempData["Success"] = "Your account is already activated. You may sign in.";
                return RedirectToAction(nameof(Login));
            }

            var model = new ActivateAccountViewModel
            {
                UserId = userId,
                EmailToken = emailToken,
                PasswordToken = passwordToken
            };

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivateAccount(ActivateAccountViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user == null)
            {
                TempData["Error"] = "Account was not found.";
                return RedirectToAction(nameof(Login));
            }

            var emailToken = DecodeToken(model.EmailToken);
            var passwordToken = DecodeToken(model.PasswordToken);

            if (!user.EmailConfirmed)
            {
                var confirmResult = await _userManager.ConfirmEmailAsync(user, emailToken);

                if (!confirmResult.Succeeded)
                {
                    foreach (var error in confirmResult.Errors)
                        ModelState.AddModelError("", error.Description);

                    return View(model);
                }
            }

            var resetResult = await _userManager.ResetPasswordAsync(
                user,
                passwordToken,
                model.Password);

            if (!resetResult.Succeeded)
            {
                foreach (var error in resetResult.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            user.IsActive = true;
            user.IsOnDuty = false;
            user.PasswordChangedDate = DateTime.Now;
            user.UpdatedDate = DateTime.Now;
            user.UpdatedBy = "Account Activation";

            await _userManager.UpdateAsync(user);

            TempData["Success"] = "Your account has been activated successfully. You may now sign in.";

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var email = model.Email.Trim().ToLowerInvariant();

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null || !user.EmailConfirmed || !user.IsActive)
            {
                TempData["Success"] = "If the email exists and the account is active, a password reset link has been sent.";
                return RedirectToAction(nameof(Login));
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

                TempData["Success"] = "If the email exists and the account is active, a password reset link has been sent.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Password reset email failed for user {UserId}.", user.Id);

                TempData["Error"] = "Unable to send password reset email. Please contact the system administrator.";
            }

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(string userId, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
            {
                TempData["Error"] = "Invalid password reset link.";
                return RedirectToAction(nameof(Login));
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                TempData["Error"] = "Account was not found.";
                return RedirectToAction(nameof(Login));
            }

            var model = new ResetPasswordViewModel
            {
                UserId = userId,
                Token = token
            };

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByIdAsync(model.UserId);

            if (user == null)
            {
                TempData["Error"] = "Account was not found.";
                return RedirectToAction(nameof(Login));
            }

            if (!user.EmailConfirmed || !user.IsActive)
            {
                TempData["Error"] = "This account is not active.";
                return RedirectToAction(nameof(Login));
            }

            var token = DecodeToken(model.Token);

            var result = await _userManager.ResetPasswordAsync(
                user,
                token,
                model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            user.PasswordChangedDate = DateTime.Now;
            user.UpdatedDate = DateTime.Now;
            user.UpdatedBy = "Password Reset";

            await _userManager.UpdateAsync(user);

            TempData["Success"] = "Your password has been reset successfully. You may now sign in.";

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        [Authorize]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                TempData["Error"] = "Your session has expired. Please sign in again.";
                return RedirectToAction(nameof(Login));
            }

            var result = await _userManager.ChangePasswordAsync(
                user,
                model.CurrentPassword,
                model.NewPassword);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            user.PasswordChangedDate = DateTime.Now;
            user.UpdatedDate = DateTime.Now;
            user.UpdatedBy = user.UserName;

            await _userManager.UpdateAsync(user);
            await _signInManager.RefreshSignInAsync(user);

            TempData["Success"] = "Your password has been changed successfully.";

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user != null)
            {
                user.IsOnDuty = false;
                user.LastLogout = DateTime.Now;

                await _userManager.UpdateAsync(user);
            }

            await _signInManager.SignOutAsync();

            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);

            Response.Cookies.Delete(".AspNetCore.Identity.Application");

            return RedirectToAction("Login", "Account");
        }

        private static string DecodeToken(string token)
        {
            return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
        }
    }
}