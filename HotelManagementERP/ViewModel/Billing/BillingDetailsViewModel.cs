using Microsoft.AspNetCore.Mvc.Rendering;

namespace HotelManagementERP.ViewModel.Billing
{
    public class BillingDetailsViewModel
    {
        public int BillingId { get; set; }

        public int CheckoutId { get; set; }

        public int CheckInId { get; set; }

        public int GuestId { get; set; }

        public int RoomId { get; set; }

        public string GuestName { get; set; } = "";

        public string RoomNumber { get; set; } = "";

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public decimal RoomCharge { get; set; }

        public decimal LateCheckoutFee { get; set; }

        public decimal DamageCharges { get; set; }

        public decimal OtherCharges { get; set; }

        public decimal SubTotal { get; set; }

        public decimal TaxRate { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal ServiceChargeRate { get; set; }

        public decimal ServiceChargeAmount { get; set; }

        public decimal GrandTotal { get; set; }

        public string Currency { get; set; } = "PHP";

        public string PaymentMethod { get; set; } = "";

        public string PaymentStatus { get; set; } = "";

        public decimal AmountReceived { get; set; }

        public decimal ChangeAmount { get; set; }

        public string? ReceiptNumber { get; set; }

        public string? ReferenceNumber { get; set; }

        public string? Remarks { get; set; }

        public List<SelectListItem> PaymentMethods { get; set; } = new();

        public string? ReceivedBy { get; set; }

        public string? PrintedBy { get; set; }

        public DateTime? ReceiptGeneratedDate { get; set; }

        public DateTime? PaymentDate { get; set; }

        public string? ReservationNumber { get; set; }
        public decimal GrossTotal { get; set; }
        public decimal DownPayment { get; set; }
        public decimal BalanceDue => GrandTotal;

    }
}