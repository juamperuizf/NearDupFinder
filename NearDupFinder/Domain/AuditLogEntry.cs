namespace Services.Audit;

public class AuditLogEntry
{

        public DateTime Timestamp { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
}