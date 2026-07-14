using HotelManagementERP.Data;
using HotelManagementERP.Models.Billing;
using HotelManagementERP.Models.Checkout;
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
                var search = searchTerm.Trim();

                query = query.Where(x =>
                    x.Checkout!.Guest!.FirstName.Contains(search) ||
                    x.Checkout.Guest.LastName.Contains(search) ||
                    x.Checkout.Room!.RoomNumber.Contains(search));
            }

            var billings = await query
                .OrderBy(x => x.CreatedDate)
                .ThenBy(x => x.Id)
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
                    .CountAsync(x =>
                        x.PaymentDate.HasValue &&
                        x.PaymentDate.Value.Date == DateTime.Today),

                TotalSalesToday = await _context.Billings.AsNoTracking()
                    .Where(x =>
                        x.PaymentDate.HasValue &&
                        x.PaymentDate.Value.Date == DateTime.Today)
                    .SumAsync(x => (decimal?)x.TotalAmount) ?? 0,

                CompletedTransactions = await _context.Billings.AsNoTracking()
                    .CountAsync(x => x.PaymentStatus == "Paid")
            };

            ViewBag.SearchTerm = searchTerm;

            return View(model);
        }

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

            RecalculateCheckoutCharges(checkout);

            var bill = await CalculateBill(checkout);

            var existing = await _context.Billings
                .FirstOrDefaultAsync(x => x.CheckoutId == checkoutId);

            if (existing != null)
            {
                existing.SubTotal = bill.SubTotal;
                existing.TaxRate = bill.TaxRate;
                existing.TaxAmount = bill.TaxAmount;
                existing.ServiceChargeRate = bill.ServiceRate;
                existing.ServiceChargeAmount = bill.ServiceAmount;
                existing.TotalAmount = bill.GrandTotal;
                existing.UpdatedDate = DateTime.Now;
                existing.UpdatedBy = User.Identity?.Name;

                checkout.Status = "Billing";
                checkout.PaymentStatus = "Pending";
                checkout.UpdatedDate = DateTime.Now;
                checkout.UpdatedBy = User.Identity?.Name;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Details), new { id = checkout.Id });
            }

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

            RecalculateCheckoutCharges(checkout);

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
            }
            else if (billing.PaymentStatus == "Pending")
            {
                billing.SubTotal = bill.SubTotal;
                billing.TaxRate = bill.TaxRate;
                billing.TaxAmount = bill.TaxAmount;
                billing.ServiceChargeRate = bill.ServiceRate;
                billing.ServiceChargeAmount = bill.ServiceAmount;
                billing.TotalAmount = bill.GrandTotal;
                billing.UpdatedDate = DateTime.Now;
                billing.UpdatedBy = User.Identity?.Name;
            }

            await _context.SaveChangesAsync();

            var reservationNumber = await GetReservationNumber(checkout);

            var model = new BillingDetailsViewModel
            {
                BillingId = billing.Id,
                CheckoutId = checkout.Id,
                CheckInId = checkout.CheckInId,
                GuestId = checkout.GuestId,
                RoomId = checkout.RoomId,
                ReservationNumber = reservationNumber,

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
                GrossTotal = bill.GrossTotal,
                DownPayment = bill.DownPayment,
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

            RecalculateCheckoutCharges(checkout);

            var bill = await CalculateBill(checkout);

            if (AmountReceived < bill.GrandTotal)
            {
                TempData["Error"] = $"Insufficient payment. Amount received is ₱{AmountReceived:N2}, but balance due is ₱{bill.GrandTotal:N2}.";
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

            var downPayment = await GetReservationDownPayment(billing.Checkout!);
            var grossTotal = billing.SubTotal +
                             billing.TaxAmount +
                             billing.ServiceChargeAmount;
            var reservationNumber = await GetReservationNumber(billing.Checkout!);

            var model = new BillingDetailsViewModel
            {
                BillingId = billing.Id,
                CheckoutId = billing.CheckoutId,
                CheckInId = billing.Checkout!.CheckInId,
                GuestId = billing.Checkout.GuestId,
                RoomId = billing.Checkout.RoomId,
                ReservationNumber = reservationNumber,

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
                GrossTotal = grossTotal,
                DownPayment = downPayment,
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

        private void RecalculateCheckoutCharges(Checkout checkout)
        {
            checkout.RoomCharge = CalculateRoomCharge(checkout);

            checkout.TotalCharge = checkout.RoomCharge +
                                   checkout.LateCheckoutFee +
                                   checkout.DamageCharges +
                                   checkout.OtherCharges;
        }

        private static decimal CalculateRoomCharge(Checkout checkout)
        {
            var nightlyRate = checkout.Room?.Price ?? checkout.RoomCharge;

            var nights = CalculateStayNights(
                checkout.CheckInDate,
                checkout.ExpectedCheckOutDate);

            return nightlyRate * nights;
        }

        private static int CalculateStayNights(DateTime checkInDate, DateTime expectedCheckOutDate)
        {
            var nights = (expectedCheckOutDate.Date - checkInDate.Date).Days;

            return nights <= 0 ? 1 : nights;
        }

        private async Task<(decimal SubTotal, decimal TaxRate, decimal TaxAmount, decimal ServiceRate, decimal ServiceAmount, decimal DownPayment, decimal GrossTotal, decimal GrandTotal)> CalculateBill(Checkout checkout)
        {
            var settings = await _context.HotelSettings.FirstAsync();

            var subtotal = checkout.RoomCharge +
                           checkout.LateCheckoutFee +
                           checkout.DamageCharges +
                           checkout.OtherCharges;

            var taxAmount = subtotal * (settings.TaxRate / 100);
            var serviceAmount = subtotal * (settings.ServiceCharge / 100);
            var grossTotal = subtotal + taxAmount + serviceAmount;
            var downPayment = await GetReservationDownPayment(checkout);
            var grandTotal = grossTotal - downPayment;

            if (grandTotal < 0)
                grandTotal = 0;

            return (
                subtotal,
                settings.TaxRate,
                taxAmount,
                settings.ServiceCharge,
                serviceAmount,
                downPayment,
                grossTotal,
                grandTotal
            );
        }

        private async Task<decimal> GetReservationDownPayment(Checkout checkout)
        {
            if (!checkout.ReservationId.HasValue)
                return 0;

            var downPayment = await _context.Reservations
                .AsNoTracking()
                .Where(x =>
                    x.Id == checkout.ReservationId.Value &&
                    x.PaymentStatus == "Paid")
                .Select(x => (decimal?)x.DownPayment)
                .FirstOrDefaultAsync();

            return downPayment.HasValue && downPayment.Value > 0
                ? downPayment.Value
                : 0;
        }

        private async Task<string?> GetReservationNumber(Checkout checkout)
        {
            if (!checkout.ReservationId.HasValue)
                return null;

            return await _context.Reservations
                .AsNoTracking()
                .Where(x => x.Id == checkout.ReservationId.Value)
                .Select(x => x.ReservationNumber)
                .FirstOrDefaultAsync();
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