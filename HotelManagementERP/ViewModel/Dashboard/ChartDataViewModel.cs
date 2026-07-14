namespace HotelManagementERP.ViewModel.Dashboard;

public class ChartDataViewModel
{
    public List<string> Labels { get; set; } = new();
    public List<decimal> Values { get; set; } = new();
    public string Title { get; set; } = "";
}