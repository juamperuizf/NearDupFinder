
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
    /*
    [TestMethod]
    public void AddPairInfoList_WhenNewPair_ShouldBeAdded()
    {
        // Arrange
        PairInfoList list = new PairInfoList();
        DuplicateDetector detector = new DuplicateDetector();
        /*
         Catalog catalog = new Catalog("catalogTitle", "catalogDescription")
        
            string titleA = "Celular Samsung Galaxy S21";
            string brandA = "Samsung";
            string modelA = "Galaxy S21";
            string descriptionA = "Smartphone con pantalla AMOLED y camara triple";
            string categoryA = "Celulares";
            Catalog catalogA = catalog;
            
                Item itemA = new Item(titleA, brandA, modelA, descriptionA, categoryA, catalogA);
            
            string titleB = "Samsung Galaxy S21 celular";
            string brandB = "Samsung";
            string modelB = "Galaxy S21";
            string descriptionB = "Celular con camara triple y pantalla amoled";
            string categoryB = "Celulares";
            Catalog catalogB = catalog;
            
                Item itemB = new Item(titleB, brandB, modelB, descriptionB, categoryB, catalogB);
        
        PairInfo pi = detector.CreatePairInfo(itemA, itemB);         
         */
        /*
        // Act
        list.Pairs.AddPair(pi);
        

        // Assert
        CollectionAssert.AreEqual(list.Pairs, new List<PairInfo>{pi});
        
    }
*/
    
    /*
     [TestMethod]
     public void AddPair_WhenDuplicatePair_ShouldThrowException()
     {
     
     // Arrange
        PairInfoList list = new PairInfoList();
        DuplicateDetector detector = new DuplicateDetector();
        /*
         Catalog catalog = new Catalog("catalogTitle", "catalogDescription");
        
            string titleA = "Celular Samsung Galaxy S21";
            string brandA = "Samsung";
            string modelA = "Galaxy S21";
            string descriptionA = "Smartphone con pantalla AMOLED y camara triple";
            string categoryA = "Celulares";
            Catalog catalogA = catalog;
            
                Item itemA = new Item(titleA, brandA, modelA, descriptionA, categoryA, catalogA);
            
            string titleB = "Samsung Galaxy S21 celular";
            string brandB = "Samsung";
            string modelB = "Galaxy S21";
            string descriptionB = "Celular con camara triple y pantalla amoled";
            string categoryB = "Celulares";
            Catalog catalogB = catalog;
            
                Item itemB = new Item(titleB, brandB, modelB, descriptionB, categoryB, catalogB);
        
        PairInfo pi1 = detector.CreatePairInfo(itemA, itemB);    
        PairInfo pi2 = detector.CreatePairInfo(itemB, itemA);
                 
         * /
        list.Pairs.AddPair(pi1);
        
        // Act
        Exception ex = Assert.ThrowException<ArgumentException> (() => list.Pairs.AddPair(pi2));

        // Assert
        Assert.AreEqual("El par ya fue agregado a la lista", ex.Message);
     
     }
     */
    
    
    
    
}