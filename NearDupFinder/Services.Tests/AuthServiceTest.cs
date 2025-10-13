namespace ServicesTests;
using Services;


[TestClass]
public class AuthServiceTests
{
    [TestMethod]
    public void AuthService_ShouldStartLoggedOut()
    {
        // Arrange
        var authService = new AuthService();

        // Assert
        Assert.IsFalse(authService.IsLoggedIn);
        Assert.IsNull(authService.LoggedUserEmail);
    }
    
}
