namespace Domain;

public class AuditLogEntry
{
        public int Id { get; set; } //Por las dudas que necesite pk

        public DateTimeOffset Timestamp { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        
        public DateTimeOffset? End { get; set; }

        public AuditLogEntry()
        {
                Timestamp = DateTimeOffset.Now;
        }
}