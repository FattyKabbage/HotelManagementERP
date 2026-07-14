namespace HotelManagementERP.ViewModel.Checkout
{
    public class CompleteCheckoutViewModel
    {
        public int CheckInId { get; set; }

        public int GuestId { get; set; }

        public int RoomId { get; set; }

        public string GuestName { get; set; } = "";

        public string RoomNumber { get; set; } = "";

        public DateTime CheckInDate { get; set; }

        public DateTime ExpectedCheckOutDate { get; set; }

        public DateTime ActualCheckOutDate { get; set; }

        public decimal RoomCharge { get; set; }

        public decimal LateCheckoutFee { get; set; }

        public decimal OtherCharges { get; set; }

        public decimal TotalCharge { get; set; }

        public string AssignedHousekeeperId { get; set; } = "";
    }
}
