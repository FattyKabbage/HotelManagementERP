using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using CheckInEntity = HotelManagementERP.Models.CheckIn.CheckIn;
using GuestEntity = HotelManagementERP.Models.Guest.Guest;
using RoomEntity = HotelManagementERP.Models.Room.Room;
using ReservationEntity = HotelManagementERP.Models.Reservation.Reservation;

namespace HotelManagementERP.Models.Checkout
{
    public class Checkout
    {
        public int Id { get; set; }

        [Required]
        public int CheckInId { get; set; }

        [ForeignKey(nameof(CheckInId))]
        public CheckInEntity? CheckIn { get; set; }

        [Required]
        public int GuestId { get; set; }

        [ForeignKey(nameof(GuestId))]
        public GuestEntity? Guest { get; set; }

        [Required]
        public int RoomId { get; set; }

        [ForeignKey(nameof(RoomId))]
        public RoomEntity? Room { get; set; }

        public int? ReservationId { get; set; }

        [ForeignKey(nameof(ReservationId))]
        public ReservationEntity? Reservation { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime ExpectedCheckOutDate { get; set; }

        public DateTime ActualCheckOutDate { get; set; }

        [Required]
        [MaxLength(30)]
        public string CheckoutType { get; set; } = "";

        // Reservation / WalkIn

        [Column(TypeName = "decimal(18,2)")]
        public decimal RoomCharge { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LateCheckoutFee { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal OtherCharges { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DamageCharges { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCharge { get; set; }

        [Required]
        [MaxLength(30)]
        public string PaymentStatus { get; set; } = "Pending";

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Billing";
        // =====================
        // AUDIT TRAIL
        // =====================

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [MaxLength(100)]
        public string? CreatedBy { get; set; }

        [MaxLength(100)]
        public string? UpdatedBy { get; set; }
    }
}