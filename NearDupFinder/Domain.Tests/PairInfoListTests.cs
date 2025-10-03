
namespace Domain.Tests;
using Domain;

[TestClass]
public class PairInfoListTests
{
    
    [TestMethod]
    public void CreatePairInfoList_ShouldCreatePairInfoList()
    {
        // Arrange
        
        
        // Act
        PairInfoList list = new PairInfoList();

        // Assert
        Assert.IsNotNull(list);
        
    }
    
    //CreatePairInfoList_WhenInitialized_ShouldCreateEmptyPairInfoList
}