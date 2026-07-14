using Microsoft.AspNetCore.SignalR;

namespace HotelManagementERP.Hubs
{
    public class ErpHub : Hub
    {
        public Task Ping()
        {
            return Task.CompletedTask;
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}