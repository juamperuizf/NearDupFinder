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
    
}