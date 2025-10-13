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
    
    [TestMethod]
    public void Login_ShouldSetIsLoggedInTrue_AndStoreEmail()
    {
        // Arrange
        var authService = new AuthService();
        string email = "test@example.com";

        // Act
        authService.Login(email);

        // Assert
        Assert.IsTrue(authService.IsLoggedIn);
        Assert.AreEqual(email, authService.LoggedUserEmail);
    }
    [TestMethod]
    public void Logout_ShouldSetIsLoggedInFalse_AndClearEmail()
    {
        // Arrange
        var authService = new AuthService();
        string email = "test@example.com";
        authService.Login(email);

        // Act
        authService.Logout();

        // Assert
        Assert.IsFalse(authService.IsLoggedIn);
        Assert.IsNull(authService.LoggedUserEmail);
    }
}
