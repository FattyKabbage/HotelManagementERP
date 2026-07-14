namespace HotelManagementERP.ViewModel.Dashboard;

public class HousekeepingRoomDisplayViewModel
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = "";
    public string RoomType { get; set; } = "";
    public string Status { get; set; } = "";
    public string ImagePath { get; set; } = "";
    public int Floor { get; set; }
    public int Capacity { get; set; }
    //public decimal Price { get; set; }
}