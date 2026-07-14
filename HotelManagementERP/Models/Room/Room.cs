using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HotelManagementERP.Models.Reservation;
using ReservationEntity = HotelManagementERP.Models.Reservation.Reservation;

namespace HotelManagementERP.Models.Room
{
    public class Room
    {
        public int Id { get; set; }

        [Required]
        public string RoomNumber { get; set; } = "";

        public int RoomTypeId { get; set; }

        [ForeignKey(nameof(RoomTypeId))]
        public RoomType? RoomType { get; set; }

        public int Floor { get; set; }

        public int Capacity { get; set; }

        public decimal Price { get; set; }

        public string Status { get; set; } = "";

        public string? Description { get; set; }

        public string? ImagePath { get; set; }

        public bool IsSmoking { get; set; }

        public bool IsActive { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public ICollection<RoomAmenityAssignment>? Amenities { get; set; }

        public ICollection<RoomImage>? Images { get; set; }

        public ICollection<RoomMaintenance>? MaintenanceRecords { get; set; }

        public ICollection<RoomPricingHistory>? PricingHistory { get; set; }

        public ICollection<RoomStatusHistory>? StatusHistory { get; set; }
        public ICollection<ReservationEntity>? ReservedReservations { get; set; }

        public ICollection<ReservationEntity>? AssignedReservations { get; set; }
    }
}