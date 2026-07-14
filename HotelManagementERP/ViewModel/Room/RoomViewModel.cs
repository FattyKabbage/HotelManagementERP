namespace HotelManagementERP.ViewModel.Room
{
    public class RoomViewModel
    {
        public int Id { get; set; }

        public string RoomNumber { get; set; } = "";

        public int RoomTypeId { get; set; }

        public string RoomType { get; set; } = "";

        public int Floor { get; set; }

        public int Capacity { get; set; }

        public decimal Price { get; set; }

        public string Status { get; set; } = "";

        public string? Description { get; set; }

        public string? ImagePath { get; set; }

        public bool IsSmoking { get; set; }

        public bool IsActive { get; set; }
    }
}