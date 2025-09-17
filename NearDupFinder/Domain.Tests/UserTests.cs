namespace Domain.Tests;

[TestClass]
public class UserTests
{

    [TestMethod]
    public void CreateUser_WhenValidParameters_ShouldCreateUser()
    {
        //Arrange
        User user = new User();
        
        //Act
        
        //Assert
        Assert.IsNotNull(user);
    }
    
}