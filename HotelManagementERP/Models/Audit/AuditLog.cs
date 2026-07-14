namespace HotelManagementERP.Models.Audit
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public string UserName { get; set; } = "";
        public string UserRole { get; set; } = "";
        public string Action { get; set; } = "";
        public string Module { get; set; } = "";
        public string EntityName { get; set; } = "";
        public string EntityId { get; set; } = "";
        public string Description { get; set; } = "";
        public string ChangedColumns { get; set; } = "";
        public string OldValues { get; set; } = "";
        public string NewValues { get; set; } = "";
        public string IpAddress { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}