
namespace Domain.Tests;
using Domain;

[TestClass]
public class PairInfoTests
{
    
    [TestMethod]
    public void CreatePairInfo_WhenValidParameters_ShouldCreatePairInfo()
    {
        //Arrange
        PairInfo pi = new PairInfo();

        //Act

        //Assert
        Assert.IsNotNull(pi);
    }
    
}