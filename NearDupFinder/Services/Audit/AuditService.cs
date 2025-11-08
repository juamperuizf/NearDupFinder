using Domain;

namespace Services.Audit {
    
    public class AuditService
    {
        private readonly List<AuditLogEntry> _entries = new();
        public void Log(string userEmail, string action, string details)
        {
            var entry = new AuditLogEntry
            { 
                Timestamp = DateTime.UtcNow,
                UserEmail = userEmail,
                Action = action,
                Details = details
            };


            _entries.Add(entry);
        }


        public IEnumerable<AuditLogEntry> GetAll() => _entries.ToList();


        public IEnumerable<AuditLogEntry> GetByDate(DateTimeOffset start, DateTimeOffset end)
        {
            return _entries.Where(e => e.Timestamp >= start && e.Timestamp <= end);
        }
        
        public void SeedEntry(AuditLogEntry entry)
        {
            _entries.Add(entry);
        }
        public void ExportToCsv(string path, DateTime start, DateTime end)
        {
            var filteredEntries = GetByDate(start, end);
            using var writer = new StreamWriter(path);
            writer.WriteLine("Timestamp, UserEmail, Action, Details");
            foreach (var e in filteredEntries)
            {
                writer.WriteLine($"{e.Timestamp:o},{e.UserEmail},{e.Action},{e.Details}");
            }
        }



        public AuditService() { }
    }
}