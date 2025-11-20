using Microsoft.EntityFrameworkCore;
using Repository.SqlRepository;

namespace Repository.Test;
using Repository.Interfaces;
using Repository;
using Domain;

[TestClass]
public class UserRepositoryTests
{
    private IUserRepository _repository;
    private SqlContext _sqlContext;

    [TestInitialize]
    public void Setup()
    {
        var optionBuilder = new DbContextOptionsBuilder<SqlContext>();
        optionBuilder.UseInMemoryDatabase("TestDb");
        _sqlContext = new SqlContext(optionBuilder.Options);
        _sqlContext.Database.EnsureDeleted();
        _repository = new SqlRepository.UserRepository(_sqlContext);
        
    }
    
    [TestMethod]
    public void CreateUserList_ShouldCreateUserList()
    {
        // Arrange


        // Act


        // Assert
        Assert.IsNotNull(_repository);
        CollectionAssert.AreEqual(_repository.GetUsers(), new List<User>());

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
        _repository.AddUser(user);

        // Assert
        CollectionAssert.AreEqual(_repository.GetUsers(), new List<User> { user });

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

        _repository.AddUser(u1);
        _repository.AddUser(u2);
        _repository.AddUser(u3);

        // Act

        // Assert
        Assert.AreEqual(u1, _repository.SearchUser(u1.Email));
        Assert.AreEqual(u2, _repository.SearchUser(u2.Email));
        Assert.AreEqual(u3, _repository.SearchUser(u3.Email));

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
        _repository.AddUser(user);

        // Act
        // Assert
        Assert.IsNull(_repository.SearchUser("EsteEmailNoExiste@mail.com"));
    }
    
    [TestMethod]
    public void SearchUser_WhenListIsEmpty_ShouldReturnNull()
    {
        Assert.IsNull(_repository.SearchUser("EsteNombreNoExiste"));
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

        _repository.AddUser(u1);
        _repository.AddUser(u2);
        _repository.AddUser(u3);


        // Act
        _repository.DeleteUser(u1);

        // Assert
        Assert.AreNotEqual(u1, _repository.SearchUser(u1.Email));
        Assert.AreEqual(u2, _repository.SearchUser(u2.Email));
        Assert.AreEqual(u3, _repository.SearchUser(u3.Email));
        Assert.AreEqual(2, _repository.GetUsers().Count);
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
        

        _repository.AddUser(u1);
        _repository.AddUser(u2);

        _repository.DeleteUser(u1);
        _repository.DeleteUser(u2);

        Assert.AreEqual(0, _repository.GetUsers().Count);
    }
    
    [TestMethod]
    public void DeleteUser_WhenUserIsNull_ShouldThrowException()
    {
        // Arrange 
        //Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _repository.DeleteUser(null));
        //Assert
        Assert.AreEqual("No user exists with that email.", ex.Message);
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
        _repository.AddUser(user);
        
        string newName = "nuevo";
        user.Name = newName; 

        // Act
        _repository.UpdateUser(user);

        // Assert
        User updated = _repository.SearchUser("test@mail.com");
        Assert.AreEqual(newName, updated.Name);
        Assert.AreEqual(1, _repository.GetUsers().Count);
    }
    
    [TestMethod]
    public void UpdateUser_WhenUserIsNull_ShouldThrowException()
    {
        //Arrange
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _repository.UpdateUser(null));

        // Assert
        Assert.AreEqual("User cant be null.", ex.Message);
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
        
        _repository.AddUser(user); 
        
        // Act
        var result = _repository.SearchUser("test@mail.com");

        // Assert
        Assert.IsNotNull(result);
        Assert.IsNotNull(result.Notifications);
        Assert.IsTrue(result.Notifications.Count > 0);
        Assert.AreEqual(item, result.Notifications.First().Item);
    }
    
}