
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CheckoutEntity = HotelManagementERP.Models.Checkout.Checkout;
using GuestEntity = HotelManagementERP.Models.Guest.Guest;
using RoomEntity = HotelManagementERP.Models.Room.Room;
using CheckInEntity = HotelManagementERP.Models.CheckIn.CheckIn;

namespace HotelManagementERP.Models.Housekeeping
{
    public class HousekeepingTask
    {

        public int Id { get; set; }
        public int RoomId { get; set; }
        [ForeignKey(nameof(RoomId))]
        public RoomEntity? Room { get; set; }

        public int GuestId { get; set; }
        
        [ForeignKey(nameof(GuestId))]
        public GuestEntity? Guest { get; set; }

        public int? CheckoutId { get; set; }

        [ForeignKey(nameof(CheckoutId))]
        public CheckoutEntity? Checkout { get; set; }

        public int CheckInId { get; set; }

        [ForeignKey(nameof(CheckInId))]
        public CheckInEntity? CheckIn { get; set; }

        [Required]
        [MaxLength(100)]
        public string AssignedHousekeeperId { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? AssignedHousekeeperName { get; set; }

        [Required]
        public DateTime AssignedDate { get; set; }

        [MaxLength(30)]
        public string Status { get; set; } = "Pending";
        // Pending
        // Cleaning
        // Inspection
        // Completed

        public DateTime? StartedCleaningDate { get; set; }

        public DateTime? CompletedCleaningDate { get; set; }

        public bool HasDamage { get; set; }

        public string? Remarks { get; set; }

        // Audit Trail
        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [MaxLength(100)]
        public string? CreatedBy { get; set; }

        [MaxLength(100)]
        public string? UpdatedBy { get; set; }

        public bool InspectionCompleted { get; set; }

        public DateTime? InspectionDate { get; set; }

        [MaxLength(500)]
        public string InspectionRemarks { get; set; } = "";

        [Column(TypeName = "decimal(18,2)")]
        public decimal DamageCharges { get; set; }


    }
}