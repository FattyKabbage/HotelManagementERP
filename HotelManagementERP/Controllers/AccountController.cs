
using HotelManagementERP.Models;
using HotelManagementERP.Models.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HotelManagementERP.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        public AccountController(SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            ApplicationUser? user;

            if (model.Login.Contains("@"))
            {
                user = await _userManager.FindByEmailAsync(model.Login);
            }
            else
            {
                user = await _userManager.FindByNameAsync(model.Login);
            }

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid Username or Password.");
                return View(model);
            }
            if (!user.IsActive)
            {
                ModelState.AddModelError("", "Your account has been deactivated.");

                return View(model);
            }

            await _signInManager.SignOutAsync();

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!,
                model.Password,
                model.RememberMe,
                false);

            if (result.Succeeded)
            {
                user.LastLogin = DateTime.Now;
                user.IsOnDuty = true;

                await _userManager.UpdateAsync(user);

                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError("", "Invalid Username or Password.");

            return View(model);
        }

        [HttpPost]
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
    }
}

