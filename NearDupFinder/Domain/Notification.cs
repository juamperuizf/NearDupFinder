namespace Domain;

public class Notification {
    public int Id { get; set; }
    public Item Item { get; set; }
    public DateTime Date { get; private set; } = DateTime.UtcNow;
    public bool IsRead { get; set; }
    
    //Para la DB
    public int UserId { get; set; }
    public User User { get; set; }

    public Notification(User user, Item item)
    {
        User = user;
        Item = item;
        Date = DateTime.Now;
    }

    public void MarkAsRead()
    {
        IsRead = true;
    }
    
    public Notification() { }

}
