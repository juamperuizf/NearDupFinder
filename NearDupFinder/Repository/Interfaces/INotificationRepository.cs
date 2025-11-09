using Domain;
namespace Repository.Interfaces;

public class INotificationRepository
{
    void Add(Notification notification);
    List<Notification> GetAll(User user);
    Notification? GetById(int id);
    void Update(Notification notification);
}