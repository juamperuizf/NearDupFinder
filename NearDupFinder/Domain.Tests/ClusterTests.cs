namespace Domain.Tests;
    
using Domain;


[TestClass]
public class ClusterTests
{
    [TestMethod]
    public void CreateCluster_WhenItemsAreValid_ShouldCreateCluster()
    {
        // Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", cat, 1, 1);
        var itemB = new Item("iPhone13 128 Gb", "Smartphone Apple iPhone 13 128Gb", cat, 1, 1);

        // Act
        var cluster = new Cluster(itemA, itemB);

        // Assert
        Assert.AreEqual(2, cluster.Members.Count);
        Assert.IsTrue(cluster.Members.Contains(itemA));
        Assert.IsTrue(cluster.Members.Contains(itemB));
    }

    [TestMethod]
    public void CreateCluster_WhenItemsFromDifferentCatalogues_ShouldThrowArgumentException()
    {
        // Arrange
        var cat1 = new Catalogue("Celulares", "Catálogo de celulares");
        var cat2 = new Catalogue("Laptops", "Catálogo de laptops");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", cat1, 1, 1);
        var itemB = new Item("Dell XPS", "Notebook", cat2, 1, 1);

        //Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => new Cluster(itemA, itemB));

        //Assert
        Assert.AreEqual("Items must belong to the same catalogue.", ex.Message);
    }

    [TestMethod]
    public void CreateCluster_ShouldSetCanonicalItem()
    {
        // Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iphone15 128 Gb", "Smartphone Apple iPhone 15 con memoria 128Gb", cat, 1, 1);
        var itemB = new Item("iPhone 15", "iPhone 15 128GB", cat, 1, 1);

        // Act
        var cluster = new Cluster(itemA, itemB);

        //Assert
        Assert.AreEqual(itemA, cluster.Canonical);
    }

    [TestMethod]
    public void Canonical_ShouldBeItemWithLongestDescription()
    {
        // Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iphone15 128 Gb", "Smartphone", cat, 1, 1);
        var itemB = new Item("iPhone 15", "iPhone 15 128GB", cat, 1, 1);

        // Act
        var cluster = new Cluster(itemA, itemB);

        //Assert
        Assert.AreEqual(itemB, cluster.Canonical);

    }

    [TestMethod]
    public void Canonical_WhenDescriptionTie_ShouldBeItemWithLongestTitle()
    {
        // Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iphone15 ", "iphone 13 128gb", cat, 1, 1);
        var itemB = new Item("iPhone 15 de 128 gb", "iPhone 13 128GB", cat, 1, 1);

        // Act
        var cluster = new Cluster(itemA, itemB);

        //Assert
        Assert.AreEqual(itemB, cluster.Canonical);
    }

    [TestMethod]
    public void Canonical_WhenDescriptionAndTitleTie_ShouldBeItemWithLowerId()
    {
        //Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 16 de 256 gb", "iPhone 16 color rojo de 256gb", cat, 1, 1);
        var itemB = new Item("iPhone 16 de 256 GB", "iphone 16 color Rojo de 256GB", cat, 1, 1);

        //Act
        var cluster = new Cluster(itemB, itemA);

        //Assert
        Assert.AreEqual(itemA, cluster.Canonical);
    }

    [TestMethod]
    public void AddMember_WhenNewItem_ShouldIncreaseMemberCount()
    {
        // Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iphone15 128 Gb", "Smartphone Apple iPhone 15 con memoria 128Gb", cat, 1, 1);
        var itemB = new Item("iPhone 15", "iPhone 15 128GB", cat, 1, 1);
        var itemC = new Item("iphone 15 ", "Apple iphone 15 rojo", cat, 1, 1);

        // Act
        var cluster = new Cluster(itemA, itemB);
        cluster.AddMember(itemC);

        //Assert
        Assert.AreEqual(3, cluster.Members.Count);
        Assert.IsTrue(cluster.Members.Contains(itemA));
        Assert.IsTrue(cluster.Members.Contains(itemB));
        Assert.IsTrue(cluster.Members.Contains(itemC));
        
    }

