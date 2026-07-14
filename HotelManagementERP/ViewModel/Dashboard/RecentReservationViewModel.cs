namespace HotelManagementERP.ViewModel.Dashboard;

public class RecentReservationViewModel
{
    public string ReservationNo { get; set; } = "";
    public string Guest { get; set; } = "";
    public string Room { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CheckIn { get; set; }
}