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
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", cat);
        var itemB = new Item("iPhone13 128 Gb", "Smartphone Apple iPhone 13 128Gb", cat);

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
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", cat1);
        var itemB = new Item("Dell XPS", "Notebook", cat2);
        
        //Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => new Cluster(itemA, itemB));
        
        //Assert
        Assert.AreEqual("Los ítems deben pertenecer al mismo catálogo", ex.Message);
    }

    [TestMethod]
    public void CreateCluster_ShouldSetCanonicalItem()
    {
        // Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iphone15 128 Gb", "Smartphone Apple iPhone 15 con memoria 128Gb", cat);
        var itemB = new Item("iPhone 15", "iPhone 15 128GB", cat);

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
        var itemA = new Item("iphone15 128 Gb", "Smartphone", cat);
        var itemB = new Item("iPhone 15", "iPhone 15 128GB", cat);
        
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
        var itemA = new Item("iphone15 ", "iphone 13 128gb", cat);
        var itemB = new Item("iPhone 15 de 128 gb", "iPhone 13 128GB", cat);
        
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
        var itemA = new Item("iPhone 16 de 256 gb", "iPhone 16 color rojo de 256gb", cat);
        var itemB = new Item("iPhone 16 de 256 GB", "iphone 16 color Rojo de 256GB", cat);
        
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
        var itemA = new Item("iphone15 128 Gb", "Smartphone Apple iPhone 15 con memoria 128Gb", cat);
        var itemB = new Item("iPhone 15", "iPhone 15 128GB", cat);
        var itemC = new Item("iphone 15 ", "Apple iphone 15 rojo", cat);
        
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
        var itemA = new Item("iphone15 128 Gb", "Smartphone Apple iPhone 15 con memoria 128Gb", cat);
        var itemB = new Item("iPhone 15", "iPhone 15 128GB", cat);
        
        // Act
        var cluster = new Cluster(itemA, itemB);
        Exception ex = Assert.ThrowsException<ArgumentException>(() =>cluster.AddMember(itemB));
        
        //Act
        Assert.AreEqual("El item seleccionado ya pertenece al cluster", ex.Message);
    }

    [TestMethod]
    public void AddMember_WhenNewItem_ShouldRecalculateCanonical()
    {
        // Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iphone15 128 Gb", "Smartphone Apple iPhone 15 con memoria 128Gb", cat);
        var itemB = new Item("iPhone 15", "iPhone 15 128GB", cat);
        var itemC = new Item("iphone 15 ", "Apple iphone 15 rojo lindo sin uso y con bueena garantía de dos años", cat);
        
        // Act
        var cluster = new Cluster(itemA, itemB);
        cluster.AddMember(itemC);
        
        //Assert
        Assert.AreEqual(itemC, cluster.Canonical);
    }
    
    [TestMethod]
    public void AddMember_WhenItemFromDifferentCatalogue_ShouldThrowException ()
    {
        // Arrange
        var cat1 = new Catalogue("Celulares", "Catálogo de celulares");
        var cat2 = new Catalogue("Celulares usados", "Catálogo de celulares usados");
        var itemA = new Item("iphone15 128 Gb", "Smartphone Apple iPhone 15 con memoria 128Gb", cat1);
        var itemB = new Item("iPhone 15", "iPhone 15 128GB", cat1);
        var itemC = new Item("iphone 15 ", "Apple iphone 15 rojo lindo sin uso y con bueena garantía de dos años", cat2);
        
        // Act
        var cluster = new Cluster(itemA, itemB);
        Exception ex = Assert.ThrowsException<ArgumentException>(() =>cluster.AddMember(itemC));
        
        //Act
        Assert.AreEqual("El item seleccionado no pertenece al catálogo", ex.Message);
    }

    [TestMethod]
    public void RemoveMember_WhenItemExists_ShouldRemoveIt()
    {
        // Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iphone15 128 Gb", "Smartphone Apple iPhone 15 con memoria 128Gb", cat);
        var itemB = new Item("iPhone 15", "iPhone 15 128GB", cat);
        var itemC = new Item("iPhone 15 rojo", "iPhone 15 con capacidad de 128GB", cat);
        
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
        var itemA = new Item("iphone15 128 Gb", "Smartphone Apple iPhone 15 con memoria 128Gb", cat);
        var itemB = new Item("iPhone 15", "iPhone 15 128GB", cat);
        var itemC = new Item("iPhone 15 rojo", "iPhone 15 con capacidad de 128GB", cat);
        
        // Act
        var cluster = new Cluster(itemA, itemB);
        Exception ex = Assert.ThrowsException<ArgumentException>(() =>cluster.RemoveMember(itemC));
        
        //Assert
        Assert.AreEqual("El item seleccionado no pertenece al cluster",  ex.Message);
    }

    [TestMethod]
    public void RemoveMember_WhenCanonicalRemoved_ShouldRecalculateCanonical()
    {
        //Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 15", "iPhone 15 128GB", cat);
        var itemB = new Item("iphone15 128 Gb", "Smartphone Apple iPhone 15 con memoria 128Gb", cat);
        var itemC = new Item("iPhone 15 rojo", "iPhone 15 con capacidad de 128GB", cat);
        
        //Act
        var cluster = new Cluster(itemA, itemB);
        cluster.AddMember(itemC);
        cluster.RemoveMember(itemB);
        
        //Assert
        Assert.AreEqual(itemC, cluster.Canonical);
    }
    
    [TestMethod]
    public void UpdateCanonicalFromItem_WhenCanonicalFieldsEmpty_ShouldCopyAllFieldsFromItem()
    {
        // Arrange
        var catalogue = new Catalogue();
        var canonical = new Item("titulo canonico", "descripcion canonica", catalogue, null, null, null );
        var item1 = new Item("titulo", "descripcion", catalogue, null, null, null );
        var item2 = new Item("Titulo", "Descripcion", catalogue, "BrandX", "ModelY", "Category");

        var cluster = new Cluster(canonical,item1);
        
        // Act
        cluster.AddMember(item2);
        
        // Assert
        Assert.AreEqual("titulo canonico", cluster.Canonical.Title);
        Assert.AreEqual("descripcion canonica", cluster.Canonical.Description);
        Assert.AreEqual("BrandX", cluster.Canonical.Brand);
        Assert.AreEqual("ModelY", cluster.Canonical.Model);
        Assert.AreEqual("Category", cluster.Canonical.Category);
    }
    
    [TestMethod]
    public void UpdateCanonicalFromItem_WhenCanonicalFieldsAreAlreadyFilled_ShouldNotChangeAnyField()
    {
        // Arrange
        var catalogue = new Catalogue();
        var canonical = new Item("Titulo Canonico", "Descripcion Canonica", catalogue, "BrandX", "ModelX", "CategoryX");
        var item1 = new Item("Titulo", "Descripcion", catalogue, "BrandY", "ModelY", "CategoryY");
        var cluster = new Cluster(canonical, item1);

        // Guardamos valores originales
        string originalTitle = cluster.Canonical.Title;
        string originalDescription = cluster.Canonical.Description;
        string originalBrand = cluster.Canonical.Brand;
        string originalModel = cluster.Canonical.Model;
        string originalCategory = cluster.Canonical.Category;

        // Act
        var newItem = new Item("Otro Titulo", "Otra Descripcion", catalogue, "BrandZ", "ModelZ", "CategoryZ");
        cluster.AddMember(newItem);

        // Assert - nada debería haber cambiado
        Assert.AreEqual(originalTitle, cluster.Canonical.Title);
        Assert.AreEqual(originalDescription, cluster.Canonical.Description);
        Assert.AreEqual(originalBrand, cluster.Canonical.Brand);
        Assert.AreEqual(originalModel, cluster.Canonical.Model);
        Assert.AreEqual(originalCategory, cluster.Canonical.Category);
    }
    
    [TestMethod]
    public void Constructor_WhenCanonicalHasEmptyFields_ShouldBeNourishedByOtherItems()
    {
        // Arrange
        var canonical = new Item
        {
            Title = "Phone big ancho alto",
            Description = "A smartphone",
            Brand = "",                    
            Model = "model",                   
            Category = "Electronics"
        };

        var other = new Item
        {
            Title = "Phone",
            Description = "A smartphone",
            Brand = "SuperLongBrandName",  
            Model = "",
            Category = ""
        };
        
        // Act
        var cluster = new Cluster(canonical, other); 

        // Assert
        Assert.AreEqual("SuperLongBrandName", cluster.Canonical.Brand);
        Assert.AreEqual("model", cluster.Canonical.Model);
        Assert.AreEqual("Electronics", cluster.Canonical.Category);
    }

}

