namespace HotelManagementERP.ViewModel.AuditTrail
{
    public class AuditTrailIndexViewModel
    {
        public List<AuditTrailItemViewModel> Logs { get; set; } = new();
        public string SearchTerm { get; set; } = "";
        public string Module { get; set; } = "All";
        public string Action { get; set; } = "All";
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 15;
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public int CreatedCount { get; set; }
        public int UpdatedCount { get; set; }
        public int DeletedCount { get; set; }
        public int TodayCount { get; set; }
        public List<string> Modules { get; set; } = new();
        public List<string> Actions { get; set; } = new();
    }

    public class AuditTrailItemViewModel
    {
        public int Id { get; set; }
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
        public DateTime CreatedAt { get; set; }
    }
}