    using System.ComponentModel.DataAnnotations;

    namespace HotelManagementERP.ViewModel.LandingPage
    {
        public class ReservationSummaryViewModel
        {
            // Guest

            public string FirstName { get; set; } = "";

            public string LastName { get; set; } = "";

            public string Email { get; set; } = "";

            public string ContactNumber { get; set; } = "";

            public string? Address { get; set; }

            // Reservation

            public DateTime CheckInDate { get; set; }

            public DateTime CheckOutDate { get; set; }

            public int Adults { get; set; }

            public int Children { get; set; }

            public string? SpecialRequest { get; set; }

            // Room

            public int RoomId { get; set; }

            public string RoomNumber { get; set; } = "";

            //public string RoomType { get; set; } = "";

            //public string BedType { get; set; } = "";

            //public string ViewType { get; set; } = "";

            //public bool IsSmoking { get; set; }

            //public string ImagePath { get; set; } = "";

            //// Payment

            //public decimal DownPayment { get; set; }
        }
    }