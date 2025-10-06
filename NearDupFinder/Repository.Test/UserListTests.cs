namespace Repository.Test;
using Repository;

[TestClass]
public class UserListTests
{
    private UserList _list;

    [TestInitialize]
    public void Setup()
    {
        _list = new UserList();
    }
    
    [TestMethod]
    public void CreateUserList_ShouldCreateUserList()
    {
        // Arrange


        // Act


        // Assert
        Assert.IsNotNull(_list);
        CollectionAssert.AreEqual(_list.Users, new List<Domain.User>());

    }
    
}