    [TestMethod]
    public void AddMember_WhenItemAlreadyExists_ShouldThrowException()
    {
        // Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iphone15 128 Gb", "Smartphone Apple iPhone 15 con memoria 128Gb", cat, 1, 1);
        var itemB = new Item("iPhone 15", "iPhone 15 128GB", cat, 1, 1);

        // Act
        var cluster = new Cluster(itemA, itemB);
        Exception ex = Assert.ThrowsException<ArgumentException>(() => cluster.AddMember(itemB));

        //Act
        Assert.AreEqual("Item already exists in cluster.", ex.Message);
    }
    


    [TestMethod]
    public void RemoveMember_WhenItemExists_ShouldRemoveIt()
    {
        // Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iphone15 128 Gb", "Smartphone Apple iPhone 15 con memoria 128Gb", cat, 1, 1);
        var itemB = new Item("iPhone 15", "iPhone 15 128GB", cat, 1, 1);
        var itemC = new Item("iPhone 15 rojo", "iPhone 15 con capacidad de 128GB", cat, 1, 1);

        // Act
        var cluster = new Cluster(itemA, itemB);
        cluster.AddMember(itemC);
        cluster.RemoveMember(itemB);

        //Act
        Assert.AreEqual(2, cluster.Members.Count);
        Assert.IsFalse(cluster.Members.Contains(itemB));
    }

    [TestMethod]
    public void RemoveMember_WhenItemNotInCluster_ShouldThrowException()
    {
        // Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iphone15 128 Gb", "Smartphone Apple iPhone 15 con memoria 128Gb", cat, 1, 1);
        var itemB = new Item("iPhone 15", "iPhone 15 128GB", cat, 1, 1);
        var itemC = new Item("iPhone 15 rojo", "iPhone 15 con capacidad de 128GB", cat, 1, 1);

        // Act
        var cluster = new Cluster(itemA, itemB);
        Exception ex = Assert.ThrowsException<ArgumentException>(() => cluster.RemoveMember(itemC));

        //Assert
        Assert.AreEqual("Item does not belong to the cluster.", ex.Message);
    }

    [TestMethod]
    public void RemoveMember_WhenCanonicalRemoved_ShouldRecalculateCanonical()
    {
        //Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 15", "iPhone 15 128GB", cat, 1, 1);
        var itemB = new Item("iphone15 128 Gb", "Smartphone Apple iPhone 15 con memoria 128Gb", cat, 1, 1);
        var itemC = new Item("iPhone 15 rojo", "iPhone 15 con capacidad de 128GB", cat, 1, 1);

        //Act
        var cluster = new Cluster(itemA, itemB);
        cluster.AddMember(itemC);
        cluster.RemoveMember(itemB);

        //Assert
        Assert.AreEqual(itemC, cluster.Canonical);
    }


    [TestMethod]
    public void UpdateCanonicalFromItem_WhenCanonicalFieldsAreAlreadyFilled_ShouldNotChangeAnyField()
    {
        // Arrange
        var catalogue = new Catalogue();
        var canonical = new Item("Titulo Canonico", "Descripcion Canonica", catalogue, 1, 1, "BrandX", "ModelX",
            "CategoryX");
        var item1 = new Item("Titulo", "Descripcion", catalogue, 1, 1, "BrandY", "ModelY", "CategoryY");
        var cluster = new Cluster(canonical, item1);
        
        string originalTitle = cluster.Canonical.Title;
        string originalDescription = cluster.Canonical.Description;
        string originalBrand = cluster.Canonical.Brand;
        string originalModel = cluster.Canonical.Model;
        string originalCategory = cluster.Canonical.Category;

        // Act
        var newItem = new Item("Otro Titulo", "Otra Descripcion", catalogue, 1, 1, "BrandZ", "ModelZ", "CategoryZ");
        cluster.AddMember(newItem);

        // Assert
        Assert.AreEqual(originalTitle, cluster.Canonical.Title);
        Assert.AreEqual(originalDescription, cluster.Canonical.Description);
        Assert.AreEqual(originalBrand, cluster.Canonical.Brand);
        Assert.AreEqual(originalModel, cluster.Canonical.Model);
        Assert.AreEqual(originalCategory, cluster.Canonical.Category);
    }

