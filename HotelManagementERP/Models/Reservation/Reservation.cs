using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using GuestEntity = HotelManagementERP.Models.Guest.Guest;
using RoomEntity = HotelManagementERP.Models.Room.Room;

namespace HotelManagementERP.Models.Reservation
{
    public class Reservation
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string ReservationNumber { get; set; } = string.Empty;

        [Required]
        public int GuestId { get; set; }

        [ForeignKey(nameof(GuestId))]
        public GuestEntity? Guest { get; set; }

        [Required]
        public int RoomId { get; set; }

        [ForeignKey(nameof(RoomId))]
        public RoomEntity? Room { get; set; }


 

        // Assigned during Check-In
        public int? AssignedRoomId { get; set; }

        [ForeignKey(nameof(AssignedRoomId))]
        public RoomEntity? AssignedRoom { get; set; }


        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        public DateTime CheckOutDate { get; set; }

        public int Adults { get; set; }

        public int Children { get; set; }

        public string? SpecialRequest { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Pending";

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DownPayment { get; set; }

        [Required]
        [MaxLength(30)]
        public string PaymentStatus { get; set; } = "Unpaid";
        [MaxLength(100)]
        public string? PayMongoCheckoutId { get; set; }

        [MaxLength(100)]
        public string? PayMongoPaymentId { get; set; }

        [MaxLength(100)]
        public string? PaymentReference { get; set; }

        public DateTime? PaymentDate { get; set; }
        public DateTime PaymentDueDate { get; set; }
        [MaxLength(500)]
        public string? PayMongoCheckoutUrl { get; set; }



        // AUDIT TRAIL
  

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [MaxLength(100)]
        public string? CreatedBy { get; set; }

        [MaxLength(100)]
        public string? UpdatedBy { get; set; }

        [Required]
        [MaxLength(30)]
        public string ReservationSource { get; set; } = "Online";




    }
}