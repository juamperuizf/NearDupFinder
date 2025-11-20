using Domain;
namespace Repository.Interfaces;

public interface IAuditLogRepository
{
    void Add(AuditLogEntry entry);
    List<AuditLogEntry> GetAllLogs();
}
