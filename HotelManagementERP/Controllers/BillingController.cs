using HotelManagementERP.Data;
using HotelManagementERP.Models.Billing;
using HotelManagementERP.Models.Checkout;
using HotelManagementERP.Services.Export;
using HotelManagementERP.Services.Realtime;
using HotelManagementERP.ViewModel.Billing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HotelManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin,Manager,Receptionist")]
    public class BillingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IRealtimeNotifier _realtimeNotifier;

        public BillingController(
         ApplicationDbContext context,
         IRealtimeNotifier realtimeNotifier)
        {
            _context = context;
            _realtimeNotifier = realtimeNotifier;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string searchTerm = "")
        {
            var query = _context.Billings
                .AsNoTracking()
                .Include(x => x.Checkout)
                    .ThenInclude(x => x!.Guest)
                .Include(x => x.Checkout)
                    .ThenInclude(x => x!.Room)
                .Where(x =>
                    x.Checkout != null &&
                    x.Checkout.Status == "Billing" &&
                    x.PaymentStatus == "Pending")
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(x =>
                    x.Checkout!.Guest!.FirstName.Contains(searchTerm) ||
                    x.Checkout.Guest.LastName.Contains(searchTerm) ||
                    x.Checkout.Room!.RoomNumber.Contains(searchTerm));
            }

            var billings = await query
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();

            var model = new BillingDashboardViewModel
            {
                Billings = billings.Select(x => new BillingViewModel
                {
                    CheckoutId = x.CheckoutId,
                    CheckInId = x.Checkout!.CheckInId,
                    GuestName = $"{x.Checkout.Guest!.FirstName} {x.Checkout.Guest.LastName}",
                    RoomNumber = x.Checkout.Room!.RoomNumber,
                    TotalAmount = x.TotalAmount,
                    PaymentStatus = x.PaymentStatus,
                    BillingDate = x.CreatedDate
                }).ToList(),

                PendingPayments = billings.Count,

                PaidToday = await _context.Billings.AsNoTracking()
                    .CountAsync(x => x.PaymentDate.HasValue && x.PaymentDate.Value.Date == DateTime.Today),

                TotalSalesToday = await _context.Billings.AsNoTracking()
                    .Where(x => x.PaymentDate.HasValue && x.PaymentDate.Value.Date == DateTime.Today)
                    .SumAsync(x => (decimal?)x.TotalAmount) ?? 0,

                CompletedTransactions = await _context.Billings.AsNoTracking()
                    .CountAsync(x => x.PaymentStatus == "Paid")
            };

            ViewBag.SearchTerm = searchTerm;

            return View(model);
        }

        //create
        [HttpGet]
        public async Task<IActionResult> Create(int checkoutId)
        {
            var checkout = await _context.Checkouts
                .Include(x => x.Room)
                .Include(x => x.Guest)
                .FirstOrDefaultAsync(x => x.Id == checkoutId);

            if (checkout == null)
                return NotFound();

            if (checkout.Status != "ReadyForBilling" && checkout.Status != "Billing")
            {
                TempData["Error"] = "This checkout is not ready for billing yet.";
                return RedirectToAction("Details", "Checkout", new { id = checkout.Id });
            }

            checkout.TotalCharge = checkout.RoomCharge +
                                   checkout.LateCheckoutFee +
                                   checkout.DamageCharges +
                                   checkout.OtherCharges;

            var existing = await _context.Billings
                .FirstOrDefaultAsync(x => x.CheckoutId == checkoutId);

            if (existing != null)
            {
                checkout.Status = "Billing";
                checkout.UpdatedDate = DateTime.Now;
                checkout.UpdatedBy = User.Identity?.Name;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Details), new { id = checkout.Id });
            }

            var bill = await CalculateBill(checkout);

            var billing = new Billing
            {
                CheckoutId = checkout.Id,
                ReceiptNumber = await GenerateReceiptNumber(),
                SubTotal = bill.SubTotal,
                TaxRate = bill.TaxRate,
                TaxAmount = bill.TaxAmount,
                ServiceChargeRate = bill.ServiceRate,
                ServiceChargeAmount = bill.ServiceAmount,
                TotalAmount = bill.GrandTotal,
                PaymentStatus = "Pending",
                CreatedDate = DateTime.Now,
                CreatedBy = User.Identity?.Name
            };

            _context.Billings.Add(billing);

            checkout.Status = "Billing";
            checkout.PaymentStatus = "Pending";
            checkout.UpdatedDate = DateTime.Now;
            checkout.UpdatedBy = User.Identity?.Name;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = checkout.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var checkout = await _context.Checkouts
                .Include(x => x.Room)
                .Include(x => x.Guest)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (checkout == null)
                return NotFound();

            if (checkout.PaymentStatus == "Paid")
            {
                TempData["Info"] = "This checkout has already been paid.";
                return RedirectToAction(nameof(Index));
            }

            var settings = await _context.HotelSettings.FirstAsync();

            var bill = await CalculateBill(checkout);

            var billing = await _context.Billings
                .FirstOrDefaultAsync(x => x.CheckoutId == checkout.Id);

            if (billing == null)
            {
                billing = new Billing
                {
                    CheckoutId = checkout.Id,
                    ReceiptNumber = await GenerateReceiptNumber(),
                    PaymentMethod = "",
                    PaymentStatus = "Pending",
                    SubTotal = bill.SubTotal,
                    TaxRate = bill.TaxRate,
                    TaxAmount = bill.TaxAmount,
                    ServiceChargeRate = bill.ServiceRate,
                    ServiceChargeAmount = bill.ServiceAmount,
                    TotalAmount = bill.GrandTotal,
                    AmountReceived = 0,
                    ChangeAmount = 0,
                    CreatedDate = DateTime.Now,
                    CreatedBy = User.Identity?.Name
                };

                _context.Billings.Add(billing);
                await _context.SaveChangesAsync();
            }

            var model = new BillingDetailsViewModel
            {
                BillingId = billing.Id,
                CheckoutId = checkout.Id,
                CheckInId = checkout.CheckInId,
                GuestId = checkout.GuestId,
                RoomId = checkout.RoomId,
                GuestName = $"{checkout.Guest!.FirstName} {checkout.Guest.LastName}",
                RoomNumber = checkout.Room!.RoomNumber,
                CheckInDate = checkout.CheckInDate,
                CheckOutDate = checkout.ActualCheckOutDate,
                RoomCharge = checkout.RoomCharge,
                LateCheckoutFee = checkout.LateCheckoutFee,
                DamageCharges = checkout.DamageCharges,
                OtherCharges = checkout.OtherCharges,
                SubTotal = billing.SubTotal,
                TaxRate = billing.TaxRate,
                TaxAmount = billing.TaxAmount,
                ServiceChargeRate = billing.ServiceChargeRate,
                ServiceChargeAmount = billing.ServiceChargeAmount,
                GrandTotal = billing.TotalAmount,
                Currency = settings.Currency,
                PaymentMethod = billing.PaymentMethod,
                PaymentStatus = billing.PaymentStatus,
                AmountReceived = billing.AmountReceived,
                ChangeAmount = billing.ChangeAmount,
                ReceiptNumber = billing.ReceiptNumber,
                ReferenceNumber = billing.ReferenceNumber,
                Remarks = billing.Remarks,
                PaymentMethods = GetPaymentMethods()
            };

            return View(model);
        }
        //pimint
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReceivePayment(
         int CheckoutId,
         string PaymentMethod,
         decimal AmountReceived,
         string? ReferenceNumber,
         string? Remarks)
        {
            var checkout = await _context.Checkouts
                .Include(x => x.Guest)
                .Include(x => x.Room)
                .FirstOrDefaultAsync(x => x.Id == CheckoutId);

            if (checkout == null)
                return NotFound();

            if (checkout.Status != "Billing")
            {
                TempData["Error"] = "This checkout is not yet in billing status.";
                return RedirectToAction(nameof(Index));
            }

            if (checkout.PaymentStatus == "Paid")
            {
                TempData["Error"] = "This checkout has already been paid.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(PaymentMethod))
            {
                TempData["Error"] = "Please select a payment method.";
                return RedirectToAction(nameof(Details), new { id = checkout.Id });
            }

            var acceptedMethods = new[] { "Cash", "GCash" };

            if (!acceptedMethods.Contains(PaymentMethod))
            {
                TempData["Error"] = "Selected payment method is not supported.";
                return RedirectToAction(nameof(Details), new { id = checkout.Id });
            }

            if (PaymentMethod == "GCash" && string.IsNullOrWhiteSpace(ReferenceNumber))
            {
                TempData["Error"] = "GCash reference number is required.";
                return RedirectToAction(nameof(Details), new { id = checkout.Id });
            }

            checkout.TotalCharge = checkout.RoomCharge +
                                   checkout.LateCheckoutFee +
                                   checkout.DamageCharges +
                                   checkout.OtherCharges;

            var bill = await CalculateBill(checkout);

            if (AmountReceived < bill.GrandTotal)
            {
                TempData["Error"] = $"Insufficient payment. Amount received is ₱{AmountReceived:N2}, but grand total is ₱{bill.GrandTotal:N2}.";
                return RedirectToAction(nameof(Details), new { id = checkout.Id });
            }

            var billing = await _context.Billings
                .FirstOrDefaultAsync(x => x.CheckoutId == checkout.Id);

            if (billing == null)
                return NotFound();

            billing.PaymentMethod = PaymentMethod;
            billing.PaymentStatus = "Paid";
            billing.SubTotal = bill.SubTotal;
            billing.TaxRate = bill.TaxRate;
            billing.TaxAmount = bill.TaxAmount;
            billing.ServiceChargeRate = bill.ServiceRate;
            billing.ServiceChargeAmount = bill.ServiceAmount;
            billing.TotalAmount = bill.GrandTotal;
            billing.AmountReceived = AmountReceived;
            billing.ChangeAmount = AmountReceived - bill.GrandTotal;
            billing.ReferenceNumber = PaymentMethod == "GCash" ? ReferenceNumber?.Trim() : null;
            billing.Remarks = Remarks;
            billing.PaymentDate = DateTime.Now;
            billing.UpdatedDate = DateTime.Now;
            billing.UpdatedBy = User.Identity?.Name;

            CompleteCheckout(checkout);

            await _context.SaveChangesAsync();

            await _realtimeNotifier.BillingStatusUpdated(
                billing.Id,
                billing.PaymentStatus);

            await _realtimeNotifier.CheckoutStatusUpdated(
                checkout.Id,
                checkout.Status);

            TempData["Success"] = "Payment completed successfully.";

            return RedirectToAction(nameof(Receipt), new { id = billing.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Receipt(int id)
        {
            var billing = await _context.Billings
                .Include(x => x.Checkout)
                    .ThenInclude(x => x!.Guest)
                .Include(x => x.Checkout)
                    .ThenInclude(x => x!.Room)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (billing == null)
                return NotFound();

            var settings = await _context.HotelSettings.FirstAsync();

            var model = new BillingDetailsViewModel
            {
                BillingId = billing.Id,
                CheckoutId = billing.CheckoutId,
                CheckInId = billing.Checkout!.CheckInId,
                GuestId = billing.Checkout.GuestId,
                RoomId = billing.Checkout.RoomId,
                GuestName = $"{billing.Checkout.Guest!.FirstName} {billing.Checkout.Guest.LastName}",
                RoomNumber = billing.Checkout.Room!.RoomNumber,
                CheckInDate = billing.Checkout.CheckInDate,
                CheckOutDate = billing.Checkout.ActualCheckOutDate,
                RoomCharge = billing.Checkout.RoomCharge,
                LateCheckoutFee = billing.Checkout.LateCheckoutFee,
                DamageCharges = billing.Checkout.DamageCharges,
                OtherCharges = billing.Checkout.OtherCharges,
                SubTotal = billing.SubTotal,
                TaxRate = billing.TaxRate,
                TaxAmount = billing.TaxAmount,
                ServiceChargeRate = billing.ServiceChargeRate,
                ServiceChargeAmount = billing.ServiceChargeAmount,
                GrandTotal = billing.TotalAmount,
                Currency = settings.Currency,
                PaymentMethod = billing.PaymentMethod,
                PaymentStatus = billing.PaymentStatus,
                AmountReceived = billing.AmountReceived,
                ChangeAmount = billing.ChangeAmount,
                ReceiptNumber = billing.ReceiptNumber,
                ReferenceNumber = billing.ReferenceNumber,
                Remarks = billing.Remarks,
                PaymentDate = billing.PaymentDate,
                ReceiptGeneratedDate = DateTime.Now,
                ReceivedBy = billing.UpdatedBy ?? billing.CreatedBy,
                PrintedBy = User.Identity?.Name
            };

            return View(model);
        }

        private async Task<string> GenerateReceiptNumber()
        {
            var year = DateTime.Now.Year;
            var count = await _context.Billings.CountAsync() + 1;

            return $"r-{year}-{count:D6}";
        }

        private async Task<(decimal SubTotal, decimal TaxRate, decimal TaxAmount, decimal ServiceRate, decimal ServiceAmount, decimal GrandTotal)> CalculateBill(Checkout checkout)
        {
            var settings = await _context.HotelSettings.FirstAsync();

            var subtotal = checkout.RoomCharge +
                           checkout.LateCheckoutFee +
                           checkout.DamageCharges +
                           checkout.OtherCharges;

            var taxAmount = subtotal * (settings.TaxRate / 100);
            var serviceAmount = subtotal * (settings.ServiceCharge / 100);
            var total = subtotal + taxAmount + serviceAmount;

            return (
                subtotal,
                settings.TaxRate,
                taxAmount,
                settings.ServiceCharge,
                serviceAmount,
                total
            );
        }

        private List<SelectListItem> GetPaymentMethods()
        {
            return new()
            {
                new SelectListItem
                {
                    Text = "Cash",
                    Value = "Cash"
                },
                new SelectListItem
                {
                    Text = "GCash",
                    Value = "GCash"
                }
            };
        }

        private void CompleteCheckout(Checkout checkout)
        {
            checkout.PaymentStatus = "Paid";
            checkout.Status = "Completed";
            checkout.UpdatedDate = DateTime.Now;
            checkout.UpdatedBy = User.Identity?.Name;
        }
    }
}