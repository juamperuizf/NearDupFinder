using Domain;
using Repository;
using Repository.Interfaces;
using Services;
using Services.DTOs;

namespace ServicesTests
{
    [TestClass]
    public class CatalogueServicesTests
    {

        private ICatalogueList _repo;
        private CatalogueServices _service;

        [TestInitialize]
        public void Setup()
        {
            _repo = new CatalogueList();
            _service = new CatalogueServices(_repo);
        }

        [TestMethod]
        public void CreateCatalogue_WhenIsValid_ShouldPersistAndReturnDto()
        {
            // Arrange
            var dto = new CatalogueDto { Title = "Electrónica", Description = "General" };

            // Act
             _service.CreateCatalogue(dto);
             var result = _repo.SearchCatalogue("Electrónica");

            // Assert
            Assert.AreEqual(1, _repo.Catalogues.Count);
            Assert.AreEqual("Electrónica", result.Title);
            Assert.AreEqual("General", result.Description);
        }
        
        [TestMethod]
        public void CreateCatalogue_WhenTitleIsInvalid_ShouldThrow()
        {
            // Arrange
            var dto = new CatalogueDto { Title = "", Description = "General" };

            // Act & Assert
            var ex = Assert.ThrowsException<ArgumentException>(() => _service.CreateCatalogue(dto));

            Assert.AreEqual(ex.Message,"El título no puede ser vacío");
            Assert.AreEqual(0, _repo.Catalogues.Count);
        }

        [TestMethod]
        public void CreateCatalogue_WhenAlreadyExists_ShouldThrowException()
        {
            // Arrange
            var dto = new CatalogueDto { Title = "Celulares", Description = "Desc" };
            _service.CreateCatalogue(dto);

            // Act
            var ex = Assert.ThrowsException<ArgumentException>(() => _service.CreateCatalogue(dto));

            // Assert
            Assert.AreEqual("El catalogue ya fue agregado a la lista", ex.Message);
            Assert.AreEqual(1, _repo.Catalogues.Count);
        }
        
        [TestMethod]
        public void CreateCatalogue_WhenDtoIsNull_ShouldThrowException()
        {
            // Arrange
            CatalogueDto dto = null;

            // Act
            var ex = Assert.ThrowsException<NullReferenceException>(() => _service.CreateCatalogue(dto));

            // Assert
            Assert.AreEqual("El catálogo no puede ser nulo", ex.Message);
            Assert.AreEqual(0, _repo.Catalogues.Count);
        }

        [TestMethod]
        public void EditCatalogue_WhenExists_ShouldModifyValues()
        {
            // Arrange
            var existing = new Catalogue("Electrónica", "Vieja descripción");
            _repo.AddCatalogue(existing);

            var dto = new CatalogueDto
            {
                Title = "Electrónica",
                Description = "Nueva descripción"
            };

            // Act
            _service.EditCatalogue(dto);
            var result = _repo.SearchCatalogue("Electrónica");

            // Assert
            Assert.AreEqual("Nueva descripción", result.Description);
            Assert.AreEqual("Electrónica", result.Title);
        }
        
        [TestMethod]
        public void EditCatalogue_WhenNotFound_ShouldThrowException()
        {
            // Arrange
            var dto = new CatalogueDto
            {
                Title = "Inexistente",
                Description = "No debería existir"
            };

            // Act & Assert
            var ex = Assert.ThrowsException<ArgumentException>(() => _service.EditCatalogue(dto));
            Assert.AreEqual("No existe un catálogo con el título especificado", ex.Message);
        }

        [TestMethod]
        public void EditCatalogue_WhenDtoIsNull_ShouldThrowException()
        {
            // Arrange
            CatalogueDto dto = null;

            // Act
            var ex = Assert.ThrowsException<NullReferenceException>(() => _service.EditCatalogue(dto));

            // Assert
            Assert.AreEqual("El catálogo no puede ser nulo", ex.Message);
        }
        
        [TestMethod]
        public void DeleteCatalogue_WhenExists_ShouldDelete()
        {
            // Arrange
            var existing = new Catalogue("Electrónica", "General");
            _repo.AddCatalogue(existing);

            var dto = new CatalogueDto { Title = "Electrónica" };

            // Act
            _service.DeleteCatalogue(dto);

            // Assert
            Assert.AreEqual(0, _repo.Catalogues.Count);
            Assert.IsNull(_repo.SearchCatalogue("Electrónica"));
        }