    [TestMethod]
    public void ClusterStock_ShouldGiveRightAmount()
    {
        // Arrange
        var catalogue = new Catalogue();
        var canonical = new Item("Titulo Canonico", "Descripcion Canonica", catalogue, 1, 1, "BrandX", "ModelX",
            "CategoryX");
        var item1 = new Item("Titulo", "Descripcion", catalogue, 1, 1, "BrandY", "ModelY", "CategoryY");
        var cluster = new Cluster(canonical, item1);

        // Act
        var newItem = new Item("Otro Titulo", "Otra Descripcion", catalogue, 1, 1, "BrandZ", "ModelZ", "CategoryZ");
        cluster.AddMember(newItem);

        // Assert 
        Assert.AreEqual(cluster.Stock, 3);
    }

    [TestMethod]
    public void ClusterStock_ShouldGive0()
    {
        // Arrange
        var catalogue = new Catalogue();


        // Act
        var canonical = new Item("Titulo Canonico", "Descripcion Canonica", catalogue, 1, 0, "BrandX", "ModelX",
            "CategoryX");
        var item1 = new Item("Titulo", "Descripcion", catalogue, 1, 0, "BrandY", "ModelY", "CategoryY");
        var cluster = new Cluster(canonical, item1);

        // Assert 
        Assert.AreEqual(cluster.Stock, 0);
    }

    [TestMethod]
    public void ReserveItem_ShouldSubtractFromStock()
    {
        // Arrange 
        var catalogue = new Catalogue();

        var canonical = new Item("Titulo Canonico", "Descripcion Canonica", catalogue, 1.0, 0, "BrandX", "ModelX",
            "CategoryX");
        var item1 = new Item("Titulo", "Descripcion", catalogue, 1.0, 4, "BrandY", "ModelY", "CategoryY");
        var cluster = new Cluster(canonical, item1);

        //Act
        cluster.ReserveItem(canonical.Id, 1);

        // Assert
        Assert.AreEqual(3, cluster.Stock);
    }

    [TestMethod]
    public void ReserveItem_WhenOneItemHasLessStock_ShouldReserveThatItemFirst()
    {
        // Arrange 
        var catalogue = new Catalogue();
        
        var canonical = new Item("Titulo Canonico", "Descripcion Canonica", catalogue, 1.0, 8, "BrandX", "ModelX", "CategoryX");
        var item1 = new Item("Titulo", "Descripcion", catalogue, 1.0, 4 , "BrandY", "ModelY", "CategoryY");
        var cluster = new Cluster(canonical, item1);
    
        //Act
        cluster.ReserveItem(canonical.Id, 8);
    
        // Assert
        Assert.AreEqual(4, cluster.Stock);
        Assert.AreEqual(0, item1.Stock);
        Assert.AreEqual(4, canonical.Stock);
    }

    [TestMethod]
    public void ClusterEntry_GetAndSet_ShouldWorkCorrectly()
    {
        // Arrange
        var cluster = new Cluster();
        var newEntry = new AuditLogEntry { Details = "Test details" };

        // Act
        var defaultEntry = cluster.Entry;  
        cluster.Entry = newEntry;          

        // Assert
        Assert.IsNotNull(defaultEntry);                 
        Assert.AreEqual("Test details", cluster.Entry.Details); 
    }

    [TestMethod]
    public void ClusterItemsProperty_GetAndSet_ShouldWorkCorrectly()
    {
        // Arrange
        var cluster = new Cluster();

        // Act 
        var initialList = cluster.ClusterItems;

        var newList = new List<ClusterItem>
        {
            new ClusterItem { ItemId = 1 },
            new ClusterItem { ItemId = 2 }
        };
        cluster.ClusterItems = newList;

        // Assert
        Assert.IsNotNull(initialList);
        Assert.AreEqual(0, initialList.Count);   

        Assert.AreSame(newList, cluster.ClusterItems);  
        Assert.AreEqual(2, cluster.ClusterItems.Count);
    }

