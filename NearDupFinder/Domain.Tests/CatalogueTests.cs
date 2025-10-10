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
    
    
    [TestMethod]
    public void DeletePairInfo_WhenPairInfoExists_ShouldDelete()
    {
        //Arrange
        PairInfo pairInfo = new PairInfo(1 ,2);
        Catalogue catalogue = new Catalogue();
        catalogue.AddPairInfo(pairInfo);
        
        //Act
        catalogue.DeletePairInfo(pairInfo);

        //Assert
        Assert.AreEqual(0, catalogue.Pairs.Count);
    }
     
    [TestMethod]
    public void CalculatePairInfoType_WhenScoreIs065_ShouldReturnPosibleDuplicado()
    {
     
        // Arrange
         
        
        // Act
        DuplicateDetector detector = new DuplicateDetector();
        string result = detector.CalculatePairInfoType(0.65);         

        // Assert
        Assert.AreEqual("POSIBLE DUPLICADO",result);;   
        
    }
    
    [TestMethod]
    public void CalculatePairInfoType_WhenScoreIs075_ShouldReturnDuplicadoSugerido()
    {
     
        // Arrange
         
        
        // Act
        DuplicateDetector detector = new DuplicateDetector();
        string result = detector.CalculatePairInfoType(0.75);         

        // Assert
        Assert.AreEqual("DUPLICADO SUGERIDO",result);;   
        
    }
    
    [TestMethod]
    public void CalculatePairInfoType_WhenScoreIs059_ShouldReturnNoDuplicado()
    {
     
        // Arrange
         
        
        // Act
        DuplicateDetector detector = new DuplicateDetector();
        string result = detector.CalculatePairInfoType(0.59);         

        // Assert
        Assert.AreEqual("NO DUPLICADO",result);;   
        
    }
  
    
    [TestMethod]

    public void CreatePairInfo_WhenAllParametersValid_ShouldCreatePairInfo()
    {
     
        // Arrange
        
            string titleA = "Celular Samsung Galaxy S21";
            string brandA = "Samsung";
            string modelA = "Galaxy S21";
            string descriptionA = "Smartphone con pantalla AMOLED y camara triple";
            string categoryA = "Celulares";
            Catalogue catalogue = new Catalogue();

            
                 Item itemA = new Item(titleA, descriptionA, catalogue, brandA, modelA, categoryA );
            
            string titleB = "Samsung Galaxy S21 celular";
            string brandB = "Samsung";
            string modelB = "Galaxy S21";
            string descriptionB = "Celular con camara triple y pantalla amoled";
            string categoryB = "Celulares";
            
                Item itemB = new Item(titleB, descriptionB, catalogue, brandB, modelB, categoryB);
        

        // Act
        PairInfo pi = catalogue.CreatePairInfo(itemA, itemB);         

        // Assert
        Assert.IsNotNull(pi);
        Assert.AreEqual(1, pi.JaccardTitle);
        Assert.AreEqual(0.714, pi.JaccardDescription, 0.001);
        Assert.AreEqual(1, pi.BrandEq);
        Assert.AreEqual(1, pi.ModelEq);
        Assert.AreEqual(0.9, pi.Score, 0.001);
        CollectionAssert.AreEqual(new List<string> {"celular", "samsung", "galaxy", "s21"}, pi.TokensTitleA);
        CollectionAssert.AreEqual(new List<string> {"samsung", "galaxy", "s21", "celular"}, pi.TokensTitleB);
        CollectionAssert.AreEqual(new List<string> {"celular", "samsung", "galaxy", "s21"}, pi.TokensTitleShared);
        CollectionAssert.AreEqual(new List<string> {"smartphone", "con", "pantalla", "amoled", "camara", "triple"}, pi.TokensDescriptionA);
        CollectionAssert.AreEqual(new List<string> {"celular", "con", "camara", "triple", "pantalla", "amoled"}, pi.TokensDescriptionB);
        CollectionAssert.AreEqual(new List<string> {"con", "pantalla", "amoled", "camara", "triple"}, pi.TokensDescriptionShared);
        Assert.AreEqual("DUPLICADO SUGERIDO",pi.Type );
        
    }
    
    
    [TestMethod]
    public void CreatePairInfo_WhenDifferentCatalogue_ShouldThrowException()
    {
        
        // Arrange
        
        
        Catalogue catalogueB = new Catalogue("catalogueTitleB", "catalogueDescriptionB");
        
            string titleA = "Celular Samsung Galaxy S21";
            string brandA = "Samsung";
            string modelA = "Galaxy S21";
            string descriptionA = "Smartphone con pantalla AMOLED y camara triple";
            string categoryA = "Celulares";
            Catalogue catalogue = new Catalogue();

            
                Item itemA = new Item(titleA, descriptionA, catalogue, brandA, modelA, categoryA );
            
            string titleB = "Samsung Galaxy S21 celular";
            string brandB = "Samsung";
            string modelB = "Galaxy S21";
            string descriptionB = "Celular con camara triple y pantalla amoled";
            string categoryB = "Celulares";
            
                Item itemB = new Item(titleB, descriptionB, catalogueB, brandB, modelB, categoryB);
        

        Exception ex = Assert.ThrowsException<ArgumentException> (() => catalogue.CreatePairInfo(itemA, itemB));

        // Assert
        Assert.AreEqual("Los items son de diferente catalogo", ex.Message);
        
    }
    
    [TestMethod]
    public void AddItem_WhenValidPairInfo_ShouldBeAddedToCatalogue()
    {
        // Arrange
         PairInfo pairInfo = new  PairInfo(1, 2);

        // Act
        Catalogue catalogue = new Catalogue();
        catalogue.AddPairInfo( pairInfo);

        // Assert
        CollectionAssert.AreEqual(new List< PairInfo>{  pairInfo }, catalogue. Pairs);
    }
    
    [TestMethod]
    public void AddPairInfo_WhenPairInfoIsNull_ShouldThrowException()
    {
        // Arrange
        PairInfo pairInfo = null;
        Catalogue catalogue = new Catalogue();


        // Act
        var ex = Assert.ThrowsException<ArgumentException>(() => catalogue.AddPairInfo(pairInfo));

        // Assert
        Assert.AreEqual("El pairInfo no puede ser nulo", ex.Message);
    }

    [TestMethod]
    public void AddPairInfo_WhenDuplicatePairInfo_ShouldThrowException()
    {
        PairInfo pairInfo = new PairInfo(1,2);
        Catalogue catalogue = new Catalogue();
        catalogue.AddPairInfo( pairInfo);

        Exception ex = Assert.ThrowsException<ArgumentException>(() => catalogue.AddPairInfo(pairInfo));
        Assert.AreEqual("El pairInfo ya fue agregado", ex.Message);
    }
    
}


