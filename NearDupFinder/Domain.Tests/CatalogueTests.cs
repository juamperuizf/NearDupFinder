namespace Domain.Tests;

using Domain;

[TestClass]
public class CatalogueTests
{
    [TestMethod]
    public void CreateCatalogue_WhenTitleIsValid_ShouldSetTitle()
    {
        // Arrange
        string title = "Celulares";

        // Act
        Catalogue catalogue = new Catalogue();
        catalogue.Title = title;

        // Assert
        Assert.AreEqual(title, catalogue.Title);
    } 
    
    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void CreateCatalogue_WhenEmptyTitle_ShouldThrowException(string title)
    {
        // Arrange
        Catalogue catalogue = new Catalogue();
    
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => catalogue.Title = title);
    
        // Assert
        Assert.AreEqual("El título no puede ser vacío", ex.Message);
    }
 
    [TestMethod]
    public void CreateCatalogue_WhenTitleHasMoreThan120Characters_ShouldThrowException()
    {
        // Arrange
        Catalogue catalogue = new Catalogue();
        string title = new string('A', 121); // title = AAAAAAAAA...A
    
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => catalogue.Title = title);
    
        //Assert
        Assert.AreEqual("El título no puede tener más de 120 caracteres",ex.Message);
    }

    [TestMethod]
    public void CreateCatalogue_WhenDescriptionHasMoreThan400Characters_ShouldThrowException()
    {
        // Arrange
        Catalogue catalogue = new Catalogue();
        string description = new string('A', 401); // title = AAAAAAAAA...A
    
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => catalogue.Description = description);
    
        //Assert
        Assert.AreEqual("La descripción no puede tener más de 400 caracteres",ex.Message);
    }

    
    [TestMethod]
    public void CreateCatalogue_WhenParametersAreValid_ShouldCreateClustersList()
    {
        // Arrange

        // Act
        Catalogue catalogue = new Catalogue();

        // Assert
        CollectionAssert.AreEqual(catalogue.Clusters, new List<Cluster>() );
    } 
    
    [TestMethod]
    public void AddCluster_WhenClusterIsValid_ShouldAddToList()
    {
        // Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var i1 = new Item("iPhone 13", "desc", cat);
        var i2 = new Item("iPhone 13 128Gb", "desc2", cat);
        var cluster = new Cluster(i1, i2);

        // Act
        cat.AddCluster(cluster);

        // Assert
        Assert.AreEqual(1, cat.Clusters.Count);
        Assert.IsTrue(cat.Clusters.Contains(cluster));
    }
    
    [TestMethod]
    public void RemoveCluster_WhenClusterExists_ShouldRemove()
    {
        //Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var i1 = new Item("A", "desc", cat);
        var i2 = new Item("B", "desc", cat);
        var cluster = new Cluster(i1, i2);
        cat.AddCluster(cluster);
        
        //Act
        cat.RemoveCluster(cluster);

        //Assert
        Assert.AreEqual(0, cat.Clusters.Count);
    }
    
    [TestMethod]
    public void RemoveCluster_WhenClusterNotInCatalogue_ShouldThrow()
    {
        //Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var i1 = new Item("A", "desc", cat);
        var i2 = new Item("B", "desc", cat);
        
        //Act
        var cluster = new Cluster(i1, i2);
        var ex = Assert.ThrowsException<InvalidOperationException>(() => cat.RemoveCluster(cluster));

        //Assert
        Assert.AreEqual("El cluster a eliminar no existe", ex.Message);
    }
    
    [TestMethod]
    public void CreateCatalogue_WhenParametersAreValid_ShouldCreateItemList()
    {
        // Arrange

        // Act
        Catalogue catalogue = new Catalogue();

        // Assert
        CollectionAssert.AreEqual(catalogue.Items, new List<Item>() );
    } 

    [TestMethod]
    public void AddItem_WhenItemIsValid_ShouldAddToList()
    {
        // Arrange
        Catalogue cat = new Catalogue("Celulares", "Catálogo de celulares");
        Item item = new Item("iPhone 13", "desc", cat);
        
        // Act
        cat.AddItem(item);

        // Assert
        Assert.AreEqual(1, cat.Items.Count);
        Assert.IsTrue(cat.Items.Contains(item));
    }
    
    [TestMethod]
    public void DeleteItem_WhenItemExists_ShouldDelete()
    {
        //Arrange
        Catalogue cat = new Catalogue("Celulares", "Catálogo de celulares");
        Item item = new Item("A", "desc", cat);
        cat.AddItem(item);
        
        //Act
        cat.DeleteItem(item);

        //Assert
        Assert.AreEqual(0, cat.Items.Count);
    }

    [TestMethod]
    public void DeleteItem_WhenItemNotInCatalogue_ShouldThrow()
    {
        //Arrange
        Catalogue cat = new Catalogue("Celulares", "Catálogo de celulares");
        Item item = new Item("A", "desc", cat);
        
        //Act
        var ex = Assert.ThrowsException<InvalidOperationException>(() => cat.DeleteItem(item));

        //Assert
        Assert.AreEqual("El item a eliminar no existe", ex.Message);
    }
    
    [TestMethod]
    public void CreateCatalogue_WhenParametersAreValid_ShouldCreatePairInfoList()
    {
        // Arrange

        // Act
        Catalogue catalogue = new Catalogue();

        // Assert
        CollectionAssert.AreEqual(catalogue.Items, new List<PairInfo>() );
    } 
    
    [TestMethod]
    public void AddPairInfo_WhenPairInfoIsValid_ShouldAddToList()
    {
        // Arrange
        PairInfo pairInfo = new PairInfo(1 ,2);
        Catalogue catalogue = new Catalogue();
        
        // Act
        catalogue.AddPairInfo(pairInfo);

        // Assert
        Assert.AreEqual(1, catalogue.Pairs.Count);
        Assert.IsTrue(catalogue.Pairs.Contains(pairInfo));
    }
    
}


