
namespace Repository.Test;
using Repository;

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
        CollectionAssert.AreEqual(list.Pairs, new List<Domain.PairInfo>());
        
    }
    
    [TestMethod]
    public void AddPairInfoList_WhenNewPair_ShouldBeAdded()
    {
        // Arrange
        PairInfoList list = new PairInfoList();
        Domain.PairInfo pi = new Domain.PairInfo();
        
        // Act
        list.AddPair(pi);

        // Assert
        CollectionAssert.AreEqual(list.Pairs, new List<Domain.PairInfo>{pi});
        
    }
    
    [TestMethod]
    public void AddPair_WhenDifferentScores_ShouldAddInCorrectOrder()
    {
     
        // Arrange
        PairInfoList list = new PairInfoList();
        Domain.PairInfo pi1 = new Domain.PairInfo();
        pi1.Score = 1;
        pi1.IdA = 1;
        pi1.IdB = 2;
        Domain.PairInfo pi2 = new Domain.PairInfo();
        pi2.Score = 2;
        pi2.IdA = 3;
        pi2.IdB = 4;
        
        
        // Act
        list.AddPair(pi1);
        list.AddPair(pi2);

        // Assert
        CollectionAssert.AreEqual(list.Pairs, new List<Domain.PairInfo>{pi2, pi1});
     
    }

    
    /*
    
     [TestMethod]
     public void AddPair_WhenDuplicatePair_ShouldThrowException()
     {
     
     // Arrange
        PairInfoList list = new PairInfoList();
        Domain.PairInfo pi1 = new Domain.PairInfo();
        list.AddPair(pi1);
        
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException> (() => list.AddPair(pi1));

        // Assert
        Assert.AreEqual("El par ya fue agregado a la lista", ex.Message);
     
     }
     
     */
    
    
}