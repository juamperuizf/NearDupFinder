using Microsoft.VisualStudio.TestTools.UnitTesting;
using Services.DTOs;

namespace Services.Tests.DTOs;

[TestClass]
public class LoginDtoTests
{
    [TestMethod]
    public void Constructor_ShouldInitializeEmptyStrings()
    {
        var dto = new LoginDto();

        Assert.AreEqual(string.Empty, dto.Email);
        Assert.AreEqual(string.Empty, dto.Password);
    }
    
    [TestMethod]
    public void Properties_ShouldBeSettable()
    {
        // Arrange
        var dto = new LoginDto();

        // Act
        dto.Email = "user@example.com";
        dto.Password = "1234";

        // Assert
        Assert.AreEqual("user@example.com", dto.Email);
        Assert.AreEqual("1234", dto.Password);
    }

}