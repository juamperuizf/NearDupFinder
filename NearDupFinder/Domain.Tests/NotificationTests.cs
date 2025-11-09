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

        var notif = new Notification(user, item);

        Assert.AreEqual(user, notif.User);
        Assert.AreEqual(item, notif.Item);
    }
    
}
