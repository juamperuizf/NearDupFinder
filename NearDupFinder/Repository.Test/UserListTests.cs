using Microsoft.EntityFrameworkCore;
using Repository.SqlRepository;

namespace Repository.Test;
using Repository.Interfaces;
using Repository;
using Domain;

[TestClass]
public class UserListTests
{
    private IUserList _list;
    private SqlContext _sqlContext;

    [TestInitialize]
    public void Setup()
    {
        var optionBuilder = new DbContextOptionsBuilder<SqlContext>();
        optionBuilder.UseInMemoryDatabase("TestDb");
        _sqlContext = new SqlContext(optionBuilder.Options);
        _sqlContext.Database.EnsureDeleted();
        _list = new UserRepository(_sqlContext);
        
    }
    
    [TestMethod]
    public void CreateUserList_ShouldCreateUserList()
    {
        // Arrange


        // Act


        // Assert
        Assert.IsNotNull(_list);
        CollectionAssert.AreEqual(_list.Users, new List<User>());

    }
    
    [TestMethod]
    public void AddUser_WhenNewUser_ShouldBeAdded()
    {
        // Arrange

        User user = new User
        {
            Name = "TestName",
            Surname = "TestSurname",
            Email = "test@mail.com",
            Password = "Password.1", 
            BirthDate = new DateTime(2000, 1, 1),
            Roles = {UserRoles.Admin,  UserRoles.Supervisor}
        };

        // Act
        _list.AddUser(user);

        // Assert
        CollectionAssert.AreEqual(_list.Users, new List<User> { user });

    }
    
   
    [TestMethod]
    public void SearchUser_WhenUserExists_ShouldBeReturned()
    {
        // Arrange
        
        User u1 = new User
        {
            Name = "TestNameA",
            Surname = "TestSurnameA",
            Email = "test1@mail.com",
            Password = "Password.1", 
            BirthDate = new DateTime(2000, 1, 1),
            Roles = {UserRoles.Admin,  UserRoles.Supervisor}
        };
        User u2 = new User
        {
            Name = "TestNameB",
            Surname = "TestSurnameB",
            Email = "test2@mail.com",
            Password = "Password.1", 
            BirthDate = new DateTime(2000, 1, 1),
            Roles = {UserRoles.Admin,  UserRoles.Supervisor}
        };
        User u3 = new User
        {
            Name = "TestNameC",
            Surname = "TestSurnameC",
            Email = "test3@mail.com",
            Password = "Password.1", 
            BirthDate = new DateTime(2000, 1, 1),
            Roles = {UserRoles.Admin,  UserRoles.Supervisor}
        };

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
        User user = new User
        {
            Name = "TestName",
            Surname = "TestSurname",
            Email = "test@mail.com",
            Password = "Password.1", 
            BirthDate = new DateTime(2000, 1, 1),
            Roles = {UserRoles.Admin,  UserRoles.Supervisor}
        };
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

        User u1 = new User
        {
            Name = "TestNameA",
            Surname = "TestSurnameA",
            Email = "test1@mail.com",
            Password = "Password.1", 
            BirthDate = new DateTime(2000, 1, 1),
            Roles = {UserRoles.Admin,  UserRoles.Supervisor}
        };
        User u2 = new User
        {
            Name = "TestNameB",
            Surname = "TestSurnameB",
            Email = "test2@mail.com",
            Password = "Password.1", 
            BirthDate = new DateTime(2000, 1, 1),
            Roles = {UserRoles.Admin,  UserRoles.Supervisor}
        };
        User u3 = new User
        {
            Name = "TestNameC",
            Surname = "TestSurnameC",
            Email = "test3@mail.com",
            Password = "Password.1", 
            BirthDate = new DateTime(2000, 1, 1),
            Roles = {UserRoles.Admin,  UserRoles.Supervisor}
        };

        _list.AddUser(u1);
        _list.AddUser(u2);
        _list.AddUser(u3);


        // Act
        _list.DeleteUser(u1);

        // Assert
        Assert.AreNotEqual(u1, _list.SearchUser(u1.Email));
        Assert.AreEqual(u2, _list.SearchUser(u2.Email));
        Assert.AreEqual(u3, _list.SearchUser(u3.Email));
        Assert.AreEqual(2, _list.Users.Count);
    }
    
    
    
    [TestMethod]
    public void DeleteUser_WhenAllUsersDeleted_ShouldLeaveEmptyList()
    {
        User u1 = new User
        {
            Name = "TestNameA",
            Surname = "TestSurnameA",
            Email = "test1@mail.com",
            Password = "Password.1", 
            BirthDate = new DateTime(2000, 1, 1),
            Roles = {UserRoles.Admin,  UserRoles.Supervisor}
        };
        User u2 = new User
        {
            Name = "TestNameB",
            Surname = "TestSurnameB",
            Email = "test2@mail.com",
            Password = "Password.1", 
            BirthDate = new DateTime(2000, 1, 1),
            Roles = {UserRoles.Admin,  UserRoles.Supervisor}
        };
        

        _list.AddUser(u1);
        _list.AddUser(u2);

        _list.DeleteUser(u1);
        _list.DeleteUser(u2);

        Assert.AreEqual(0, _list.Users.Count);
    }
    
    [TestMethod]
    public void DeleteUser_WhenUserIsNull_ShouldThrowException()
    {
        // Arrange 
        //Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.DeleteUser(null));
        //Assert
        Assert.AreEqual("No existe un user con el email especificado", ex.Message);
    }
    
    [TestMethod]
    public void UpdateUser_WhenUserExists_ShouldUpdateName()
    {
        // Arrange
        User user = new User
        {
            Name = "TestName",
            Surname = "TestSurname",
            Email = "test@mail.com",
            Password = "Password.1", 
            BirthDate = new DateTime(2000, 1, 1),
            Roles = {UserRoles.Admin,  UserRoles.Supervisor}
        };
        _list.AddUser(user);
        
        string newName = "nuevo";
        user.Name = newName; 

        // Act
        _list.UpdateUser(user);

        // Assert
        User updated = _list.SearchUser("test@mail.com");
        Assert.AreEqual(newName, updated.Name);
        Assert.AreEqual(1, _list.Users.Count);
    }
    
    [TestMethod]
    public void UpdateUser_WhenUserIsNull_ShouldThrowException()
    {
        //Arrange
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.UpdateUser(null));

        // Assert
        Assert.AreEqual("El user no puede ser nulo", ex.Message);
    }
    
    [TestMethod]
    public void SearchUser_ShouldEagerLoadNotifications()
    {
        // Arrange
        User user = new User
        {
            Name = "TestName",
            Surname = "TestSurname",
            Email = "test@mail.com",
            Password = "Password.1", 
            BirthDate = new DateTime(2000, 1, 1),
            Roles = {UserRoles.Admin,  UserRoles.Supervisor}
        };
        Item item = new Item("itemA", "desc", new Catalogue(), 10.0, 5);
        user.AddNotification(new Notification(user, item));
        
        _list.AddUser(user); 
        
        // Act
        var result = _list.SearchUser("test@mail.com");

        // Assert
        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Notifications);
        Assert.IsTrue(result.Notifications.Count > 0);
        Assert.AreEqual(item, result.Notifications.First().Item);
    }
    
}