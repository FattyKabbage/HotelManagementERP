namespace HotelManagementERP.ViewModel.Reservation
{
    public class SelectRoomViewModel
    {
        public int Id { get; set; }

        public string RoomNumber { get; set; } = "";

        public string RoomType { get; set; } = "";

        public decimal Price { get; set; }

        public bool IsDesiredRoom { get; set; }

        public bool IsSameRoomType { get; set; }

        public bool IsUpgrade { get; set; }
        
        //addition ?
        public int Capacity { get; set; }

        public int MaxAdults { get; set; }

        public int MaxChildren { get; set; }

        public string BedType { get; set; } = "";

        public string ViewType { get; set; } = "";

        public bool IsSmoking { get; set; }

        public string ImagePath { get; set; } = "";
    }
}