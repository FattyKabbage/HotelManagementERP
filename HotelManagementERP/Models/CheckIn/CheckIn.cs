using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GuestEntity = HotelManagementERP.Models.Guest.Guest;
using ReservationEntity = HotelManagementERP.Models.Reservation.Reservation;
using RoomEntity = HotelManagementERP.Models.Room.Room;

namespace HotelManagementERP.Models.CheckIn
{
    public class CheckIn
    {
        public int Id { get; set; }

        [Required]
        public int GuestId { get; set; }

        [Required]
        public int RoomId { get; set; }

        // Nullable because Walk-In guests
        // don't have reservations
        public int? ReservationId { get; set; }

        [Required]
        public DateTime CheckInDate { get; set; }

        [Required]
        [MaxLength(30)]
        public string CheckInType { get; set; } = "WalkIn";
        // WalkIn
        // Reservation
        public DateTime? ActualCheckOutDate { get; set; }

        [Required]
        public DateTime ExpectedCheckOutDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "CheckedIn";

     



        // ==========================
        // AUDIT TRAIL
        // ==========================

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [MaxLength(100)]
        public string? CreatedBy { get; set; }

        [MaxLength(100)]
        public string? UpdatedBy { get; set; }

        //navigation properties
        [ForeignKey(nameof(GuestId))]
        public GuestEntity? Guest { get; set; }

        [ForeignKey(nameof(RoomId))]
        public RoomEntity? Room { get; set; }

        [ForeignKey(nameof(ReservationId))]
        public ReservationEntity? Reservation { get; set; }

    }
}