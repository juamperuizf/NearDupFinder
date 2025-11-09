namespace Domain.Tests;

[TestClass]
public class NotificationTests
{
    [TestMethod]
    public void CreateNotification_WhenValidUserAndItem_ShouldAssignThem()
    {
        var user = new User { Email = "revisor@mail.com" };
        var catalogue = new Catalogue();
        var item = new Item("Titulo1", "Desc1", catalogue,1 ,1);

        var noti = new Notification(user, item);

        Assert.AreEqual(user, noti.User);
        Assert.AreEqual(item, noti.Item);
    }
    
    [TestMethod]
    public void CreateNotification_ShouldInitializeWithDefaults()
    {
        var noti = new Notification(new User(), new Item());
        
        Assert.IsFalse(noti.IsRead);
        Assert.IsTrue(noti.Date <= DateTime.Now);
    }
    
    [TestMethod]
    public void MarkAsRead_ShouldSetIsReadToTrue()
    {
        var noti = new Notification(new User(), new Item());

        noti.MarkAsRead();

        Assert.IsTrue(noti.IsRead);
    }


    
}