        [TestMethod]
        public void DeleteCatalogue_WhenNotFound_ShouldThrowException()
        {
            //Arrange
            var  dto = new CatalogueDto
            {
                Title = "Inexistente" , 
                Description = "Una desc"
            };
            
            //Act
            var ex = Assert.ThrowsException<ArgumentException>(() => _service.DeleteCatalogue(dto));
            
            //Assert
            Assert.AreEqual(ex.Message, "No existe un catalogue con el titulo especificado");
            
        }

        [TestMethod]
        public void DeleteCatalogue_WhenDtoIsNull_ShouldThrowException()
        {
            CatalogueDto dto = null;
            var ex = Assert.ThrowsException<NullReferenceException>(() => _service.DeleteCatalogue(dto));
            Assert.AreEqual(ex.Message, "El catálogo a eliminar no puede ser nulo");
        }

        [TestMethod]
        public void GetAllCatalogues_WhenRepositoryEmpty_ShouldReturnEmptyList()
        {
            // Arrange

            // Act
            var result = _service.GetAllCatalogues();

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }
        
        [TestMethod]
        public void GetAllCatalogues_WhenRepositoryHasCatalogues_ShouldReturnAllAsDtos()
        {
            // Arrange
            var cat1 = new Catalogue("Celulares", "Desc 1");
            var cat2 = new Catalogue("Computadoras", "Desc 2");
            _repo.AddCatalogue(cat1);
            _repo.AddCatalogue(cat2);

            // Act
            var result = _service.GetAllCatalogues();

            // Assert
            Assert.AreEqual(2, result.Count);

            Assert.AreEqual("Celulares", result[0].Title);
            Assert.AreEqual("Computadoras", result[1].Title);

            Assert.AreEqual("Desc 1", result[0].Description);
            Assert.AreEqual("Desc 2", result[1].Description);
        }

        [TestMethod]
        public void GetAllPairInfos_WhenCatalogHasLessThanTwoItems_ShouldReturnEmptyList()
        {
            // Arrange
            var cat = new Catalogue("Celulares", "Desc 1");
            cat.CreateItem("iPhone 13", "Apple iPhone 13 128GB",cat);
            _repo.AddCatalogue(cat);
            var catDto = CatalogueDto.ToDto(cat);

            // Act
            var result = _service.GetAllPairInfos(catDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }
        
        [TestMethod]
        public void GetAllPairInfos_WhenCatalogueHasPairs_ShouldReturnAllAsDtos()
        {
            // Arrange
            var cat = new Catalogue("Celulares", "Desc 1");
            var item1 = cat.CreateItem("iPhone 13", "Apple iPhone 13", cat, "Apple", "13", "Smartphone");
            var item2 = cat.CreateItem("iPhone 13 128GB", "iPhone Apple 13 128", cat, "Apple", "13", "Smartphone");

            var pair = cat.CreatePairInfo(item1, item2);
            cat.AddPairInfo(pair);
            
            _repo.AddCatalogue(cat);
            var catDto = CatalogueDto.ToDto(cat);

            // Act
            var result = _service.GetAllPairInfos(catDto);

            // Assert
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(pair.IdA, result[0].IdA);
            Assert.AreEqual(pair.IdB, result[0].IdB);
            Assert.AreEqual(pair.Score, result[0].Score);
        }
        
        [TestMethod]
        public void GetAllPairInfos_WhenCatalogueNotExistsInMemory_ShouldThrowException()
        {
            // Arrange
            var cat = new Catalogue("Celulares", "Desc 1");
            var item1 = cat.CreateItem("iPhone 13", "Apple iPhone 13", cat, "Apple", "13", "Smartphone");
            var item2 = cat.CreateItem("iPhone 13 128GB", "iPhone Apple 13 128", cat, "Apple", "13", "Smartphone");

            var pair = cat.CreatePairInfo(item1, item2);
            cat.AddPairInfo(pair);
            
            var catDto = CatalogueDto.ToDto(cat);
            
            //Act
            var ex = Assert.ThrowsException<NullReferenceException>(() => _service.GetAllPairInfos(catDto));
            
            //Assert
            Assert.AreEqual(ex.Message, "El catálogo no existe");
            
        }
        
            [TestMethod]
    public void ConfirmDuplicate_WhenItemsNotInAnyCluster_ShouldCreateNewCluster()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);

