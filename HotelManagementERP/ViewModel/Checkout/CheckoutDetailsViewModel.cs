
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.Checkout
{
    public class CheckoutDetailsViewModel
    {
        public int Id { get; set; }
        public int CheckInId { get; set; }
        public int GuestId { get; set; }
        public int RoomId { get; set; }
        public int? ReservationId { get; set; }

        public int CheckoutId { get; set; }

        // Guest

        public string GuestName { get; set; } = "";
        public string ContactNumber { get; set; } = "";
        public string Email { get; set; } = "";
        public string Address { get; set; } = "";

        // Room

        public string RoomNumber { get; set; } = "";
        public string RoomType { get; set; } = "";
        public string Floor { get; set; } = "";
        public string RoomStatus { get; set; } = "";

        // Reservation

        public string? ReservationNumber { get; set; }
        public string CheckoutType { get; set; } = "";
        public string? ReservationSource { get; set; }
        public int Adults { get; set; }
        public int Children { get; set; }
        public string? SpecialRequest { get; set; }

        // Stay

        public DateTime CheckInDate { get; set; }
        public DateTime ExpectedCheckOutDate { get; set; }
        public DateTime ActualCheckOutDate { get; set; }
        public string RemainingTime { get; set; } = "";
        public bool IsOverdue { get; set; }

        // Billing Preview

        public decimal RoomCharge { get; set; }
        public decimal LateCheckoutFee { get; set; }
        public decimal DamageCharges { get; set; }
        public decimal OtherCharges { get; set; }
        public decimal EstimatedTotal { get; set; }

        // Housekeeping

        [Required(ErrorMessage = "Please select a housekeeper.")]
        public string AssignedHousekeeperId { get; set; } = "";

        public string? AssignedHousekeeperName { get; set; }

        public List<SelectListItem> AvailableHousekeepers { get; set; } = new();

        public string InspectionStatus { get; set; } = "Not Assigned";

        public string CheckoutStatus { get; set; } = "WaitingInspection";

        public string? Remarks { get; set; }

        public string? InspectionRemarks { get; set; }

        // Audit Trail

        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
    }
}

