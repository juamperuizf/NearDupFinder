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
        private Catalogue _catalogue;
        private ItemDto _dto;

        [TestInitialize]
        public void Setup()
        {
            _repo = new CatalogueList();
            _service = new CatalogueServices(_repo);
            _catalogue = new Catalogue();
            Item item = new Item( "Titulo", "Descripcion", _catalogue);
            _dto = ItemDto.ToDto(item);
        }
/*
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

            Assert.AreEqual(ex.Message, "El título no puede ser vacío");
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
            var dto = new CatalogueDto
            {
                Title = "Inexistente",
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
            cat.CreateItem("iPhone 13", "Apple iPhone 13 128GB", cat);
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
            var itemA = catalogue.CreateItem("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
            var itemB = catalogue.CreateItem("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);

            _repo.AddCatalogue(catalogue);
            var catDto = CatalogueDto.ToDto(catalogue);
            var pairDto = new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id };

            // Act
            _service.ConfirmDuplicate(catDto, pairDto);

            // Assert
            Assert.AreEqual(1, catalogue.Clusters.Count);
            Assert.AreEqual(2, catalogue.Clusters.First().Members.Count);
        }

        [TestMethod]
        public void ConfirmDuplicate_WhenFirstItemAlreadyInCluster_ShouldAddSecondItem()
        {
            // Arrange
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            var itemA = catalogue.CreateItem("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
            var itemB = catalogue.CreateItem("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
            var itemC = catalogue.CreateItem("iPhone 13 de 128Gb", "Celular Apple iPhone 13 128gb", catalogue);

            _repo.AddCatalogue(catalogue);
            var catDto = CatalogueDto.ToDto(catalogue);

            // Act
            _service.ConfirmDuplicate(catDto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });
            _service.ConfirmDuplicate(catDto, new PairInfoDto { IdA = itemA.Id, IdB = itemC.Id });

            // Assert
            Assert.AreEqual(1, catalogue.Clusters.Count);
            var cluster = catalogue.Clusters.First();
            Assert.AreEqual(3, cluster.Members.Count);
        }

        [TestMethod]
        public void ConfirmDuplicate_WhenSecondItemAlreadyInCluster_ShouldAddFirstItem()
        {
            // Arrange
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            var itemA = catalogue.CreateItem("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
            var itemB = catalogue.CreateItem("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
            var itemC = catalogue.CreateItem("iPhone 13 de 128Gb", "Celular Apple iPhone 13 128gb", catalogue);

            _repo.AddCatalogue(catalogue);
            var catDto = CatalogueDto.ToDto(catalogue);

            // Act
            _service.ConfirmDuplicate(catDto, new PairInfoDto { IdA = itemB.Id, IdB = itemC.Id });
            _service.ConfirmDuplicate(catDto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });

            // Assert
            Assert.AreEqual(1, catalogue.Clusters.Count);
            var cluster = catalogue.Clusters.First();
            Assert.AreEqual(3, cluster.Members.Count);
        }

        [TestMethod]
        public void ConfirmDuplicate_WhenItemsAlreadyClustered_ShouldMergeThem()
        {
            // Arrange
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            var itemA = catalogue.CreateItem("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
            var itemB = catalogue.CreateItem("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
            var itemC = catalogue.CreateItem("iPhone 13 de 128Gb", "Celular Apple iPhone 13 128gb", catalogue);
            var itemD = catalogue.CreateItem("iphone 13 128 Gb", "Smartphone apple iPhone 13 128 Gb", catalogue);

            _repo.AddCatalogue(catalogue);
            var catDto = CatalogueDto.ToDto(catalogue);

            // Act
            _service.ConfirmDuplicate(catDto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });
            _service.ConfirmDuplicate(catDto, new PairInfoDto { IdA = itemC.Id, IdB = itemD.Id });
            _service.ConfirmDuplicate(catDto, new PairInfoDto { IdA = itemA.Id, IdB = itemC.Id });

            // Assert
            Assert.AreEqual(1, catalogue.Clusters.Count);
            var cluster = catalogue.Clusters.First();
            Assert.AreEqual(4, cluster.Members.Count);
        }

        [TestMethod]
        public void ConfirmDuplicate_WhenItemsInSameCluster_ShouldDoNothing()
        {
            // Arrange
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            var itemA = catalogue.CreateItem("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
            var itemB = catalogue.CreateItem("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);

            _repo.AddCatalogue(catalogue);
            var catDto = CatalogueDto.ToDto(catalogue);
            var pair = new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id };

            // Act
            _service.ConfirmDuplicate(catDto, pair);
            int clustersBefore = catalogue.Clusters.Count;
            int membersBefore = catalogue.Clusters.First().Members.Count;

            _service.ConfirmDuplicate(catDto, pair);

            // Assert
            Assert.AreEqual(clustersBefore, catalogue.Clusters.Count);
            Assert.AreEqual(membersBefore, catalogue.Clusters.First().Members.Count);
        }

        [TestMethod]
        public void DiscardDuplicate_WhenPairExists_ShouldRemoveItFromCatalogue()
        {
            // Arrange
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");

            var itemA = catalogue.CreateItem("iPhone 13", "iPhone 13 con memoria 128GB", catalogue, "Apple", "13");
            var itemB = catalogue.CreateItem("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue, "Apple", "13");

            var pair = catalogue.CreatePairInfo(itemA, itemB);
            catalogue.AddPairInfo(pair);
            _repo.AddCatalogue(catalogue);

            var catDto = CatalogueDto.ToDto(catalogue);
            var pairDto = new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id };

            // Act
            _service.DiscardDuplicate(catDto, pairDto);

            // Assert
            Assert.AreEqual(0, catalogue.Pairs.Count);
        }
        [TestMethod]
        public void DiscardDuplicate_WhenPairDoesNotExist_ShouldThrow()
        {
            // Arrange
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");

            var itemA = catalogue.CreateItem("iPhone 13", "iPhone 13 con memoria 128GB", catalogue, "Apple", "13");
            var itemB = catalogue.CreateItem("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue, "Apple", "13");

            _repo.AddCatalogue(catalogue);

            var catDto = CatalogueDto.ToDto(catalogue);
            var pairDto = new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id };

            // Act & Assert
            var ex = Assert.ThrowsException<ArgumentException>(() =>
                _service.DiscardDuplicate(catDto, pairDto));

            Assert.AreEqual("El par no existe en el catálogo.", ex.Message);
        }
        
        
        [TestMethod]
        public void AddItem_WhenValidItem_ShouldBeAddedToCatalogue()
        {
            // Arrange
            Item item = new Item("Titulo", "Descripcion", _catalogue);

            // Act
            _catalogue.AddItem(item);

            // Assert
            CollectionAssert.AreEqual(new List<Item>{ item }, _catalogue.Items);
        }
       
        
        [TestMethod]
        public void DeleteItem_WhenItemExists_ShouldDeleteItem()
        {
            
            Item item1 = new Item("t1", "d1", _catalogue);
            Item item2 = new Item("t2", "d2", _catalogue);

            _catalogue.AddItem(item1);
            _catalogue.AddItem(item2);

            _catalogue.DeleteItem(item1.Id);

            Assert.IsNull(_catalogue.SearchItem(item1.Id));
            Assert.AreEqual(1, _catalogue.Items.Count);
        }
        

        [TestMethod]
        public void GetAll_ShouldReturnAllItemsFromRepository()
        {
            // Arrange
            Item item1 = new Item("t1", "d1", _catalogue);
            Item item2 = new Item("t2", "d2",  _catalogue);
            _catalogue.AddItem(item1);
            _catalogue.AddItem(item2);

            // Act
            List<Item> items = _service.GetAllItems(_catalogue);

            // Assert
            CollectionAssert.AreEqual(new List<Item> { item1, item2 }, items);
        }
        
        [TestMethod]
        public void CreateItem_WhenValidParameters_ShouldAddItemToCatalogue()
        {
            // Arrange
            
            

            //Act
            Item createdItem = _service.CreateItem(_dto, _catalogue);
            
            //Arrange
            Assert.IsNotNull(createdItem);
            
            Assert.AreEqual(_dto.Title, createdItem.Title);
            Assert.AreEqual(_dto.Description, createdItem.Description);
            
            CollectionAssert.Contains(_catalogue.Items, createdItem);
        }

        [TestMethod]
        public void EditItem_WhenItemExists_ShouldUpdateFields()
        {
            // Arrange
            Item item = new Item("TituloOriginal", "DescripcionOriginal", _catalogue, "brand");
            _catalogue.AddItem(item);

            // Act
            _dto.Id = item.Id;
            Item editedItem = _service.EditItem(_dto, _catalogue.Title);
        

        // Assert
            Assert.AreEqual(_dto.Title, editedItem.Title);
            Assert.AreEqual(_dto.Description, editedItem.Description);
            
            Assert.AreEqual(_dto.Title, _catalogue.SearchItem(item.Id).Title);
            Assert.AreEqual(_dto.Description, _catalogue.SearchItem(item.Id).Description);
            Assert.AreEqual(null, _catalogue.SearchItem(item.Id).Brand);
        }
        
        [TestMethod]
        public void GetAllClusterDto_WhenGivenAListOfClustersAndCatalogueTitle_ShouldReturnMappedDtos()
        {
            // Arrange
            var catalogue = new Catalogue();
            var item1 = new Item("Title1", "Description1", catalogue, "BrandX1", "ModelY1", "CategoryZ1");
            var item2 = new Item("Title2", "Description2", catalogue, "BrandX2", "ModelY2", "CategoryZ2");
            var item3 = new Item("Title3", "Description3 Canonico", catalogue, "BrandX3", "ModelY3", "CategoryZ3");
            var item4 = new Item("Title4", "Description4", catalogue, "BrandX4", "ModelY4", "CategoryZ4");
            var item5 = new Item("Title5", "Description5 Canonico", catalogue, "BrandX5", "ModelY5", "CategoryZ5");

            Cluster clusterA = new Cluster(item1, item2);
            clusterA.AddMember(item3);
            Cluster clusterB = new Cluster(item4, item5);
            catalogue.AddCluster(clusterA); 
            catalogue.AddCluster(clusterB);    
            // Act
            var clusters = _service.GetAllClusterDto(catalogue.Title);

            // Assert
            Assert.AreEqual(clusters.Count, catalogue.Clusters.Count);

            Assert.AreEqual(clusters[0].Canonical.Title, catalogue.Clusters[0].Canonical.Title);
            Assert.AreEqual(clusters[1].Canonical.Title, catalogue.Clusters[1].Canonical.Title);
        
           
        }
        
        [TestMethod]
        public void FusionCanonical_ShouldUpdateCanonical_WhenFieldIsMissing()
        {
            // Arrange
            var catalogueList = new CatalogueList();
            _service = new CatalogueServices(catalogueList);
            
            catalogueList.AddCatalogue(_catalogue);
            Item item =new Item( "Titulo", "Descripcion", _catalogue);
            _catalogue.AddItem(item);
            Item otherItem = new Item("OtherTitle", "O", _catalogue, "BrandY", "ModelY", "CategoryY");
            _catalogue.AddItem(otherItem);
            Cluster cluster = new Cluster(item, otherItem);
            _catalogue.AddCluster(cluster);
            ItemDto dto = ItemDto.ToDto(item);

            // Act
            _service.FusionCanonical(dto, _catalogue.Title);

            // Assert
            Assert.AreEqual("BrandY", cluster.Canonical.Brand);
            Assert.AreEqual("ModelX", cluster.Canonical.Model);
        }
        */

        [TestMethod]
        public void UpdatePairInfoList_WhenItemIsInPairs_ShouldRemoveThosePairs()
        {
            // Arrange
var catalogue = new Catalogue("title", "descripcion");
_repo.Catalogues.Add(catalogue);
        
            var item1 = new Item ("Title1", "Description1", catalogue, "BrandX1", "ModelY1", "CategoryZ1");
            var item2 = new Item ("Title2", "Description2", catalogue, "BrandX2", "ModelY2", "CategoryZ2");
            var item3 = new Item ("Title3", "Description3 Canonico", catalogue, "BrandX3", "ModelY3", "CategoryZ3");
            var item4 = new Item ("Title4", "Description4", catalogue, "BrandX4", "ModelY4", "CategoryZ4");
            var item5 = new Item ("Title5", "Description5 Canonico", catalogue, "BrandX5", "ModelY5", "CategoryZ5");
            
            catalogue.Items.Add(item1);
            catalogue.Items.Add(item2);
            catalogue.Items.Add(item3);
            catalogue.Items.Add(item4);
            catalogue.Items.Add(item5);
            var pair1 = catalogue.CreatePairInfo(item1, item2);
            var pair2 = catalogue.CreatePairInfo(item3, item1);
            var pair3 = catalogue.CreatePairInfo(item4, item5);

            catalogue.AddPairInfo(pair1);
            catalogue.AddPairInfo(pair2);
            catalogue.AddPairInfo(pair3);
            
            // Act
            var catalogueDto = CatalogueDto.ToDto(catalogue);
            var dto = catalogueDto.Pairs.Find(p => p.IdA == item1.Id || p.IdB == item2.Id);
            _service.ConfirmDuplicate(catalogueDto, dto);

            // Assert
            Assert.AreEqual(1, catalogue.Pairs.Count);
            Assert.IsFalse(catalogue.Pairs.Any(p => p.IdA == 1 || p.IdB == 1));
            Assert.IsTrue(catalogue.Pairs.Contains(pair3));
        }
        
    }
}
