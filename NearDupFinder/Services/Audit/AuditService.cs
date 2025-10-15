namespace Services.Audit {
    
    public class AuditService
    {
        private readonly List<AuditLogEntry> entries = new();


        public void Log(string userEmail, string action, string entityType, string entityId, string details)
        {
            var entry = new AuditLogEntry
            {
                Timestamp = DateTime.UtcNow,
                UserEmail = userEmail,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                Details = details
            };


            entries.Add(entry);
        }


        public IEnumerable<AuditLogEntry> GetAll() => entries.ToList();
    }
}