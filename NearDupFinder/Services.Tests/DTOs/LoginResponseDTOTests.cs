using Microsoft.VisualStudio.TestTools.UnitTesting;
using Services.DTOs;

namespace Services.Tests.DTOs;

[TestClass]
public class LoginResponseDtoTests
{
    [TestMethod]
    public void Constructor_ShouldInitializeDefaults()
    {
        // Arrange & Act
        var dto = new LoginResponseDto();

        // Assert
        Assert.AreEqual(string.Empty, dto.Name);
        Assert.AreEqual(string.Empty, dto.Surname);
        Assert.AreEqual(string.Empty, dto.Role);
        Assert.IsFalse(dto.Success);
        Assert.IsNull(dto.ErrorMessage);
    }
    
    [TestMethod]
    public void Properties_ShouldBeSettable()
    {
        // Arrange
        var dto = new LoginResponseDto();

        // Act
        dto.Name = "Juan";
        dto.Surname = "Pérez";
        dto.Role = "Admin";
        dto.Success = true;
        dto.ErrorMessage = "Error test";

        // Assert
        Assert.AreEqual("Juan", dto.Name);
        Assert.AreEqual("Pérez", dto.Surname);
        Assert.AreEqual("Admin", dto.Role);
        Assert.IsTrue(dto.Success);
        Assert.AreEqual("Error test", dto.ErrorMessage);
    }

}