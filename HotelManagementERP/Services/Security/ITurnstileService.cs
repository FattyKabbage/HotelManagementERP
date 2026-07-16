namespace HotelManagementERP.Services.Security
{
    public interface ITurnstileService
    {
        Task<bool> VerifyAsync(string token, string? remoteIp = null);
    }
}