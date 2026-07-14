using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.UserManagement
{
    public class DeactivateUserViewModel
    {
        public string Id { get; set; } = "";

        [Required(ErrorMessage = "Please provide a reason.")]
        [StringLength(500)]
        public string Reason { get; set; } = "";
    }
}