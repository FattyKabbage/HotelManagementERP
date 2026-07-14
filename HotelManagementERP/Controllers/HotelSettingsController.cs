    using HotelManagementERP.Data;
using HotelManagementERP.Models.HotelSettings;
using HotelManagementERP.Services.Realtime;
using HotelManagementERP.ViewModel.HotelSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class HotelSettingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public HotelSettingsController(
            ApplicationDbContext context,
            IRealtimeNotifier realtimeNotifier)
        {
            _context = context;
            _realtimeNotifier = realtimeNotifier;
        }

        //index

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var settings = await _context.HotelSettings
                .FirstOrDefaultAsync();

           
            // Auto-create default settings if none exist
         

            if (settings == null)
            {
                settings = new HotelSettings
                {
                    StandardCheckInTime = new TimeSpan(14, 0, 0),      // 2:00 PM
                    StandardCheckOutTime = new TimeSpan(10, 0, 0),     // 10:00 AM

                    GracePeriodMinutes = 30,

                    LateCheckoutFeePerHour = 100,

                    TaxRate = 12,

                    ServiceCharge = 10,

                    Currency = "PHP",

                    CreatedDate = DateTime.Now
                };

                _context.HotelSettings.Add(settings);

                await _context.SaveChangesAsync();
            }

            var model = new HotelSettingsViewModel
            {
                Id = settings.Id,

                StandardCheckInTime = settings.StandardCheckInTime,

                StandardCheckOutTime = settings.StandardCheckOutTime,

                GracePeriodMinutes = settings.GracePeriodMinutes,

                LateCheckoutFeePerHour = settings.LateCheckoutFeePerHour,

                TaxRate = settings.TaxRate,

                ServiceCharge = settings.ServiceCharge,

                Currency = settings.Currency,
                DownPaymentPercentage = settings.DownPaymentPercentage,

            };

            return View(model);
        }

        // =====================================================
        // EDIT
        // =====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            HotelSettingsViewModel model)
        {
            if (!ModelState.IsValid)
                return View("Index", model);

            var settings = await _context.HotelSettings
                .FirstOrDefaultAsync(x => x.Id == model.Id);

            if (settings == null)
                return NotFound();

            settings.StandardCheckInTime =
                model.StandardCheckInTime;

            settings.StandardCheckOutTime =
                model.StandardCheckOutTime;

            settings.GracePeriodMinutes =
                model.GracePeriodMinutes;

            settings.LateCheckoutFeePerHour =
                model.LateCheckoutFeePerHour;

            settings.TaxRate =
                model.TaxRate;

            settings.ServiceCharge =
                model.ServiceCharge;

            settings.Currency =
                model.Currency;

            settings.UpdatedDate = DateTime.Now;

            settings.UpdatedBy =
                User.Identity?.Name;
            settings.DownPaymentPercentage =
    model.DownPaymentPercentage;

            await _context.SaveChangesAsync();

            await _realtimeNotifier.HotelSettingsUpdated(settings.Id);

            TempData["Success"] =
                "Hotel settings updated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}