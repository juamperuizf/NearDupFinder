using Domain;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;

namespace Repository.SqlRepository;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly SqlContext _context;

    public AuditLogRepository(SqlContext context)
    {
        _context = context;
    }

    public void Add(AuditLogEntry entry)
    {
        if (entry == null)
            throw new ArgumentException("Log entry cant be null.");

        _context.AuditLogs.Add(entry);
        _context.SaveChanges();
    }

    public List<AuditLogEntry> GetAllLogs()
    {
        return _context.AuditLogs
            .ToList();
    }

}