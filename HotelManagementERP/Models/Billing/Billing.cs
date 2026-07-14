using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CheckoutEntity = HotelManagementERP.Models.Checkout.Checkout;

namespace HotelManagementERP.Models.Billing
{
    public class Billing
    {
        public int Id { get; set; }

        [Required]
        public int CheckoutId { get; set; }

        [ForeignKey(nameof(CheckoutId))]
        public CheckoutEntity? Checkout { get; set; }

        [Required]
        [MaxLength(50)]
        public string ReceiptNumber { get; set; } = "";

        [Required]
        [MaxLength(30)]
        public string PaymentMethod { get; set; } = "";

        [Required]
        [MaxLength(30)]
        public string PaymentStatus { get; set; } = "Pending";

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ServiceChargeRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ServiceChargeAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountReceived { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ChangeAmount { get; set; }

        [MaxLength(100)]
        public string? ReferenceNumber { get; set; }

        public DateTime? PaymentDate { get; set; }

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [MaxLength(100)]
        public string? CreatedBy { get; set; }

        [MaxLength(100)]
        public string? UpdatedBy { get; set; }
    }
}