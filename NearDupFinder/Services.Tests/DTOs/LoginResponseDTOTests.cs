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
}