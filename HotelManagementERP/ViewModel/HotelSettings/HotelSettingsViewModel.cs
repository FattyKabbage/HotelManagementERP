using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.HotelSettings
{
    public class HotelSettingsViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Standard Check-In Time")]
        public TimeSpan StandardCheckInTime { get; set; }

        [Required]
        [Display(Name = "Standard Check-Out Time")]
        public TimeSpan StandardCheckOutTime { get; set; }

        [Required]
        [Range(0, 120)]
        [Display(Name = "Grace Period (Minutes)")]
        public int GracePeriodMinutes { get; set; }

        [Required]
        [Range(0, 10000)]
        [Display(Name = "Late Checkout Fee Per Hour")]
        public decimal LateCheckoutFeePerHour { get; set; }

        [Required]
        [Range(0, 100)]
        [Display(Name = "Tax Rate (%)")]
        public decimal TaxRate { get; set; }

        [Required]
        [Range(0, 100)]
        [Display(Name = "Service Charge (%)")]
        public decimal ServiceCharge { get; set; }

        [Required]
        [StringLength(10)]
        public string Currency { get; set; } = "PHP";

        [Display(Name = "Downpayment Percentage (%)")]
        public decimal DownPaymentPercentage { get; set; }
    }
}