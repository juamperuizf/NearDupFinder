using Domain;
using Repository.Interfaces;

namespace Repository.SqlRepository;

public class NotificationRepository : INotificationRepository
{
    private readonly SqlContext _context;

    public NotificationRepository(SqlContext context)
    {
        _context = context;
    }

    public void Add(Notification notification)
    {
        _context.Notifications.Add(notification);
        _context.SaveChanges();
    }

    public List<Notification> GetAll()
    {
        return _context.Notifications.ToList();
    }
}
