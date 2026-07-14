using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HotelManagementERP.Models.HotelSettings
{
    public class HotelSettings
    {
        public int Id { get; set; }

        public TimeSpan StandardCheckInTime { get; set; }

        public TimeSpan StandardCheckOutTime { get; set; }

        public int GracePeriodMinutes { get; set; } = 30;

        public decimal LateCheckoutFeePerHour { get; set; }

        public decimal TaxRate { get; set; }

        public decimal ServiceCharge { get; set; }

        [MaxLength(10)]
        public string Currency { get; set; } = "PHP";

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [MaxLength(100)]
        public string? UpdatedBy { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DamageProcessingFee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ReservationCancellationFee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LostKeyFee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtraBedFee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ExtraPersonFee { get; set; }
        [Column(TypeName = "decimal(5,2)")]
        public decimal DownPaymentPercentage { get; set; } = 40;
    }
}
