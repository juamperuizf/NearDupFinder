namespace Repository.Test;
using Repository.Interfaces;
using Repository;
using Domain;

[TestClass]
public class UserListTests
{
    private IUserList _list;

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
        CollectionAssert.AreEqual(_list.GetAll(), new List<User>());

    }
    
    [TestMethod]
    public void AddUser_WhenNewUser_ShouldBeAdded()
    {
        // Arrange

        User user = new User();

        // Act
        _list.AddUser(user);

        // Assert
        CollectionAssert.AreEqual(_list.GetAll(), new List<User> { user });

    }
    
   
    [TestMethod]
    public void SearchUser_WhenUserExists_ShouldBeReturned()
    {
        // Arrange
        
        User u1 = new User();
        u1.Email = "emailA@mail.com";
        User u2 = new User();
        u2.Email = "emailB@mail.com";
        User u3 = new User();
        u3.Email = "emailC@mail.com";

        _list.AddUser(u1);
        _list.AddUser(u2);
        _list.AddUser(u3);

        // Act

        // Assert
        Assert.AreEqual(u1, _list.SearchUser(u1.Email));
        Assert.AreEqual(u2, _list.SearchUser(u2.Email));
        Assert.AreEqual(u3, _list.SearchUser(u3.Email));

    }
    
    [TestMethod]
    public void SearchUser_WhenUserDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        User user = new User();
        user.Email = "EsteNoEmailExiste@mail.com";
        _list.AddUser(user);

        // Act
        // Assert
        Assert.IsNull(_list.SearchUser("EsteEmailNoExiste@mail.com"));
    }
    
    [TestMethod]
    public void SearchUser_WhenListIsEmpty_ShouldReturnNull()
    {
        Assert.IsNull(_list.SearchUser("EsteNombreNoExiste"));
    }
    
    [TestMethod]
    public void DeleteUser_WhenUserDoesExist_ShouldDeleteUser()
    {
        // Arrange

        User u1 = new User();
        u1.Email = "EmailA@mail.com";
        User u2 = new User();
        u2.Email = "EmailB@mail.com";
        User u3 = new User();
        u3.Email = "EmailC@mail.com";

        _list.AddUser(u1);
        _list.AddUser(u2);
        _list.AddUser(u3);


        // Act
        _list.DeleteUser(u1);

        // Assert
        Assert.AreNotEqual(u1, _list.SearchUser(u1.Email));
        Assert.AreEqual(u2, _list.SearchUser(u2.Email));
        Assert.AreEqual(u3, _list.SearchUser(u3.Email));
        Assert.AreEqual(2, _list.GetAll().Count);
    }
    
    
    
    [TestMethod]
    public void DeleteUser_WhenAllUsersDeleted_ShouldLeaveEmptyList()
    {
        User u1 = new User();
        u1.Email = "EmailA@mail.com";
        User u2 = new User();
        u2.Email = "EmailB@mail.com";

        _list.AddUser(u1);
        _list.AddUser(u2);

        _list.DeleteUser(u1);
        _list.DeleteUser(u2);

        Assert.AreEqual(0, _list.GetAll().Count);
    }
    
}