        var service = new ClusterServices();

        // Act
        service.ConfirmDuplicate(catalogue, itemA, itemB);

        // Assert
        Assert.AreEqual(1, catalogue.Clusters.Count);
    }

    [TestMethod]
    public void ConfirmDuplicate_WhenFirstItemAlreadyInCluster_ShouldAddSecondItem()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
        var itemC = new Item("iPhone 13 de 128Gb", "Celular Apple iPhone 13 128gb", catalogue);

        var service = new ClusterServices();

        // Act
        service.ConfirmDuplicate(catalogue, itemA, itemB);
        service.ConfirmDuplicate(catalogue, itemA, itemC);

        // Assert
        Assert.AreEqual(1, catalogue.Clusters.Count);
        Cluster cluster = catalogue.Clusters.First();
        Assert.AreEqual(3,cluster.Members.Count);
    }

    [TestMethod]
    public void ConfirmDuplicate_WhenSecondItemAlreadyInCluster_ShouldAddFirstItem()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
        var itemC = new Item("iPhone 13 de 128Gb", "Celular Apple iPhone 13 128gb", catalogue);

        var service = new ClusterServices();

        // Act
        service.ConfirmDuplicate(catalogue, itemB, itemC);
        service.ConfirmDuplicate(catalogue, itemA, itemB);

        // Assert
        Assert.AreEqual(1, catalogue.Clusters.Count);
        Cluster cluster = catalogue.Clusters.First();
        Assert.AreEqual(3,cluster.Members.Count);
    }

    [TestMethod]
    public void ConfirmDuplicate_WhenItemsAlreadyClustered_ShouldMergeThem()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
        var itemC = new Item("iPhone 13 de 128Gb", "Celular Apple iPhone 13 128gb", catalogue);
        var itemD = new Item("iphone 13 128 Gb", "Smartphone apple iPhone 13 128 Gb", catalogue);

        var service = new ClusterServices();

        // Act
        service.ConfirmDuplicate(catalogue, itemA, itemB);
        service.ConfirmDuplicate(catalogue, itemC, itemD);
        
        service.ConfirmDuplicate(catalogue, itemA, itemC);

        // Assert
        Assert.AreEqual(1, catalogue.Clusters.Count);
        Cluster cluster = catalogue.Clusters.First();
        Assert.AreEqual(4,cluster.Members.Count);
    }

    [TestMethod]
    public void ConfirmDuplicate_WhenItemsInSameCluster_ShouldDoNothing()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);

        var service = new ClusterServices();

        // Act
        service.ConfirmDuplicate(catalogue, itemA, itemB);
        int clustersBefore = catalogue.Clusters.Count;
        int membersBefore = catalogue.Clusters.First().Members.Count;
        
        service.ConfirmDuplicate(catalogue, itemA, itemB);

        // Assert
        Assert.AreEqual(clustersBefore, catalogue.Clusters.Count);
        Assert.AreEqual(membersBefore, catalogue.Clusters.First().Members.Count);
    }


    [TestMethod]
    public void RemoveFromCluster_WhenIsValid_ShouldRemoveThem()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
        var itemC = new Item("iPhone 13 de 128Gb", "Celular Apple iPhone 13 128gb", catalogue);
        
        var service = new ClusterServices();
        
        //Act
        service.ConfirmDuplicate(catalogue, itemA, itemB);
        service.ConfirmDuplicate(catalogue, itemC, itemA);
        
        service.RemoveItemFromCluster(catalogue, itemA);
        
        //Assert
        
        Assert.AreEqual(1, catalogue.Clusters.Count);
        Cluster cluster = catalogue.Clusters.First();
        Assert.AreEqual(2, cluster.Members.Count);
        Assert.IsFalse(cluster.Members.Contains(itemA));
    }

    [TestMethod]
    public void RemoveFromCluster_WhenHasOnlyOneItem_ShouldRemoveCluster()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
                
        var service = new ClusterServices();
        
        service.ConfirmDuplicate(catalogue, itemA, itemB);
        service.RemoveItemFromCluster(catalogue, itemA);
        service.RemoveItemFromCluster(catalogue, itemB);
        
        Assert.AreEqual(0, catalogue.Clusters.Count);
        
    }
    

    }
}
