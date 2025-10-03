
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
    
    [TestMethod]
    public void CreatePairInfoList_WhenInitialized_ShouldCreateEmptyPairInfoList()
    {
        // Arrange
        
        
        // Act
        PairInfoList list = new PairInfoList();
        

        // Assert
        CollectionAssert.AreEqual(list.Pairs, new List<PairInfo>());
        
    }
    
    
}