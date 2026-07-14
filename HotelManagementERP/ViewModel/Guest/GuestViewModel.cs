namespace HotelManagementERP.ViewModel.Guest
{
    public class GuestViewModel
    {
        public int Id { get; set; }

        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public string ContactNumber { get; set; } = "";

        public string? Address { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}