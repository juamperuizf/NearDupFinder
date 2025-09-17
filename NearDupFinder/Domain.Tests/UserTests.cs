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

}