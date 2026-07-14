namespace HotelManagementERP.ViewModel.LandingPage
{
    public class RecommendedRoomViewModel
    {
        public int Id { get; set; }

        public string RoomNumber { get; set; } = "";

        public string RoomType { get; set; } = "";

        public decimal DownPayment { get; set; }

        public int MaxAdults { get; set; }

        public int MaxChildren { get; set; }

        public string BedType { get; set; } = "";

        public string ViewType { get; set; } = "";

        public string ImagePath { get; set; } = "";

        public bool IsSmoking { get; set; }

        public int RecommendationScore { get; set; }
    }
}