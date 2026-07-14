using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.Billing
{
    public class CompletePaymentViewModel
    {
        public int CheckoutId { get; set; }

        [Required]
        public string PaymentMethod { get; set; } = "";

        [Range(0.01, double.MaxValue)]
        public decimal AmountReceived { get; set; }

        public string? ReferenceNumber { get; set; }

        public string? Remarks { get; set; }
    }
}