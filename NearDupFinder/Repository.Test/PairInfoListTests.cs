
namespace Repository.Test;
using Repository;

[TestClass]
public class PairInfoListTests
{
    private PairInfoList _list;

    [TestInitialize]
    public void Setup()
    {
        _list = new PairInfoList(); 
    }
    
    [TestMethod]
    public void CreatePairInfoList_ShouldCreatePairInfoList()
    {
        // Arrange
        
        
        // Act
        PairInfoList _list = new PairInfoList();

        // Assert
        Assert.IsNotNull(_list);
        
    }
    
    [TestMethod]
    public void CreatePairInfoList_WhenInitialized_ShouldCreateEmptyPairInfoList()
    {
        // Arrange
        
        
        // Act
        PairInfoList _list = new PairInfoList();
        

        // Assert
        CollectionAssert.AreEqual(_list.Pairs, new List<Domain.PairInfo>());
        
    }
    
    [TestMethod]
    public void AddPairInfoList_WhenNewPair_ShouldBeAdded()
    {
        // Arrange
        PairInfoList _list = new PairInfoList();
        Domain.PairInfo pi = new Domain.PairInfo();
        
        // Act
        _list.AddPair(pi);

        // Assert
        CollectionAssert.AreEqual(_list.Pairs, new List<Domain.PairInfo>{pi});
        
    }
    
    [TestMethod]
    public void AddPair_WhenDifferentScores_ShouldAddInCorrectOrder()
    {
     
        // Arrange
        PairInfoList _list = new PairInfoList();
        Domain.PairInfo pi1 = new Domain.PairInfo();
        pi1.Score = 1;
        pi1.IdA = 1;
        pi1.IdB = 2;
        Domain.PairInfo pi2 = new Domain.PairInfo();
        pi2.Score = 3;
        pi2.IdA = 3;
        pi2.IdB = 4;
        Domain.PairInfo pi3 = new Domain.PairInfo();
        pi3.Score = 2;
        pi3.IdA = 3;
        pi3.IdB = 4;
        
        
        // Act
        _list.AddPair(pi1);
        _list.AddPair(pi2);
        _list.AddPair(pi3);

        // Assert   
        Assert.AreEqual(3, _list.Pairs.Count);
        Assert.AreEqual(pi2, _list.Pairs[0]);
        Assert.AreEqual(pi3, _list.Pairs[1]);
        Assert.AreEqual(pi1, _list.Pairs[2]);
     
    }

    [TestMethod]
    public void AddPair_WhenSameScores_ShouldAddInCorrectOrder()
    {

        // Arrange
        PairInfoList _list = new PairInfoList();
        Domain.PairInfo pi1 = new Domain.PairInfo();
        pi1.Score = 1;
        pi1.IdA = 1;
        pi1.IdB = 6;
        Domain.PairInfo pi2 = new Domain.PairInfo();
        pi2.Score = 2;
        pi2.IdA = 3;
        pi2.IdB = 5;
        Domain.PairInfo pi3 = new Domain.PairInfo();
        pi3.Score = 2;
        pi3.IdA = 2;
        pi3.IdB = 4;

        // Act
        _list.AddPair(pi1);
        _list.AddPair(pi2);
        _list.AddPair(pi3);

        // Assert   
        Assert.AreEqual(3, _list.Pairs.Count);
        Assert.AreEqual(pi3, _list.Pairs[0]);
        Assert.AreEqual(pi2, _list.Pairs[1]);
        Assert.AreEqual(pi1, _list.Pairs[2]);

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