using Domain;
using Repository;
using Repository.Interfaces;
using Services;
using Services.Audit;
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
        private AuditService _auditService;
        private User _actingUser;


        [TestInitialize]
        public void Setup()
        {
            _auditService = new AuditService();
            _repo = new CatalogueList();
            _service = new CatalogueServices(_repo, _auditService);
            _catalogue = new Catalogue("_title", "descrip");
            _repo.AddCatalogue(_catalogue);
            Item item = new Item( "Titulo", "Descripcion", _catalogue);
            _dto = ItemDto.ToDto(item);
             _actingUser = new User("actingUser", "surnema", "actingUser@mail.com", new DateTime(2004, 1, 1), "Passs456.", User.Role.AdminSupervisor);

        }
        
        [TestMethod]
        public void CreateCatalogue_WhenIsValid_ShouldPersistAndReturnDto()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var dto = new CatalogueDto { Title = "Electrónica", Description = "General" };

            service.CreateCatalogue(dto);
            var result = repo.SearchCatalogue("Electrónica");

            Assert.AreEqual(1, repo.Catalogues.Count);
            Assert.AreEqual("Electrónica", result.Title);
            Assert.AreEqual("General", result.Description);
        }
        
        [TestMethod]
        public void CreateCatalogue_WhenTitleIsInvalid_ShouldThrow()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var dto = new CatalogueDto { Title = "", Description = "General" };

            var ex = Assert.ThrowsException<ArgumentException>(() => service.CreateCatalogue(dto));

            Assert.AreEqual(ex.Message, "El título no puede ser vacío");
            Assert.AreEqual(0, repo.Catalogues.Count);
        }

        [TestMethod]
        public void CreateCatalogue_WhenAlreadyExists_ShouldThrowException()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var dto = new CatalogueDto { Title = "Celulares", Description = "Desc" };
            service.CreateCatalogue(dto);

            var ex = Assert.ThrowsException<ArgumentException>(() => service.CreateCatalogue(dto));

            Assert.AreEqual("El catalogue ya fue agregado a la lista", ex.Message);
            Assert.AreEqual(1, repo.Catalogues.Count);
        }
        
        [TestMethod]
        public void CreateCatalogue_WhenDtoIsNull_ShouldThrowException()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            CatalogueDto dto = null;

            var ex = Assert.ThrowsException<NullReferenceException>(() => service.CreateCatalogue(dto));

            Assert.AreEqual("El catálogo no puede ser nulo", ex.Message);
            Assert.AreEqual(0, repo.Catalogues.Count);
        }

        [TestMethod]
        public void EditCatalogue_WhenExists_ShouldModifyValues()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var existing = new Catalogue("Electrónica", "Vieja descripción");
            repo.AddCatalogue(existing);

            var dto = new CatalogueDto { Title = "Electrónica", Description = "Nueva descripción" };

            service.EditCatalogue(dto, existing.Title);
            var result = repo.SearchCatalogue("Electrónica");

            Assert.AreEqual("Nueva descripción", result.Description);
            Assert.AreEqual("Electrónica", result.Title);
        }

        [TestMethod]
        public void EditCatalogue_WhenNotFound_ShouldThrowException()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var dto = new CatalogueDto { Title = "Inexistente", Description = "No debería existir" };

            var ex = Assert.ThrowsException<ArgumentException>(() => service.EditCatalogue(dto, "NoExiste"));
            Assert.AreEqual("No existe un catálogo con el título especificado", ex.Message);
        }

        [TestMethod]
        public void EditCatalogue_WhenDtoIsNull_ShouldThrowException()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            CatalogueDto dto = null;

            var ex = Assert.ThrowsException<NullReferenceException>(() => service.EditCatalogue(dto, "title"));
            Assert.AreEqual("El catálogo no puede ser nulo", ex.Message);
        }
        
        [TestMethod]
        public void DeleteCatalogue_WhenExists_ShouldDelete()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var existing = new Catalogue("Electrónica", "General");
            repo.AddCatalogue(existing);
            var dto = new CatalogueDto { Title = "Electrónica" };

            service.DeleteCatalogue(dto);

            Assert.AreEqual(0, repo.Catalogues.Count);
            Assert.IsNull(repo.SearchCatalogue("Electrónica"));
        }

        [TestMethod]
        public void DeleteCatalogue_WhenNotFound_ShouldThrowException()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var dto = new CatalogueDto { Title = "Inexistente", Description = "Una desc" };

            var ex = Assert.ThrowsException<ArgumentException>(() => service.DeleteCatalogue(dto));
            Assert.AreEqual(ex.Message, "No existe un catalogue con el titulo especificado");
        }
        
        [TestMethod]
        public void DeleteCatalogue_WhenDtoIsNull_ShouldThrowException()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            CatalogueDto dto = null;

            var ex = Assert.ThrowsException<NullReferenceException>(() => service.DeleteCatalogue(dto));
            Assert.AreEqual(ex.Message, "El catálogo a eliminar no puede ser nulo");
        }

        [TestMethod]
        public void GetAllCatalogues_WhenRepositoryEmpty_ShouldReturnEmptyList()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);

            var result = service.GetAllCatalogues();

            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void GetAllCatalogues_WhenRepositoryHasCatalogues_ShouldReturnAllAsDtos()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var cat1 = new Catalogue("Celulares", "Desc 1");
            var cat2 = new Catalogue("Computadoras", "Desc 2");
            repo.AddCatalogue(cat1);
            repo.AddCatalogue(cat2);

            var result = service.GetAllCatalogues();

            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("Celulares", result[0].Title);
            Assert.AreEqual("Computadoras", result[1].Title);
            Assert.AreEqual("Desc 1", result[0].Description);
            Assert.AreEqual("Desc 2", result[1].Description);
        }
            
        [TestMethod]
        public void GetAllPairInfos_WhenCatalogHasLessThanTwoItems_ShouldReturnEmptyList()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var cat = new Catalogue("Celulares", "Desc 1");
            cat.CreateItem("iPhone 13", "Apple iPhone 13 128GB", cat);
            repo.AddCatalogue(cat);
            var catDto = CatalogueDto.ToDto(cat);

            var result = service.GetAllPairInfos(catDto);

            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void GetAllPairInfos_WhenCatalogueHasPairs_ShouldReturnAllAsDtos()
        {
            var cat = new Catalogue("Celulares", "Desc 1");
            var item1 = new Item("iPhone 13", "Apple iPhone 13", cat, "Apple", "13", "Smartphone");
            var item2 = new Item("iPhone 13 128GB", "iPhone Apple 13 128", cat, "Apple", "13", "Smartphone");
            cat.Items.Add(item1);
            cat.Items.Add(item2);
            var pair = cat.CreatePairInfoForTests(item1, item2);
            cat.AddPairInfo(pair);
            _repo.AddCatalogue(cat);
            var catDto = CatalogueDto.ToDto(cat);

            var result = _service.GetAllPairInfos(catDto);

            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(pair.IdA, result[0].IdA);
            Assert.AreEqual(pair.IdB, result[0].IdB);
            Assert.AreEqual(pair.Score, result[0].Score);
        }

        [TestMethod]
        public void GetAllPairInfos_WhenCatalogueNotExistsInMemory_ShouldThrowException()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var cat = new Catalogue("Celulares", "Desc 1");
            var item1 = cat.CreateItem("iPhone 13", "Apple iPhone 13", cat, "Apple", "13", "Smartphone");
            var item2 = cat.CreateItem("iPhone 13 128GB", "iPhone Apple 13 128", cat, "Apple", "13", "Smartphone");
            var pair = cat.CreatePairInfoForTests(item1, item2);
            cat.AddPairInfo(pair);
            var catDto = CatalogueDto.ToDto(cat);

            var ex = Assert.ThrowsException<NullReferenceException>(() => service.GetAllPairInfos(catDto));

            Assert.AreEqual("El catálogo no existe", ex.Message);
        }

        [TestMethod]
        public void ConfirmDuplicate_WhenItemsNotInAnyCluster_ShouldCreateNewCluster()
        {
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            var itemA = catalogue.CreateItem("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
            var itemB = catalogue.CreateItem("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
            _repo.AddCatalogue(catalogue);
            var catDto = CatalogueDto.ToDto(catalogue);
            var pairDto = new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id };

            _service.ConfirmDuplicate(catDto, pairDto, _actingUser.Email);

            Assert.AreEqual(1, catalogue.Clusters.Count);
            Assert.AreEqual(2, catalogue.Clusters.First().Members.Count);
        }

        [TestMethod]
        public void ConfirmDuplicate_WhenFirstItemAlreadyInCluster_ShouldAddSecondItem()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var catalogue = new Catalogue("title", "descripcion");
            repo.Catalogues.Add(catalogue);
        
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
            var pair1 = catalogue.CreatePairInfoForTests(item1, item2);
            var pair2 = catalogue.CreatePairInfoForTests(item3, item1);
            var pair3 = catalogue.CreatePairInfoForTests(item4, item5);
            catalogue.AddPairInfo(pair1);
            catalogue.AddPairInfo(pair2);
            catalogue.AddPairInfo(pair3);
            var pair1Dto = PairInfoDto.ToDto(pair1);
            var pair2Dto = PairInfoDto.ToDto(pair2);
            var pair3Dto = PairInfoDto.ToDto(pair3);


            
            CatalogueDto catDto = CatalogueDto.ToDto(catalogue);

            //Act
            service.ConfirmDuplicate(catDto, pair1Dto, _actingUser.Email);
            service.ConfirmDuplicate(catDto, pair2Dto, _actingUser.Email);

            Assert.AreEqual(1, catalogue.Clusters.Count);
            var cluster = catalogue.Clusters.First();
            Assert.AreEqual(3, cluster.Members.Count);
        }

        [TestMethod]
        public void ConfirmDuplicate_WhenSecondItemAlreadyInCluster_ShouldAddFirstItem()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            var itemA = catalogue.CreateItem("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
            var itemB = catalogue.CreateItem("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
            var itemC = catalogue.CreateItem("iPhone 13 de 128Gb", "Celular Apple iPhone 13 128gb", catalogue);
            repo.AddCatalogue(catalogue);
            var catDto = CatalogueDto.ToDto(catalogue);

            service.ConfirmDuplicate(catDto, new PairInfoDto { IdA = itemB.Id, IdB = itemC.Id }, _actingUser.Email);
            service.ConfirmDuplicate(catDto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id }, _actingUser.Email);

            Assert.AreEqual(1, catalogue.Clusters.Count);
            var cluster = catalogue.Clusters.First();
            Assert.AreEqual(3, cluster.Members.Count);
        }

        [TestMethod]
        public void ConfirmDuplicate_WhenItemsAlreadyClustered_ShouldMergeThem()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            var itemA = catalogue.CreateItem("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
            var itemB = catalogue.CreateItem("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
            var itemC = catalogue.CreateItem("iPhone 13 de 128Gb", "Celular Apple iPhone 13 128gb", catalogue);
            var itemD = catalogue.CreateItem("iphone 13 128 Gb", "Smartphone apple iPhone 13 128 Gb", catalogue);
            repo.AddCatalogue(catalogue);
            var catDto = CatalogueDto.ToDto(catalogue);

            service.ConfirmDuplicate(catDto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id }, _actingUser.Email);
            service.ConfirmDuplicate(catDto, new PairInfoDto { IdA = itemC.Id, IdB = itemD.Id }, _actingUser.Email);
            service.ConfirmDuplicate(catDto, new PairInfoDto { IdA = itemA.Id, IdB = itemC.Id }, _actingUser.Email);

            Assert.AreEqual(1, catalogue.Clusters.Count);
            var cluster = catalogue.Clusters.First();
            Assert.AreEqual(4, cluster.Members.Count);
        }

        [TestMethod]
        public void ConfirmDuplicate_WhenItemsInSameCluster_ShouldDoNothing()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            var itemA = catalogue.CreateItem("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
            var itemB = catalogue.CreateItem("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
            repo.AddCatalogue(catalogue);
            var catDto = CatalogueDto.ToDto(catalogue);
            var pair = new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id };

            service.ConfirmDuplicate(catDto, pair, _actingUser.Email);
            int clustersBefore = catalogue.Clusters.Count;
            int membersBefore = catalogue.Clusters.First().Members.Count;

            service.ConfirmDuplicate(catDto, pair, _actingUser.Email);

            Assert.AreEqual(clustersBefore, catalogue.Clusters.Count);
            Assert.AreEqual(membersBefore, catalogue.Clusters.First().Members.Count);
        }

        [TestMethod]
        public void DiscardDuplicate_WhenPairExists_ShouldRemoveItFromCatalogue()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            var itemA = new Item ("iPhone 13", "iPhone 13 con memoria 128GB", catalogue, "Apple", "13");
            var itemB = new Item ("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue, "Apple", "13");
            var pair = catalogue.CreatePairInfoForTests(itemA, itemB);
            catalogue.AddPairInfo(pair);
            repo.AddCatalogue(catalogue);
            var catDto = CatalogueDto.ToDto(catalogue);
            var pairDto = PairInfoDto.ToDto(pair);

            service.DiscardDuplicate(catDto, pairDto, _actingUser.Email);

            Assert.AreEqual(0, catalogue.Pairs.Count);
        }

        [TestMethod]
        public void DiscardDuplicate_WhenPairDoesNotExist_ShouldThrow()
        {
            
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue, "Apple", "13");
            var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue, "Apple", "13");
            _repo.AddCatalogue(catalogue);
            catalogue.Items.Add(itemA);
            catalogue.Items.Add(itemB);
            var catDto = CatalogueDto.ToDto(catalogue);
            var pair = new PairInfo(itemA.Id, itemB.Id);
            var pairDto = PairInfoDto.ToDto(pair);

            var ex = Assert.ThrowsException<ArgumentException>(() => _service.DiscardDuplicate(catDto, pairDto, _actingUser.Email));

            Assert.AreEqual("El par no existe en el catálogo.", ex.Message);
        }
        
        
        [TestMethod]
        public void AddItem_WhenValidItem_ShouldBeAddedToCatalogue()
        {
            var catalogue = new Catalogue("Test Catalogue", "Descripción");
            var item = new Item("Titulo", "Descripcion", catalogue);
            catalogue.AddItem(item);

            CollectionAssert.AreEqual(new List<Item> { item }, catalogue.Items);
        }
       
        [TestMethod]
        public void DeleteItem_WhenItemExists_ShouldDeleteItem()
        {
            var catalogue = new Catalogue("Test Catalogue", "Descripción");
            var item1 = new Item("t1", "d1", catalogue);
            var item2 = new Item("t2", "d2", catalogue);
            catalogue.AddItem(item1);
            catalogue.AddItem(item2);

            catalogue.DeleteItem(item1.Id);

            Assert.IsNull(catalogue.SearchItem(item1.Id));
            Assert.AreEqual(1, catalogue.Items.Count);
        }
        

        [TestMethod]
        public void GetAll_ShouldReturnAllItemsFromRepository()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var catalogue = new Catalogue("Test Catalogue", "Descripción");
            repo.AddCatalogue(catalogue);
            var item1 = new Item("t1", "d1", catalogue);
            var item2 = new Item("t2", "d2", catalogue);
            catalogue.AddItem(item1);
            catalogue.AddItem(item2);

            var items = service.GetAllItems(catalogue);

            CollectionAssert.AreEqual(new List<Item> { item1, item2 }, items);
        }
        
        [TestMethod]
        public void CreateItem_WhenValidParameters_ShouldAddItemToCatalogue()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var catalogue = new Catalogue("Test Catalogue", "Descripción");
            repo.AddCatalogue(catalogue);
            var item = catalogue.CreateItem("Titulo", "Descripcion", catalogue);
            var dto = ItemDto.ToDto(item);

            var createdItem = service.CreateItem(dto, _actingUser.Email);

            Assert.IsNotNull(createdItem);
            Assert.AreEqual(dto.Title, createdItem.Title);
            Assert.AreEqual(dto.Description, createdItem.Description);
            CollectionAssert.Contains(catalogue.Items, createdItem);
        }

        [TestMethod]
        public void EditItem_WhenItemExists_ShouldUpdateFields()
        {
            var repo = new CatalogueList();
            var service = new CatalogueServices(repo, _auditService);
            var catalogue = new Catalogue("Test Catalogue", "Descripción");
            repo.AddCatalogue(catalogue);
            var item = new Item("TituloOriginal", "DescripcionOriginal", catalogue, "brand");
            catalogue.AddItem(item);
            var dto = ItemDto.ToDto(item);
            dto.Title = "Nuevo";
            dto.Description = "Nueva desc";
            dto.Brand = null;

            dto.Id = item.Id;
            var editedItem = service.EditItem(dto, catalogue.Title, _actingUser.Email);

            Assert.AreEqual(dto.Title, editedItem.Title);
            Assert.AreEqual(dto.Description, editedItem.Description);
            Assert.AreEqual(dto.Title, catalogue.SearchItem(item.Id).Title);
            Assert.AreEqual(dto.Description, catalogue.SearchItem(item.Id).Description);
            Assert.AreEqual(null, catalogue.SearchItem(item.Id).Brand);
        }
        
    
        [TestMethod]
        public void GetAllClusterDto_WhenGivenAListOfClustersAndCatalogueTitle_ShouldReturnMappedDtos()
        {
            // Arrange
            var catalogue = new Catalogue("titleee", "desc");
            _repo.AddCatalogue(catalogue);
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
            Item item =new Item( "Titulo", "Descripcion", _catalogue);
            _catalogue.AddItem(item);
            Item otherItem = new Item("OtherTitle", "O", _catalogue, "BrandY", "ModelY", "CategoryY");
            _catalogue.AddItem(otherItem);
            Cluster cluster = new Cluster(item, otherItem);
            _catalogue.AddCluster(cluster);
            ItemDto dto = ItemDto.ToDto(item);

            // Act
            _service.FusionCanonical(dto, _catalogue.Title,_actingUser.Email);

            // Assert
            Assert.AreEqual("BrandY", cluster.Canonical.Brand);
            Assert.AreEqual("ModelY", cluster.Canonical.Model);
        }
        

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
            var pair1 = catalogue.CreatePairInfoForTests(item1, item2);
            var pair2 = catalogue.CreatePairInfoForTests(item3, item1);
            var pair3 = catalogue.CreatePairInfoForTests(item4, item5);

            catalogue.AddPairInfo(pair1);
            catalogue.AddPairInfo(pair2);
            catalogue.AddPairInfo(pair3);
            
            // Act
            var catalogueDto = CatalogueDto.ToDto(catalogue);
            var dto = catalogueDto.Pairs.Find(p => p.IdA == item1.Id || p.IdB == item2.Id);
            _service.ConfirmDuplicate(catalogueDto, dto, _actingUser.Email);

            // Assert
            Assert.AreEqual(1, catalogue.Pairs.Count);
            Assert.IsFalse(catalogue.Pairs.Any(p => p.IdA == 1 || p.IdB == 1));
            Assert.IsTrue(catalogue.Pairs.Contains(pair3));
        }
        
        [TestMethod]
        public void CreateItem_ShouldLogAuditEntry()
        {
            // Arrange
            Item item = new Item("title", "descripcion", _catalogue);
            ItemDto dto = ItemDto.ToDto(item);
           
            // Act
            Item result = _service.CreateItem(dto, _actingUser.Email);


            // Assert
            var logs = _auditService.GetAll();
            Assert.AreEqual(1, logs.Count());
            var log = logs.First();
            Assert.AreEqual("Create Item", log.Action);
            Assert.AreEqual(_actingUser.Email, log.UserEmail);
            StringAssert.Contains(log.Details, $"Item '{result.Id}' added to catalogue '{result.Catalogue.Title}'.");
        }

        [TestMethod]
        public void EditItem_ShouldLogAuditEntry()
        {
            // Arrange
            Item item = new Item("title", "descripcion", _catalogue);
            _catalogue.Items.Add(item);
            ItemDto dto = ItemDto.ToDto(item);
            dto.Title = "newtitle";
            
           
            // Act
            Item result = _service.EditItem(dto, _catalogue.Title, _actingUser.Email);


            // Assert
            var logs = _auditService.GetAll();
            Assert.AreEqual(1, logs.Count());
            var log = logs.First();
            Assert.AreEqual("Edit Item", log.Action);
            Assert.AreEqual(_actingUser.Email, log.UserEmail);
            StringAssert.Contains(log.Details, $"Item '{result.Id}' in catalogue '{result.Catalogue.Title}' has been edited.");
        }
        
        [TestMethod]
        public void DeleteItem_ShouldLogAuditEntry()
        {
            // Arrange
            Item item = new Item("title", "descripcion", _catalogue);
            _catalogue.Items.Add(item);
            ItemDto dto = ItemDto.ToDto(item);
            
           
            // Act
            _service.DeleteItem(dto.Id, _catalogue.Title, _actingUser.Email);


            // Assert
            var logs = _auditService.GetAll();
            Assert.AreEqual(1, logs.Count());
            var log = logs.First();
            Assert.AreEqual("Delete Item", log.Action);
            Assert.AreEqual(_actingUser.Email, log.UserEmail);
            StringAssert.Contains(log.Details, $"Item '{item.Id}' in catalogue '{item.Catalogue.Title}' has been deleted.");
        }

        [TestMethod]
        public void DuplicateDetected_ShouldLogAuditEntry()
        {
            // Arrange
            Item item1 = new Item("title", "descripcion", _catalogue, "b", "m", "c");
            Item item2 = new Item("title a", "descripcion a", _catalogue, "b", "m", "c");
            ItemDto dto1 = ItemDto.ToDto(item1);
            ItemDto dto2 = ItemDto.ToDto(item2);

            // Act
            _service.CreateItem(dto1, _actingUser.Email);
            _service.CreateItem(dto2, _actingUser.Email);

            // Assert
            var logs = _auditService.GetAll();
            Assert.AreEqual(3, logs.Count());
            var log = logs.ElementAt(2);
            Assert.AreEqual("Duplicate detected", log.Action);
            Assert.AreEqual(_actingUser.Email, log.UserEmail);
        }

        [TestMethod]
        public void ConfirmDuplicate_ShouldLogAuditEntry()
        {
            // Arrange
            var catalogue = new Catalogue("titleaaaa", "descripcion");
            _repo.Catalogues.Add(catalogue);
        
            var item1 = new Item ("Title1", "Description", catalogue, "BrandX", "ModelY", "CategoryZ");
            var item2 = new Item ("Title", "Description", catalogue, "BrandX", "ModelY", "CategoryZ");

            catalogue.Items.Add(item1);
            catalogue.Items.Add(item2);
            
            var pair1 = catalogue.CreatePairInfoForTests(item1, item2);

            catalogue.AddPairInfo(pair1);
            
            var catalogueDto = CatalogueDto.ToDto(catalogue);
            var dto = catalogueDto.Pairs.Find(p => p.IdA == item1.Id || p.IdB == item2.Id);

            
            // Act
            _service.ConfirmDuplicate(catalogueDto, dto,  _actingUser.Email);

            // Assert
            var logs = _auditService.GetAll();
            Assert.AreEqual(1, logs.Count());
            var log = logs.First();
            Assert.AreEqual("Confirmed duplicate", log.Action);
            Assert.AreEqual(_actingUser.Email, log.UserEmail);
            StringAssert.Contains(log.Details, $"Confirm duplicate of item '{item1.Id}' and '{item2.Id}' in catalogue '{item1.Catalogue.Title}'.");
            
        }
        
        [TestMethod]
        public void DiscardDuplicate_ShouldLogAuditEntry()
        {
            // Arrange
            var catalogue = new Catalogue("titleaaa", "descripcion");
            _repo.Catalogues.Add(catalogue);
        
            var item1 = new Item ("Title1", "Description", catalogue, "BrandX", "ModelY", "CategoryZ");
            var item2 = new Item ("Title", "Description", catalogue, "BrandX", "ModelY", "CategoryZ");

            catalogue.Items.Add(item1);
            catalogue.Items.Add(item2);
            
            var pair1 = catalogue.CreatePairInfoForTests(item1, item2);

            catalogue.AddPairInfo(pair1);
            
            var catalogueDto = CatalogueDto.ToDto(catalogue);
            var dto = catalogueDto.Pairs.Find(p => p.IdA == item1.Id || p.IdB == item2.Id);

            
            // Act
            _service.DiscardDuplicate(catalogueDto, dto,  _actingUser.Email);

            // Assert
            var logs = _auditService.GetAll();
            Assert.AreEqual(1, logs.Count());
            var log = logs.First();
            Assert.AreEqual("Discarded duplicate", log.Action);
            Assert.AreEqual(_actingUser.Email, log.UserEmail);
            StringAssert.Contains(log.Details, $"Discarded duplicate of item '{item1.Id}' and '{item2.Id}' in catalogue '{item1.Catalogue.Title}'.");
            
        }
        
        [TestMethod]
        public void FusionCanonical_ShouldLogAuditEntry()
        {
            // Arrange
            var catalogue = new Catalogue("titleaaa", "descripcion");
            _repo.Catalogues.Add(catalogue);
        
            var item1 = new Item ("Title1", "Description Canonical", catalogue, "Brand");
            var item2 = new Item ("Title", "Description", catalogue, "Brand", "ModelY", "CategoryZ");

            catalogue.Items.Add(item1);
            catalogue.Items.Add(item2);
            ItemDto dto1 = ItemDto.ToDto(item1);

            Cluster cluster = new Cluster(item1, item2);
            catalogue.AddCluster(cluster);
            
            // Act
            _service.FusionCanonical(dto1, catalogue.Title, _actingUser.Email);

            // Assert
            var logs = _auditService.GetAll();
            Assert.AreEqual(1, logs.Count());
            var log = logs.First();
            Assert.AreEqual("Fusion members to canonical", log.Action);
            Assert.AreEqual(_actingUser.Email, log.UserEmail);
            StringAssert.Contains(log.Details,
                $"Fusioned members to canonical '{item1.Id}' updating if a field was empty to the longest present in the members:  Model: 'ModelY',  Category: 'CategoryZ'.");

        }
        
        
    }
}
