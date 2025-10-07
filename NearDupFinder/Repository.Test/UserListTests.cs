namespace Repository.Test;
using Repository.Interfaces;
using Repository;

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
        CollectionAssert.AreEqual(_list.Users, new List<Domain.User>());

    }
    
    [TestMethod]
    public void AddUser_WhenNewUser_ShouldBeAdded()
    {
        // Arrange

        Domain.User u = new Domain.User();

        // Act
        _list.AddUser(u);

        // Assert
        CollectionAssert.AreEqual(_list.Users, new List<Domain.User> { u });

    }
    
    [TestMethod]
    public void AddUser_WhenDuplicateUser_ShouldThrowException()
    {

        // Arrange
        Domain.User u = new Domain.User();
        u.Name = "nombre";
        _list.AddUser(u);

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.AddUser(u));

        // Assert
        Assert.AreEqual("El user ya fue agregado a la lista", ex.Message);

    }
 
    [TestMethod]
    public void AddUser_WhenUserIsNull_ShouldThrowException()
    {
        //Arrange
        //Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.AddUser(null));
        //Assert
        Assert.AreEqual("El user no puede ser nulo", ex.Message);
    }
    
    [TestMethod]
    public void SearchUser_WhenUserExists_ShouldBeReturned()
    {
        // Arrange
        
        Domain.User u1 = new Domain.User();
        u1.Name = "nameA";
        Domain.User u2 = new Domain.User();
        u2.Name = "nameB";
        Domain.User u3 = new Domain.User();
        u3.Name = "nameC";

        _list.AddUser(u1);
        _list.AddUser(u2);
        _list.AddUser(u3);

        // Act

        // Assert
        Assert.AreEqual(u1, _list.SearchUser(u1.Name));
        Assert.AreEqual(u2, _list.SearchUser(u2.Name));
        Assert.AreEqual(u3, _list.SearchUser(u3.Name));

    }
    
    [TestMethod]
    public void SearchUser_WhenUserDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        Domain.User u = new Domain.User();
        u.Name = "EsteNombreExiste";
        _list.AddUser(u);

        // Act
        // Assert
        Assert.IsNull(_list.SearchUser("EsteNombreNoExiste"));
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

        
        Domain.User u1 = new Domain.User();
        u1.Name = "nameA";
        Domain.User u2 = new Domain.User();
        u2.Name = "nameB";
        Domain.User u3 = new Domain.User();
        u3.Name = "nameC";

        _list.AddUser(u1);
        _list.AddUser(u2);
        _list.AddUser(u3);


        // Act
        _list.DeleteUser(u1.Name);

        // Assert
        Assert.AreNotEqual(u1, _list.SearchUser(u1.Name));
        Assert.AreEqual(u2, _list.SearchUser(u2.Name));
        Assert.AreEqual(u3, _list.SearchUser(u3.Name));
        Assert.AreEqual(2, _list.Users.Count);
    }
    
    [TestMethod]
    public void DeleteUser_WhenUserDoesNotExist_ShouldThrowException()
    {
        // Arrange

        Domain.User u1 = new Domain.User();
        u1.Name = "nameA";
        Domain.User u2 = new Domain.User();
        u2.Name = "nameB";
        Domain.User u3 = new Domain.User();
        u3.Name = "nameC";

        _list.AddUser(u1);
        _list.AddUser(u2);
        _list.AddUser(u3);

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.DeleteUser("EsteNameNoExiste"));

        // Assert
        Assert.AreEqual("No existe un user con el name especificado", ex.Message);
    }
    
    [TestMethod]
    public void DeleteUser_WhenAllUsersDeleted_ShouldLeaveEmptyList()
    {
        Domain.User u1 = new Domain.User();
        u1.Name = "nameA";
        Domain.User u2 = new Domain.User();
        u2.Name = "nameB";

        _list.AddUser(u1);
        _list.AddUser(u2);

        _list.DeleteUser(u1.Name);
        _list.DeleteUser(u2.Name);

        Assert.AreEqual(0, _list.Users.Count);
    }
    
}