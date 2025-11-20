using Domain;
using ClosedXML.Excel;
using Repository.Interfaces;

namespace Services.Audit {
    
    public class AuditService
    {
        private readonly IAuditLogRepository _entries;
        
        public AuditService(IAuditLogRepository repo)
        {
            _entries = repo;
        }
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
        
        public IEnumerable<AuditLogEntry> GetAll() => _entries.GetAllLogs();
        
        public IEnumerable<AuditLogEntry> GetByDate(DateTimeOffset start, DateTimeOffset end)
        {
            return _entries.GetAllLogs()
                .Where(e => e.Timestamp >= start && e.Timestamp <= end);
        }

        public void SeedEntry(AuditLogEntry entry)
        {
            _entries.Add(entry);
        }
        
        public void ExportToCsv(string path, DateTimeOffset start, DateTimeOffset end)
        {
            var filteredEntries = GetByDate(start, end);
            using var writer = new StreamWriter(path);
            writer.WriteLine("Timestamp, UserEmail, Action, Details");
            foreach (var e in filteredEntries)
            {
                writer.WriteLine($"{e.Timestamp:o},{e.UserEmail},{e.Action},{e.Details}");
            }
        }

        public void ExportToXlsx(string path, DateTimeOffset start, DateTimeOffset end)
        {
            var filteredEntries = GetByDate(start, end);
            
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("AuditLog");
            
            worksheet.Cell(1, 1).Value = "Timestamp";
            worksheet.Cell(1, 2).Value = "UserEmail";
            worksheet.Cell(1, 3).Value = "Action";
            worksheet.Cell(1, 4).Value = "Details";
            worksheet.Row(1).Style.Font.Bold = true;

            int row = 2;
            foreach (var e in filteredEntries)
            {
                worksheet.Cell(row, 1).Value = e.Timestamp.DateTime;
                worksheet.Cell(row, 2).Value = e.UserEmail;
                worksheet.Cell(row, 3).Value = e.Action;
                worksheet.Cell(row, 4).Value = e.Details;
                row++;
            }
            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(path);
        }
        
    }
}