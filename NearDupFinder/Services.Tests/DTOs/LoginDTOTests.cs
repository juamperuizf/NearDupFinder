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
}