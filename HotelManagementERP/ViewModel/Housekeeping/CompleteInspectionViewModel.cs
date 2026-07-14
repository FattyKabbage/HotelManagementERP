using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.Housekeeping
{
    public class CompleteInspectionViewModel
    {
        public int HousekeepingTaskId { get; set; }

        public bool HasDamage { get; set; }

        [StringLength(500)]
        public string InspectionRemarks { get; set; } = "";

        public decimal DamageCharges { get; set; }
    }
}