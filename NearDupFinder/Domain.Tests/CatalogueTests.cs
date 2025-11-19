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
        Assert.AreEqual("Title cant be empty.", ex.Message);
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
        Assert.AreEqual("Title cant have more than 120 characters.",ex.Message);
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
        Assert.AreEqual("Description cant have more than 400 characters.",ex.Message);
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
        var i1 = new Item("iPhone 13", "desc", cat, 1, 1);
        var i2 = new Item("iPhone 13 128Gb", "desc2", cat, 1, 1);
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
        var i1 = new Item("A", "desc", cat, 1, 1);
        var i2 = new Item("B", "desc", cat, 1, 1);
        var cluster = new Cluster(i1, i2);
        cat.AddCluster(cluster);
        
        //Act
        cat.DeleteCluster(cluster);

        //Assert
        Assert.AreEqual(0, cat.Clusters.Count);
    }
    
    [TestMethod]
    public void RemoveCluster_WhenClusterNotInCatalogue_ShouldThrow()
    {
        //Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var i1 = new Item("A", "desc", cat, 1, 1);
        var i2 = new Item("B", "desc", cat, 1, 1);
        
        //Act
        var cluster = new Cluster(i1, i2);
        var ex = Assert.ThrowsException<InvalidOperationException>(() => cat.DeleteCluster(cluster));

        //Assert
        Assert.AreEqual("Cant eliminate cluster, it does not exist.", ex.Message);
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
        Item item = new Item("iPhone 13", "desc", cat, 1, 1);
        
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
        Item item = new Item("A", "desc", cat, 1, 1);
        cat.AddItem(item);
        
        //Act
        cat.DeleteItem(item.Id);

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
    public void CalculatePairInfoType_WhenScoreIs065_ShouldReturnPosibleDuplicate()
    {
     
        // Arrange
         
        
        // Act
        DuplicateDetector detector = new DuplicateDetector();
        string result = detector.GetPairType(0.65);         

        // Assert
        Assert.AreEqual("POSIBLE DUPLICATE",result);  
        
    }
    
    [TestMethod]
    public void CalculatePairInfoType_WhenScoreIs075_ShouldReturnDuplicateSuggested()
    {
     
        // Arrange
         
        
        // Act
        DuplicateDetector detector = new DuplicateDetector();
        string result = detector.GetPairType(0.75);         

        // Assert
        Assert.AreEqual("DUPLICATE SUGGESTED",result);   
        
    }
    
    [TestMethod]
    public void CalculatePairInfoType_WhenScoreIs059_ShouldReturnNoDuplicate()
    {
     
        // Arrange
         
        
        // Act
        DuplicateDetector detector = new DuplicateDetector();
        string result = detector.GetPairType(0.59);         

        // Assert
        Assert.AreEqual("NO DUPLICATE",result);   
        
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
            int priceA = 1;
            int stockA = 1;

            
                 Item itemA = new Item(titleA, descriptionA, catalogue, priceA, stockA, brandA, modelA, categoryA );
                 
            
            string titleB = "Samsung Galaxy S21 celular";
            string brandB = "Samsung";
            string modelB = "Galaxy S21";
            string descriptionB = "Celular con camara triple y pantalla amoled";
            string categoryB = "Celulares";
            int priceB = 1;
            int stockB = 1;
            
                Item itemB = new Item(titleB, descriptionB, catalogue, priceB, stockB, brandB, modelB, categoryB);
        

        // Act
        PairInfo pi = catalogue.CreatePairInfoForTests(itemA, itemB);
        

        // Assert
        Assert.IsNotNull(pi);
        Assert.AreEqual(1, pi.JaccardTitle);
        Assert.AreEqual(0.6666, pi.JaccardDescription, 0.001);
        Assert.AreEqual(1, pi.BrandSimilarity);
        Assert.AreEqual(1, pi.ModelSimilarity);
        Assert.AreEqual(0.88333, pi.Score, 0.001);
        CollectionAssert.AreEquivalent(new List<string> {"celul", "samsung", "galaxy", "s21"}, pi.TokensTitleA);
        CollectionAssert.AreEquivalent(new List<string> {"samsung", "galaxy", "s21", "celul"}, pi.TokensTitleB);
        CollectionAssert.AreEquivalent(new List<string> {"celul", "samsung", "galaxy", "s21"}, pi.TokensTitleShared);
        CollectionAssert.AreEquivalent(new List<string> {"smartphon", "pantall", "amol", "cam", "tripl"}, pi.TokensDescriptionA);
        CollectionAssert.AreEquivalent(new List<string> {"celul", "cam", "tripl", "pantall", "amol"}, pi.TokensDescriptionB);
        CollectionAssert.AreEquivalent(new List<string> {"amol", "cam", "tripl", "pantall"}, pi.TokensDescriptionShared);
        Assert.AreEqual("DUPLICATE SUGGESTED",pi.Type );
        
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
            int priceA = 1;
            int stockA = 1;

            
                Item itemA = new Item(titleA, descriptionA, catalogue, priceA, stockA, brandA, modelA, categoryA );
            
            string titleB = "Samsung Galaxy S21 celular";
            string brandB = "Samsung";
            string modelB = "Galaxy S21";
            string descriptionB = "Celular con camara triple y pantalla amoled";
            string categoryB = "Celulares";
            int priceB = 1;
            int stockB = 1;
            
                Item itemB = new Item(titleB, descriptionB, catalogueB, priceB, stockB, brandB, modelB, categoryB);
        

        Exception ex = Assert.ThrowsException<ArgumentException> (() => catalogue.CreatePairInfoForTests(itemA, itemB));

        // Assert
        Assert.AreEqual("Items need to belong to the same catalogue.", ex.Message);
        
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
    public void AddPairInfo_WhenDuplicatePairInfo_ShouldThrowException()
    {
        PairInfo pairInfo = new PairInfo(1,2);
        Catalogue catalogue = new Catalogue();
        catalogue.AddPairInfo( pairInfo);

        Exception ex = Assert.ThrowsException<ArgumentException>(() => catalogue.AddPairInfo(pairInfo));
        Assert.AreEqual("Pair already exists in catalogue.", ex.Message);
    }
    
    [TestMethod]
    public void AddItem_WhenDuplicateItem_ShouldThrowException()
    {
        Catalogue catalogue = new Catalogue();
        Item item = new Item("titulo", "desc", catalogue, 1, 1);
        catalogue.AddItem(item);

        Exception ex = Assert.ThrowsException<ArgumentException>(() => catalogue.AddItem(item));
        Assert.AreEqual("Item already exists in catalogue.", ex.Message);
    }
    
    
    [TestMethod]
    public void SearchItem_WhenItemExists_ShouldReturnItem()
    {
            
        Catalogue catalogue = new Catalogue();
        Item item = new Item("titulo", "desc", catalogue,1 ,1);
        catalogue.AddItem(item);

        Item? result = catalogue.SearchItem(item.Id);

        Assert.AreEqual(item, result);
    }

    [TestMethod]
    public void SearchItem_WhenItemDoesNotExist_ShouldReturnNull()
    {
            
        Catalogue catalogue = new Catalogue();
        Item item = new Item("titulo", "desc", catalogue ,1 ,1);
        catalogue.AddItem(item);
        Item? result = catalogue.SearchItem( 99999);
            
        Assert.IsNull(result);
    }
        
    [TestMethod]
    public void SearchItem_WhenListIsEmpty_ShouldReturnNull()
    {
        Catalogue catalogue = new Catalogue();
        Item? result = catalogue.SearchItem(1);
        Assert.IsNull(result);
    }
    
    [TestMethod]
    public void DeleteItem_WhenItemExists_ShouldDeleteItem()
    {
        Catalogue catalogue = new Catalogue();
        Item item1 = new Item("t1", "d1", catalogue, 1, 1);
        item1.Id = 1;
        Item item2 = new Item("t2", "d2", catalogue,1 ,1 );
        item1.Id = 2;

        catalogue.AddItem(item1);
        catalogue.AddItem(item2);

        catalogue.DeleteItem(item1.Id);

        bool itemIsPresent = catalogue.Items.Any(item => item.Id == item1.Id); 
        
        Assert.IsFalse(itemIsPresent);
        
        Assert.AreEqual(1, catalogue.Items.Count);
    }
        
    [TestMethod]
    public void DeleteItem_WhenItemDoesNotExist_ShouldThrowException()
    {
        // Arrange

        Catalogue catalogue = new Catalogue();
        Item i1 = new Item("titulo", "desc", catalogue,1, 1);
        Item i2 = new Item("titulo", "desc", catalogue, 1, 1);
        Item i3 = new Item("titulo", "desc", catalogue, 1, 1);

        catalogue.AddItem(i1);
        catalogue.AddItem(i2);
        catalogue.AddItem(i3);

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => catalogue.DeleteItem(4));

        // Assert
        Assert.AreEqual("No item exist with the specified ID.", ex.Message);
    }

     [TestMethod]
        public void CreateItem_WhenValidParameters_ShouldAddItemToCatalogue()
        {
            // Arrange
            Catalogue catalogue = new Catalogue();
            string title = "Titulo";
            string description = "Descripcion";
            int price = 1;
            int stock = 1;

            //Act
            Item createdItem = catalogue.CreateItem(title, description, catalogue, price, stock);
            
            //Arrange
            Assert.IsNotNull(createdItem);
            
            Assert.AreEqual(title, createdItem.Title);
            Assert.AreEqual(description, createdItem.Description);
            
            CollectionAssert.Contains(catalogue.Items, createdItem);
        }

        [TestMethod]
        public void EditItem_WhenItemExists_ShouldUpdateFields()
        {
            
            // Arrange
            Catalogue catalogue = new Catalogue();
            Item item = new Item("TituloOriginal", "DescripcionOriginal", catalogue, 1, 1, "brand");
            catalogue.AddItem(item);

            string newTitle = "TituloEditado";
            string newDescription = "DescripcionEditada";

            // Act
            Item editedItem = catalogue.EditItem( item.Id, newTitle, newDescription, catalogue, 1, 1);

            // Assert
            Assert.AreEqual(newTitle, editedItem.Title);
            Assert.AreEqual(newDescription, editedItem.Description);
            
            Assert.AreEqual(newTitle, catalogue.SearchItem(item.Id)?.Title);
            Assert.AreEqual(newDescription, catalogue.SearchItem( item.Id)?.Description);
            Assert.AreEqual(null, catalogue.SearchItem( item.Id)?.Brand);
        }
        
        [TestMethod]
        public void MergeCluster_ShouldMoveAllMembersFromClusterAtoClusterB()
        {
            // Arrange
            Catalogue catalogue = new Catalogue();
            var item1 = new Item("Item1", "Desc1", catalogue,1 ,1);
            var item2 = new Item("Item2", "Desc2", catalogue,1 ,1);
            var item3 = new Item("Item3", "Desc3", catalogue,1 ,1);
            var item4 = new Item("Item4","Desc4", catalogue,1 ,1 );
            
            var clusterA = new Cluster(item1,item2);
            var clusterB = new Cluster(item3,item4);

            // Act
            catalogue.MergeCluster(clusterA, clusterB);

            // Assert
            CollectionAssert.Contains(clusterA.Members, item1);
            CollectionAssert.Contains(clusterA.Members, item3);
            Assert.AreEqual(4, clusterA.Members.Count);
        }
        [TestMethod]
        public void FindCluster_WhenItemInCluster_ShouldReturnCluster()
        {
            // Arrange
            Catalogue catalogue = new Catalogue();
            var item1 = new Item("Item1", "Desc1", catalogue,1 ,1);
            var item2 = new Item("Item2", "Desc2", catalogue,1 ,1);
            var cluster = new Cluster(item1,item2);
            
            catalogue.AddCluster(cluster);
            
            // Act
            Cluster? result = catalogue.FindCluster(item1);

            // Assert
            Assert.AreEqual(result, cluster);
        }
        [TestMethod]
        public void FindCluster_WhenItemNotInAnyCluster_ShouldReturnNull()
        {
            // Arrange
            Catalogue catalogue = new Catalogue();
            var item1 = new Item("Item1", "Desc1", catalogue,1 ,1 );
            item1.Id = 1;
            var item2 = new Item("Item2", "Desc2", catalogue,1 ,1);
            item2.Id = 2;
            var cluster = new Cluster(item1,item2);
            
            catalogue.AddCluster(cluster);

            var newItem = new Item("NewItem", "DescNew", catalogue,1 ,1);
            newItem.Id = 3;

            // Act
            Cluster? result = catalogue.FindCluster(newItem);

            // Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void RemoveItemFromCluster_WhenItemExists_ShouldRemoveItemButKeepCluster()
        {
            // Arrange
            Catalogue catalogue = new Catalogue();
            var item1 = new Item("Item1", "Desc1", catalogue,1 ,1);
            var item2 = new Item("Item2", "Desc2", catalogue,1 ,1);
            var item3 = new Item("Item3", "Desc3", catalogue,1 ,1);

            item1.Id = 1;
            item2.Id = 2;
            item3.Id = 3;
            
            var cluster = new Cluster(item1,item2);
            cluster.AddMember(item3);
            catalogue.AddCluster(cluster);

            // Act
            catalogue.RemoveItemFromCluster(item1);

            // Assert
            CollectionAssert.DoesNotContain(cluster.Members, item1);
            CollectionAssert.Contains(cluster.Members, item2);
            CollectionAssert.Contains(cluster.Members, item3);

            Assert.AreEqual(2, cluster.Members.Count);
        }
        
        [TestMethod]
        public void RemoveItemFromCluster_WhenClusterHasOneMember_ShouldRemoveCluster()
        {
            // Arrange
            Catalogue catalogue = new Catalogue();
            var item1 = new Item("Item1", "Desc", catalogue,1 ,1);
            var item2 =  new Item("Item2", "Desc2", catalogue,1 ,1);
            
            var cluster = new Cluster(item1, item2);
            catalogue.AddCluster(cluster);

            // Act
            catalogue.RemoveItemFromCluster(item2);

            // Assert
            Assert.AreEqual(0, catalogue.Clusters.Count);
        }

        [TestMethod]
        public void UpdateCanonical_WhenClusterMerge_ShouldUpdateCanonicalWithLongestValues()
        {
            // Arrange
            var catalogue = new Catalogue();

            var itemCanonical = new Item("Titulo Larguisimo y geraned faeaef", "Descripcion muy larga y grand faea", catalogue,1 ,1, null, null, null);
            var itemWithBrand = new Item("A", "A", catalogue,1 ,1, null, null, "CategoriaQueNutre");
            var itemWithLongerBrand = new Item("B", "B", catalogue,1 ,1, "BrandQueNutre", null, null);
            
            itemCanonical.Id = 1;
            itemWithBrand.Id = 2;
            itemWithLongerBrand.Id = 3;

            var itemWithModel = new Item("C", "C", catalogue,1 ,1, null, null, null);
            var itemWithLongerModel = new Item("D", "Dos", catalogue,1 ,1, "BrandCorta", "ModeloQueNutre", null);
            itemWithModel.Id = 4;
            itemWithLongerModel.Id = 5;
            
            var clusterA = new Cluster(itemCanonical, itemWithBrand);
            clusterA.AddMember(itemWithModel);
            
            var clusterB = new Cluster(itemWithLongerBrand, itemWithLongerModel);

            // Act
            catalogue.MergeCluster(clusterA, clusterB);
            clusterA.UpdateCanonicalAttributes();

            // Assert
            Assert.AreEqual(itemCanonical, clusterA.Canonical);
            Assert.AreEqual("BrandQueNutre", clusterA.Canonical.Brand);
            Assert.AreEqual("ModeloQueNutre", clusterA.Canonical.Model);
            Assert.AreEqual("CategoriaQueNutre", clusterA.Canonical.Category);
        }

        [TestMethod]
        public void DeleteItemFromPairInfoList_WhenItemIsInPairs_ShouldRemoveThosePairs()
        {
            // Arrange
            var catalogue = new Catalogue("title", "descripcion");

            var item1 = new Item("Title1", "Description1", catalogue, 1, 1, "BrandX1", "ModelY1", "CategoryZ1");
            var item2 = new Item("Title2", "Description2", catalogue, 1, 1, "BrandX2", "ModelY2", "CategoryZ2");
            var item3 = new Item("Title3", "Description3 Canonico", catalogue, 1, 1, "BrandX3", "ModelY3",
                "CategoryZ3");
            var item4 = new Item("Title4", "Description4", catalogue, 1, 1, "BrandX4", "ModelY4", "CategoryZ4");
            var item5 = new Item("Title5", "Description5 Canonico", catalogue, 1, 1, "BrandX5", "ModelY5",
                "CategoryZ5");

            item1.Id = 1;
            item2.Id = 2;
            item3.Id = 3;
            item4.Id = 4;
            item5.Id = 5;
            
        catalogue.Items.Add(item1);
            catalogue.Items.Add(item2);
            catalogue.Items.Add(item3);
            catalogue.Items.Add(item4);
            catalogue.Items.Add(item5);
            var pair1 = catalogue.CreatePairInfoForTests(item1, item2);
            var pair2 = catalogue.CreatePairInfoForTests(item3, item1);
            var pair3 = catalogue.CreatePairInfoForTests(item4, item5);

            catalogue.AddPairInfo(pair1);
            catalogue.AddPairInfo(pair2);
            catalogue.AddPairInfo(pair3);
            
            // Act
            catalogue.DeleteItemFromPairInfoList(item1);

            // Assert
            Assert.AreEqual(1, catalogue.Pairs.Count);
            Assert.IsFalse(catalogue.Pairs.Any(p => p.IdA == 1 || p.IdB == 1));
            Assert.IsTrue(catalogue.Pairs.Contains(pair3));
        }
        
        
        
        
        [TestMethod]
        public void DetectPossibleDuplicates_WhenNewItemAdded_ShouldCreateAtLeastOnePair()
        {
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");

            var itemA = new Item("iPhone 13", "Smartphone Apple con 128GB", catalogue,1 ,1, "Apple", "13", "Celulares");
            var itemB = new Item("iPhone 13 128Gb", "iPhone 13 con memoria de 128 gigas", catalogue,1 ,1, "Apple", "13", "Celulares");
            itemA.Id = 1;
            itemB.Id = 2;
            
            catalogue.AddItem(itemA);
            catalogue.AddItem(itemB);

            var newItem = new Item(
                "iPhone 13 con 128GB",
                "Smartphone Apple iPhone 13 con memoria 128GB",
                catalogue, 1 ,1,"Apple", "13", "Celulares"
            );
            newItem.Id = 3;
            catalogue.DetectPossibleDuplicates(newItem);

            Assert.IsTrue(catalogue.Pairs.Count > 0);
        }
        
        [TestMethod]
        public void DetectPossibleDuplicates_ShouldOnlyKeepPairsWithScoreAtLeastPointSix()
        {
            // Arrange
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");

            var a = new Item("iPhone 13", "Smartphone Apple con 128GB", catalogue,1 ,1, "Apple", "13", "Celulares");
            var b = new Item("iPhone 13 128Gb", "iPhone 13 con memoria de 128 gigas", catalogue,1 ,1, "Apple", "13", "Celulares");
            catalogue.AddItem(a);
            catalogue.AddItem(b);

            var c = catalogue.CreateItem(
                "iPhone 13 con 128GB",
                "Smartphone Apple iPhone 13 con memoria 128GB",
                catalogue,1 ,1, "Apple", "13", "Celulares"
            );

            // Assert
            Assert.IsTrue(catalogue.Pairs.All(p => p.Score >= 0.6), "Se generó algún par con score < 0.6.");
        }

        [TestMethod]
        public void DetectPossibleDuplicates_ShouldIncludePairWithNewItemAndExistingSimilar()
        {
            // Arrange
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");

            var a = new Item("iPhone 13", "Smartphone Apple con 128GB", catalogue,1 ,1, "Apple", "13", "Celulares");
            var b = new Item("iPhone 13 128Gb", "iPhone 13 con memoria de 128 gigas", catalogue,1 ,1, "Apple", "13", "Celulares");
            a.Id = 1;
            b.Id = 2;
            catalogue.AddItem(a);
            catalogue.AddItem(b);

            var c = new Item(
                "iPhone 13 con 128GB",
                "Smartphone Apple iPhone 13 con memoria 128GB",
                catalogue,1 ,1 , "Apple", "13", "Celulares"
            );
            c.Id = 3;
            catalogue.AddItem(c);
            catalogue.DetectPossibleDuplicates(c);

            bool exists =
                catalogue.Pairs.Any(p => (p.IdA == a.Id && p.IdB == c.Id) || (p.IdA == c.Id && p.IdB == a.Id)) ||
                catalogue.Pairs.Any(p => (p.IdA == b.Id && p.IdB == c.Id) || (p.IdA == c.Id && p.IdB == b.Id));

            Assert.IsTrue(exists);
        }

         [TestMethod]
        public void ItemState_ShouldGiveState()
        {
            // Arrange
            var catalogue = new Catalogue("title", "descripcion");

            var item1 = new Item ("Title1", "Description1", catalogue,1 ,1, "BrandX1", "ModelY1", "CategoryZ1");
            var item2 = new Item ("Title2", "Description2", catalogue,1 ,1, "BrandX2", "ModelY2", "CategoryZ2");
            var item3 = new Item ("Title3", "Description3 Canonico", catalogue,1 ,1, "BrandX3", "ModelY3", "CategoryZ3");
            var item4 = new Item ("Title4", "Description4", catalogue,1 ,1, "BrandX4", "ModelY4", "CategoryZ4");

            item1.Id = 1;
            item2.Id = 2;
            item3.Id = 3;
            item4.Id = 4;
            
            catalogue.Items.Add(item1);
            catalogue.Items.Add(item2);
            catalogue.Items.Add(item3);
            catalogue.Items.Add(item4);
            var cluster = new Cluster(item1, item2);
            var pair2 = catalogue.CreatePairInfoForTests(item2, item3);
            

            catalogue.AddCluster(cluster);
            catalogue.AddPairInfo(pair2);
            
            // Act
            string item1State = catalogue.ItemState(item1.Id);
            string item2State = catalogue.ItemState(item2.Id);
            string item3State = catalogue.ItemState(item3.Id);
            string item4State = catalogue.ItemState(item4.Id);

            // Assert
            Assert.AreEqual(item1State, "In cluster");
            Assert.AreEqual(item2State, "In cluster");
            Assert.AreEqual(item3State, "With duplicate candidates");
            Assert.AreEqual(item4State, "No duplicate candidates");
        }
       
        [TestMethod]
        public void SearchClusterWithCanonicId_ShouldGiveCluster()
        {
            // Arrange
            var catalogue = new Catalogue("title", "descripcion");

            var item1 = new Item ("Title1", "Description1", catalogue,1 ,1, "BrandX1", "ModelY1", "CategoryZ1");
            var itemCanonic = new Item ("Title3", "Description3 Canonico", catalogue,1 ,1, "BrandX3", "ModelY3", "CategoryZ3");
           
            catalogue.Items.Add(item1);
            catalogue.Items.Add(itemCanonic);
            var cluster = new Cluster(item1, itemCanonic);

            catalogue.AddCluster(cluster);
            
            // Act
            Cluster result = catalogue.SearchClusterWithCanonicId(itemCanonic.Id);
            

            // Assert
            Assert.AreEqual(result, cluster);
            
        }
        
        [TestMethod]
        public void DetectPossibleDuplicatesIgnoreItem_ShouldIgnoreTheProvidedItem()
        {
            var catalogue = new Catalogue("Phones", "Desc");

            var a = new Item("iPhone 13", "Desc", catalogue,1,1,"Apple","13","Phones") { Id = 1 };
            var ignore = new Item("iPhone 13", "Desc", catalogue,1,1,"Apple","13","Phones") { Id = 2 };

            catalogue.AddItem(a);
            catalogue.AddItem(ignore);

            catalogue.DetectPossibleDuplicatesIgnoreItem(a, ignore.Id);
            
            Assert.AreEqual(0, catalogue.Pairs.Count);
        }

        [TestMethod]
        public void DetectPossibleDuplicatesIgnoreItem_ShouldCreatePairsWithOthersButNotIgnoredItem()
        {
            var catalogue = new Catalogue("Phones", "Desc");

            var ignore = new Item("iPhone 13", "Apple", catalogue,1,1,"Apple","13","Phones") { Id = 1 };
            var a = new Item("iPhone 13 128GB", "Apple", catalogue,1,1,"Apple","13","Phones") { Id = 2 };
            var b = new Item("iPhone 13 Pro", "Apple", catalogue,1,1,"Apple","13","Phones") { Id = 3 };

            catalogue.AddItem(ignore);
            catalogue.AddItem(a);
            catalogue.AddItem(b);

            catalogue.DetectPossibleDuplicatesIgnoreItem(a, ignore.Id);

            
            Assert.IsFalse(catalogue.Pairs.Any(p => p.IdA == ignore.Id || p.IdB == ignore.Id));

             
            Assert.AreEqual(catalogue.Pairs.Count, 1);
        }

}