    [TestMethod]
    public void CatalogueIdProperty_GetAndSet_ShouldWorkCorrectly()
    {
        // Arrange
        var cluster = new Cluster();

        // Act
        cluster.CatalogueId = 42;

        // Assert 
        Assert.AreEqual(42, cluster.CatalogueId);

        // Act
        cluster.CatalogueId = null;

        // Assert 
        Assert.IsNull(cluster.CatalogueId);
    }

    [TestMethod]
    public void IdProperty_GetAndSet_ShouldWorkCorrectly()
    {
        // Arrange
        var cluster = new Cluster();

        // Act
        int defaultId = cluster.Id;   
        cluster.Id = 42;              
        // Assert
        Assert.AreEqual(0, defaultId);    
        Assert.AreEqual(42, cluster.Id);
    }

    [TestMethod]
    public void MergeWith_TransfersItemsAndResetsOtherCluster()
    {
        // Arrange
        var catalogue = new Catalogue();
        
        var canonical = new Item("Titulo Canonico 1 ", "Descripcion Canonica", catalogue, 1.0, 8, "BrandX", "ModelX", "CategoryX");
        var item1 = new Item("Titulo", "Descripcion", catalogue, 1.0, 4 , "BrandY", "ModelY", "CategoryY");
        var cluster1 = new Cluster(canonical, item1);
        var canonical2 = new Item("Titulo Canonico 2", "Descripcion Canonica", catalogue, 1.0, 8, "BrandX", "ModelX", "CategoryX");
        var item2 = new Item("Titulo", "Descripcion", catalogue, 1.0, 4 , "BrandY", "ModelY", "CategoryY");
        var cluster2 = new Cluster(canonical2, item2);

        // Act
        cluster1.MergeWith(cluster2);

        // Assert
        CollectionAssert.IsSubsetOf(cluster2.ClusterItems.Select(ci => ci.Item).ToList(), cluster1.ClusterItems.Select(ci => ci.Item).ToList());
        
        Assert.AreEqual(0, cluster2.ClusterItems.Count);
        Assert.IsNull(cluster2.Canonical);
        Assert.IsNull(cluster2.CanonicalItemId);
        
        Assert.IsNotNull(cluster1.Canonical);
        Assert.IsTrue(cluster1.ClusterItems.Contains(cluster1.ClusterItems.First(ci => ci.Item == cluster1.Canonical)));
    }
    
    [TestMethod]
    public void ClearCluster_RemovesAllMembersAndResetsCanonical()
    {
        // Arrange: Crear items
        var catalogue = new Catalogue();
        var itemA = new Item("Titulo Canonico 1 ", "Descripcion Canonica", catalogue, 1.0, 8, "BrandX", "ModelX", "CategoryX");
        var itemB = new Item("Titulo", "Descripcion", catalogue, 1.0, 4 , "BrandY", "ModelY", "CategoryY");
        var cluster = new Cluster(itemA, itemB);

        Assert.AreEqual(2, cluster.ClusterItems.Count);
        Assert.IsNotNull(cluster.Canonical);

        // Act
        cluster.ClearCluster();

        // Assert
        Assert.AreEqual(0, cluster.ClusterItems.Count);
        Assert.IsNull(cluster.Canonical);
        Assert.IsNull(cluster.CanonicalItemId);
    }
    
    [TestMethod]
    public void GetAllNonCanonicals_ReturnsAllExceptCanonical()
    {
        // Arrange
        var catalogue = new Catalogue();
        var item1 = new Item("Item 1", "Desc 1 canonic", catalogue, 10, 5);
        var item2 = new Item("Item 2", "Desc 2", catalogue, 20, 3);
        var item3 = new Item("Item 3", "Desc 3", catalogue, 15, 8);
        item1.Id = 1;
        item2.Id = 2;
        item3.Id = 3;
        var cluster = new Cluster(item1, item2); 
        cluster.AddMember(item3);

        // Act
        var nonCanonicals = cluster.GetAllNonCanonicals();

        // Assert
        Assert.AreEqual(2, nonCanonicals.Count);
        CollectionAssert.DoesNotContain(nonCanonicals, cluster.Canonical);
        CollectionAssert.Contains(nonCanonicals, item2);
        CollectionAssert.Contains(nonCanonicals, item3);
    }
    
}


