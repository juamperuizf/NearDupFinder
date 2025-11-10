namespace Domain;

public class Notification {
    public int Id { get; set; }
    public User User { get; set; }
    public Item Item { get; set; }
    public DateTime Date { get;}
    public bool IsRead { get; set; }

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
