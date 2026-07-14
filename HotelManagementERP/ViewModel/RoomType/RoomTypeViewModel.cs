using System.ComponentModel.DataAnnotations;

namespace HotelManagementERP.ViewModel.RoomType
{
    public class RoomTypeViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Room Type")]
        public string Name { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";

        [Required]
        [Display(Name = "Base Rate")]
        public decimal? BaseRate { get; set; }

        [Required]
        [Display(Name = "Maximum Adults")]
        public int MaxAdults { get; set; }

        [Required]
        [Display(Name = "Maximum Children")]
        public int MaxChildren { get; set; }

        [Required]
        [Display(Name = "Bed Type")]
        public string BedType { get; set; } = "";

      

        [Required]
        [Display(Name = "View Type")]
        public string ViewType { get; set; } = "";
    }
}