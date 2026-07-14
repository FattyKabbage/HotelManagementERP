using System.ComponentModel.DataAnnotations;
using HotelManagementERP.Models.Reservation;
using ReservationEntity = HotelManagementERP.Models.Reservation.Reservation;

namespace HotelManagementERP.Models.Guest
{
    public class Guest
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = "";

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = "";

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = "";

        [Required]
        [MaxLength(20)]
        public string ContactNumber { get; set; } = "";

        public string? Address { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public ICollection<ReservationEntity>? Reservations { get; set; }


    }
}