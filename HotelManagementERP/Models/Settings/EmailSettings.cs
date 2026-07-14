namespace HotelManagementERP.Models.Settings
{
    public class EmailSettings
    {
        public string SenderName { get; set; } = "";
        public string SenderEmail { get; set; } = "";
        public string AppPassword { get; set; } = "";
        public string SmtpServer { get; set; } = "";
        public int Port { get; set; }
    }
}