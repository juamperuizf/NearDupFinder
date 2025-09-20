namespace Domain.Tests;

using Domain;
[TestClass]
public class UserTests
{
/*
    [TestMethod]
    public void CreateUser_WhenValidParameters_ShouldCreateUser()
    {
        //Arrange
        User user = new User();
        
        //Act
        
        //Assert
        Assert.IsNotNull(user);
    }*/
    
    [TestMethod]
    public void CreateUser_WhenNameIsValid_ShouldSetName()
    {
        // Arrange
        string name = "Juan";

        // Act
        User user = new User(name);

        // Assert
        Assert.AreEqual(name, user.Name);
    }
    
    [TestMethod]
    public void CreateUser_WhenNameIsNullOrWhiteSpace_ShouldThrowException()
    {

        Exception ex = Assert.ThrowsException<ArgumentException>(() => new User(""));
       
        
        // Arrange
        
        // Act

        // Assert
        Assert.AreEqual("El nombre no puede ser vacio", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenNameHasNumber_ShouldThrowException()
    {

        Exception ex = Assert.ThrowsException<ArgumentException>(() => new User("1"));
       
        
        // Arrange
        
        // Act

        // Assert
        Assert.AreEqual("El nombre no puede tener numeros", ex.Message);
    }
    
}