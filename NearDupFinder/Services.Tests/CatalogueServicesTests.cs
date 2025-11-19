using DocumentFormat.OpenXml.Wordprocessing;
using Domain;
using Microsoft.EntityFrameworkCore;
using Repository;
using Repository.Interfaces;
using Repository.SqlRepository;
using Services;
using Services.Audit;
using Services.DTOs;

namespace ServicesTests
{
    

    [TestClass]
    public class CatalogueServicesTests
    {


        private ICatalogueList _repo;
        private IUserList _userRepository;
        private CatalogueServices _service;
        private Catalogue _catalogue;
        private ItemDto _dto;
        private AuditService _auditService;
        private User _actingUser;
        private SqlContext _sqlContext;


        [TestInitialize]
        public void Setup()
        {
            var dbName = Guid.NewGuid().ToString();

            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            
            using (var initialContext = new SqlContext(options))
            {
                initialContext.Database.EnsureDeleted();
                var roles = new HashSet<string> { UserRoles.Admin, UserRoles.Supervisor };
                _actingUser = new User("actingUser", "surnema", "actingUser@mail.com", 
                    new DateTime(2004, 1, 1), "Passs456.", roles);
        
                var userRepo = new UserRepository(initialContext);
                userRepo.AddUser(_actingUser);
            }
            
            var auditContext = new SqlContext(options); 
            var auditLogRepo = new AuditLogRepository(auditContext);
            _auditService = new AuditService(auditLogRepo); 
          
            var catalogueContext = new SqlContext(options);
            _repo = new CatalogueRepository(catalogueContext);
            _userRepository = new UserRepository(catalogueContext); 
            
            _service = new CatalogueServices(_repo, _userRepository, _auditService);
            
            _catalogue = new Catalogue("_title", "descrip");
            _repo.AddCatalogue(_catalogue); 

            _dto = ItemDto.ToDto(new Item("Titulo", "Descripcion", _catalogue, 1, 1));
            
        }

        
        [TestMethod]
        public void CreateCatalogue_WhenIsValid_ShouldPersistAndReturnDto()
        {
            
            var dto = new CatalogueDto { Title = "Electrónica", Description = "General" };

            _service.CreateCatalogue(dto);
            var result = _repo.SearchCatalogue("Electrónica");

            Assert.AreEqual(2, _repo.Catalogues.Count);
            Assert.AreEqual("Electrónica", result.Title);
            Assert.AreEqual("General", result.Description);
        }
        
        [TestMethod]
        public void CreateCatalogue_WhenTitleIsInvalid_ShouldThrow()
        {
            
            var dto = new CatalogueDto { Title = "", Description = "General" };

            var ex = Assert.ThrowsException<ArgumentException>(() => _service.CreateCatalogue(dto));

            Assert.AreEqual(ex.Message, "Title cant be empty.");
            Assert.AreEqual(1, _repo.Catalogues.Count);
        }

        [TestMethod]
        public void CreateCatalogue_WhenAlreadyExists_ShouldThrowException()
        {
            var dto = new CatalogueDto { Title = "Celulares", Description = "Desc" };
            _service.CreateCatalogue(dto);

            var ex = Assert.ThrowsException<ArgumentException>(() => _service.CreateCatalogue(dto));

            Assert.AreEqual("Catalogue already exists in the database.", ex.Message);
            Assert.AreEqual(2, _repo.Catalogues.Count);
        }
        
        [TestMethod]
        public void CreateCatalogue_WhenDtoIsNull_ShouldThrowException()
        {
            CatalogueDto dto = null;

            var ex = Assert.ThrowsException<NullReferenceException>(() => _service.CreateCatalogue(dto));

            Assert.AreEqual("Catalogue to create cant be null.", ex.Message);
            Assert.AreEqual(1, _repo.Catalogues.Count);
        }

        [TestMethod]
        public void EditCatalogue_WhenExists_ShouldModifyValues()
        {
            
            var existing = new Catalogue("Electrónica", "Vieja descripción");
            _repo.AddCatalogue(existing);

            var dto = new CatalogueDto { Title = "Electrónica", Description = "Nueva descripción" };

            _service.EditCatalogue(dto, existing.Title);
            var result = _repo.SearchCatalogue("Electrónica");

            Assert.AreEqual("Nueva descripción", result.Description);
            Assert.AreEqual("Electrónica", result.Title);
        }

        [TestMethod]
        public void EditCatalogue_WhenNotFound_ShouldThrowException()
        {
            
            var dto = new CatalogueDto { Title = "Inexistente", Description = "No debería existir" };

            var ex = Assert.ThrowsException<NullReferenceException>(() => _service.EditCatalogue(dto, "NoExiste"));
            Assert.AreEqual("No catalogue exists with that title.", ex.Message);
        }

        [TestMethod]
        public void EditCatalogue_WhenDtoIsNull_ShouldThrowException()
        {
            
            CatalogueDto dto = null;

            var ex = Assert.ThrowsException<NullReferenceException>(() => _service.EditCatalogue(dto, "title"));
            Assert.AreEqual("Catalogue to edit cant be null.", ex.Message);
        }
        
        [TestMethod]
        public void DeleteCatalogue_WhenExists_ShouldDelete()
        {
            
            var existing = new Catalogue("Electrónica", "General");
            _repo.AddCatalogue(existing);
            var dto = new CatalogueDto { Title = "Electrónica" };

            _service.DeleteCatalogue(dto);

            Assert.AreEqual(1, _repo.Catalogues.Count);
            Assert.IsNull(_repo.SearchCatalogue("Electrónica"));
        }

        [TestMethod]
        public void DeleteCatalogue_WhenNotFound_ShouldThrowException()
        {
            
            var dto = new CatalogueDto { Title = "Inexistente", Description = "Una desc" };

            var ex = Assert.ThrowsException<NullReferenceException>(() => _service.DeleteCatalogue(dto));
            Assert.AreEqual(ex.Message, "Catalogue does not exist.");
        }
        
        [TestMethod]
        public void DeleteCatalogue_WhenDtoIsNull_ShouldThrowException()
        {
            
            CatalogueDto dto = null;

            var ex = Assert.ThrowsException<NullReferenceException>(() => _service.DeleteCatalogue(dto));
            Assert.AreEqual(ex.Message, "Catalogue to delete cant be null.");
        }

        [TestMethod]
        public void GetAllCatalogues_WhenRepositoryEmpty_ShouldReturnEmptyList()
        {
            

            var result = _service.GetAllCatalogues();

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Count);
        }

        [TestMethod]
        public void GetAllCatalogues_WhenRepositoryHasCatalogues_ShouldReturnAllAsDtos()
        {
            
            var cat1 = new Catalogue("Celulares", "Desc 1");
            var cat2 = new Catalogue("Computadoras", "Desc 2");
            _repo.AddCatalogue(cat1);
            _repo.AddCatalogue(cat2);

            var result = _service.GetAllCatalogues();

            Assert.AreEqual(3, result.Count);
            Assert.AreEqual("Celulares", result[1].Title);
            Assert.AreEqual("Computadoras", result[2].Title);
            Assert.AreEqual("Desc 1", result[1].Description);
            Assert.AreEqual("Desc 2", result[2].Description);
        }
            
        [TestMethod]
        public void GetAllPairInfos_WhenCatalogHasLessThanTwoItems_ShouldReturnEmptyList()
        {
            
            var cat = new Catalogue("Celulares", "Desc 1");
            cat.CreateItem("iPhone 13", "Apple iPhone 13 128GB", cat,1,1);
            _repo.AddCatalogue(cat);
            var catDto = CatalogueDto.ToDto(cat);

            var result = _service.GetAllPairInfos(catDto);

            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void GetAllPairInfos_WhenCatalogueHasPairs_ShouldReturnAllAsDtos()
        {
            var cat = new Catalogue("Celulares", "Desc 1");
            var item1 = new Item("iPhone 13", "Apple iPhone 13", cat,1,1, "Apple", "13", "Smartphone");
            var item2 = new Item("iPhone 13 128GB", "iPhone Apple 13 128", cat,1,1, "Apple", "13", "Smartphone");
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
            
            var cat = new Catalogue("Celulares", "Desc 1");
            var item1 = cat.CreateItem("iPhone 13", "Apple iPhone 13", cat,1,1, "Apple", "13", "Smartphone");
            var item2 = cat.CreateItem("iPhone 13 128GB", "iPhone Apple 13 128", cat,1,1, "Apple", "13", "Smartphone");
            var pair = cat.CreatePairInfoForTests(item1, item2);
            cat.AddPairInfo(pair);
            var catDto = CatalogueDto.ToDto(cat);

            var ex = Assert.ThrowsException<NullReferenceException>(() => _service.GetAllPairInfos(catDto));

            Assert.AreEqual("Catalogue does not exist in database.", ex.Message);
        }

        [TestMethod]
        public void ConfirmDuplicate_WhenItemsNotInAnyCluster_ShouldCreateNewCluster()
        {
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            var itemA = new Item("iPhone 13 1", "iPhone 13 con memoria 128GB", catalogue,1,1);
            var itemB =  new Item("iPhone 13 2", "iPhone 13 con memoria 128G", catalogue,1,1);
            
            ItemDto dto1 = ItemDto.ToDto(itemA);
            ItemDto dto2 = ItemDto.ToDto(itemB);
            
            _repo.AddCatalogue(catalogue);
            _service.CreateItem(dto1, _actingUser.Email);
            _service.CreateItem(dto2, _actingUser.Email);
            
            var trackedCat = _repo.SearchCatalogue(catalogue.Title);
            var trackedItem1 = trackedCat.Items.First(i => i.Title == "iPhone 13 1");
            var trackedItem2 = trackedCat.Items.First(i => i.Title == "iPhone 13 2");
           
            var pair1 = trackedCat.Pairs.Find(p => (p.IdA == trackedItem1.Id && p.IdB == trackedItem2.Id)||(p.IdA == trackedItem2.Id && p.IdB == trackedItem1.Id));
            var catalogueDto = CatalogueDto.ToDto(trackedCat);
            var pairDto1 = catalogueDto.Pairs.Find(p => p.IdA == pair1.IdA && p.IdB == pair1.IdB);
            
            
            _service.ConfirmDuplicate(catalogueDto, pairDto1, _actingUser.Email);

            Assert.AreEqual(1, catalogue.Clusters.Count);
            Assert.AreEqual(2, catalogue.Clusters.First().Members.Count);
        }

        [TestMethod]
        public void ConfirmDuplicate_WhenFirstItemAlreadyInCluster_ShouldAddSecondItem()
        {
            var catalogue = new Catalogue("title", "descripcion");
            
            catalogue.CreateItem("Title1", "Description1", catalogue,1,1, "BrandX1", "ModelY1", "CategoryZ1");
            catalogue.CreateItem("Title2", "Description2", catalogue,1,1, "BrandX2", "ModelY2", "CategoryZ2");
            catalogue.CreateItem("Title3", "Description3 Canonico", catalogue,1,1, "BrandX3", "ModelY3", "CategoryZ3");
            catalogue.CreateItem("Title4", "Description4", catalogue,1,1, "BrandX4", "ModelY4", "CategoryZ4");
            catalogue.CreateItem("Title5", "Description5 Canonico", catalogue,1,1, "BrandX5", "ModelY5", "CategoryZ5");
            _repo.AddCatalogue(catalogue);
                    
            var trackedCat = _repo.SearchCatalogue(catalogue.Title);
            
            var item1 = trackedCat.Items.First(i => i.Title == "Title1");
            var item2 = trackedCat.Items.First(i => i.Title == "Title2");
            var item3 = trackedCat.Items.First(i => i.Title == "Title3");
            var item4 = trackedCat.Items.First(i => i.Title == "Title4");
            var item5 = trackedCat.Items.First(i => i.Title == "Title5");
            
            var pair1 = catalogue.CreatePairInfoForTests(item1, item2);
            var pair2 = catalogue.CreatePairInfoForTests(item3, item1);
            var pair3 = catalogue.CreatePairInfoForTests(item4, item5);
            trackedCat.AddPairInfo(pair1);
            trackedCat.AddPairInfo(pair2);
            trackedCat.AddPairInfo(pair3);
            var pair1Dto = PairInfoDto.ToDto(pair1);
            var pair2Dto = PairInfoDto.ToDto(pair2);
            var pair3Dto = PairInfoDto.ToDto(pair3);
            

           
            
            CatalogueDto catDto = CatalogueDto.ToDto(trackedCat);

            //Act
            _service.ConfirmDuplicate(catDto, pair1Dto, _actingUser.Email);
            _service.ConfirmDuplicate(catDto, pair2Dto, _actingUser.Email);

            Assert.AreEqual(1, trackedCat.Clusters.Count);
            var cluster = trackedCat.Clusters.First();
            Assert.AreEqual(3, cluster.Members.Count);
        }

        [TestMethod]
        public void ConfirmDuplicate_WhenItemsAlreadyClustered_ShouldMergeThem()
        {
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            
        var itemA = new Item("iPhone 13 1", "iPhone 13 con memoria 128GB", catalogue,1,1);
            var itemB =  new Item("iPhone 13 2", "iPhone 13 con memoria 128G", catalogue,1,1);
            var itemC =  new Item("iPhone 13 3", "iPhone 13 con memoria 128G", catalogue,1,1);
            var itemD =  new Item("iphone 13 4", "iPhone 13 con memoria 128G", catalogue,1,1);
            
            ItemDto dto1 = ItemDto.ToDto(itemA);
            ItemDto dto2 = ItemDto.ToDto(itemB);
            ItemDto dto3 = ItemDto.ToDto(itemC);
            ItemDto dto4 = ItemDto.ToDto(itemD);
            _repo.AddCatalogue(catalogue);
            _service.CreateItem(dto1, _actingUser.Email);
            _service.CreateItem(dto2, _actingUser.Email);
            _service.CreateItem(dto3, _actingUser.Email);
            _service.CreateItem(dto4, _actingUser.Email);
            
            
            
            var trackedCat = _repo.SearchCatalogue(catalogue.Title);
            var trackedItem1 = trackedCat.Items.First(i => i.Title == "iPhone 13 1");
            var trackedItem2 = trackedCat.Items.First(i => i.Title == "iPhone 13 2");
            var trackedItem3 = trackedCat.Items.First(i => i.Title == "iPhone 13 3");
            var trackedItem4 = trackedCat.Items.First(i => i.Title == "iphone 13 4");
            
            var pair1 = trackedCat.Pairs.Find(p => (p.IdA == trackedItem1.Id && p.IdB == trackedItem2.Id)||(p.IdA == trackedItem2.Id && p.IdB == trackedItem1.Id));
            var pair2 = trackedCat.Pairs.Find(p => (p.IdA == trackedItem3.Id && p.IdB == trackedItem4.Id)||(p.IdA == trackedItem4.Id && p.IdB == trackedItem3.Id));
            
            var catalogueDto = CatalogueDto.ToDto(trackedCat);
            var pairDto1 = catalogueDto.Pairs.Find(p => p.IdA == pair1.IdA && p.IdB == pair1.IdB);
            var pairDto2 = catalogueDto.Pairs.Find(p => p.IdA == pair2.IdA && p.IdB == pair2.IdB);
            
            
            _service.ConfirmDuplicate(catalogueDto, pairDto1, _actingUser.Email);
            _service.ConfirmDuplicate(catalogueDto, pairDto2, _actingUser.Email);
            
            var pairDto3 =  catalogueDto.Pairs.Find(p => p!=pairDto1 && p!= pairDto2);
            _service.ConfirmDuplicate(catalogueDto, pairDto3, _actingUser.Email);

            Assert.AreEqual(1, catalogue.Clusters.Count);
            var cluster = catalogue.Clusters.First();
            Assert.AreEqual(4, cluster.Members.Count);
        }

        [TestMethod]
        public void ConfirmDuplicate_WhenItemsInSameCluster_ShouldThrowException()
        {
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            var itemA = new Item("iPhone 13 1", "iPhone 13 con memoria 128GB", catalogue,1,1);
            var itemB =  new Item("iPhone 13 2", "iPhone 13 con memoria 128G", catalogue,1,1);
            
            ItemDto dto1 = ItemDto.ToDto(itemA);
            ItemDto dto2 = ItemDto.ToDto(itemB);
            
            _repo.AddCatalogue(catalogue);
            _service.CreateItem(dto1, _actingUser.Email);
            _service.CreateItem(dto2, _actingUser.Email);
            
            var trackedCat = _repo.SearchCatalogue(catalogue.Title);
            var trackedItem1 = trackedCat.Items.First(i => i.Title == "iPhone 13 1");
            var trackedItem2 = trackedCat.Items.First(i => i.Title == "iPhone 13 2");
           
            var pair1 = trackedCat.Pairs.Find(p => (p.IdA == trackedItem1.Id && p.IdB == trackedItem2.Id)||(p.IdA == trackedItem2.Id && p.IdB == trackedItem1.Id));
            var catalogueDto = CatalogueDto.ToDto(trackedCat);
            var pairDto1 = catalogueDto.Pairs.Find(p => p.IdA == pair1.IdA && p.IdB == pair1.IdB);
            
            
            _service.ConfirmDuplicate(catalogueDto, pairDto1, _actingUser.Email);
            
            var ex = Assert.ThrowsException<ArgumentException>(() => _service.ConfirmDuplicate(catalogueDto, pairDto1, _actingUser.Email));

            Assert.AreEqual("Pair does not belong to catalogue.", ex.Message);
            
        }

        [TestMethod]
        public void DiscardDuplicate_WhenPairExists_ShouldRemoveItFromCatalogue()
        {
            
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            var itemA = new Item ("iPhone 13", "iPhone 13 con memoria 128GB", catalogue,1,1, "Apple", "13");
            var itemB = new Item ("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue,1,1, "Apple", "13");
            var pair = catalogue.CreatePairInfoForTests(itemA, itemB);
            catalogue.AddPairInfo(pair);
            _repo.AddCatalogue(catalogue);
            var catDto = CatalogueDto.ToDto(catalogue);
            var pairDto = PairInfoDto.ToDto(pair);

            _service.DiscardDuplicate(catDto, pairDto, _actingUser.Email);

            Assert.AreEqual(0, catalogue.Pairs.Count);
        }

        [TestMethod]
        public void DiscardDuplicate_WhenPairDoesNotExist_ShouldThrow()
        {
            
            var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
            var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue,1,1, "Apple", "13");
            var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue,1,1, "Apple", "13");
            _repo.AddCatalogue(catalogue);
            catalogue.Items.Add(itemA);
            catalogue.Items.Add(itemB);
            var catDto = CatalogueDto.ToDto(catalogue);
            var pair = new PairInfo(itemA.Id, itemB.Id);
            var pairDto = PairInfoDto.ToDto(pair);

            var ex = Assert.ThrowsException<ArgumentException>(() => _service.DiscardDuplicate(catDto, pairDto, _actingUser.Email));

            Assert.AreEqual("Pair does not belong to catalogue.", ex.Message);
        }
        
        
        [TestMethod]
        public void AddItem_WhenValidItem_ShouldBeAddedToCatalogue()
        {
            var catalogue = new Catalogue("Test Catalogue", "Descripción");
            var item = new Item("Titulo", "Descripcion", catalogue,1,1);
            catalogue.AddItem(item);

            CollectionAssert.AreEqual(new List<Item> { item }, catalogue.Items);
        }
       
        [TestMethod]
        public void DeleteItem_WhenItemExists_ShouldDeleteItem()
        {
            var catalogue = new Catalogue("Test Catalogue", "Descripción");
            var item1 = new Item("t1", "d1", catalogue,1,1);
            var item2 = new Item("t2", "d2", catalogue,1,1);
            catalogue.AddItem(item1);
            catalogue.AddItem(item2);

            catalogue.DeleteItem(item1.Id);

            
            Assert.AreEqual(1, catalogue.Items.Count);
        }
        
        [TestMethod]
        public void GetAll_ShouldReturnAllItemsFromRepository()
        {
            // Arrange
            
            var catalogue = new Catalogue("Test Catalogue", "Descripción");
            _repo.AddCatalogue(catalogue);

            var item1 = new Item("t1", "d1", catalogue,1,1);
            var item2 = new Item("t2", "d2", catalogue,1,1);
            catalogue.AddItem(item1);
            catalogue.AddItem(item2);

            // Act
            var result = _service.GetItemsFromCatalogue(catalogue.Title);

            // Assert
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual(item1.Title, result[0].Title);
            Assert.AreEqual(item2.Title, result[1].Title);
            Assert.AreEqual(item1.Description, result[0].Description);
            Assert.AreEqual(item2.Description, result[1].Description);
        }

        
        [TestMethod]
        public void CreateItem_WhenValidParameters_ShouldAddItemToCatalogue()
        {
            
            var catalogue = new Catalogue("Test Catalogue", "Descripción");
            _repo.AddCatalogue(catalogue);
            var item = catalogue.CreateItem("Titulo", "Descripcion", catalogue,1,1);
            var dto = ItemDto.ToDto(item);

            var createdItem = _service.CreateItem(dto, _actingUser.Email);

            Assert.IsNotNull(createdItem);
            Assert.AreEqual(dto.Title, createdItem.Title);
            Assert.AreEqual(dto.Description, createdItem.Description);
            CollectionAssert.Contains(catalogue.Items, createdItem);
        }

        [TestMethod]
        public void EditItem_WhenItemExists_ShouldUpdateFields()
        {
            
            var catalogue = new Catalogue("Test Catalogue", "Descripción");
            var item = new Item("TituloOriginal", "DescripcionOriginal", catalogue,1,1, "brand");
            var dto = ItemDto.ToDto(item);
            _repo.AddCatalogue(catalogue);
            _service.CreateItem(dto, _actingUser.Email);
            
            dto.Title = "Nuevo";
            dto.Description = "Nueva desc";
            dto.Brand = null;
            dto.Id = 1;
            
            var editedItem = _service.EditItem(dto, catalogue.Title, _actingUser.Email);
            
            var trackedCat = _repo.SearchCatalogue(catalogue.Title);
            var trackedItem = trackedCat.Items.First(i => i.Title == "Nuevo");

            Assert.AreEqual(dto.Title, editedItem.Title);
            Assert.AreEqual(dto.Description, editedItem.Description);
            Assert.AreEqual(dto.Title, catalogue.SearchItem(trackedItem.Id).Title);
            Assert.AreEqual(dto.Description, catalogue.SearchItem(trackedItem.Id).Description);
            Assert.AreEqual(null, catalogue.SearchItem(trackedItem.Id).Brand);
        }
        
    
        [TestMethod]
        public void GetAllClusterDto_WhenGivenAListOfClustersAndCatalogueTitle_ShouldReturnMappedDtos()
        {
            // Arrange
            var catalogue = new Catalogue("titleee", "desc");
            catalogue.CreateItem("Title1", "Description1", catalogue,1,1, "BrandX1", "ModelY1", "CategoryZ1");
            catalogue.CreateItem("Title2", "Description2", catalogue,1,1, "BrandX2", "ModelY2", "CategoryZ2");
            catalogue.CreateItem("Title3", "Description3 Canonico", catalogue,1,1, "BrandX3", "ModelY3", "CategoryZ3");
            catalogue.CreateItem("Title4", "Description4", catalogue,1,1, "BrandX4", "ModelY4", "CategoryZ4");
            catalogue.CreateItem("Title5", "Description5 Canonico", catalogue,1,1, "BrandX5", "ModelY5", "CategoryZ5");
            _repo.AddCatalogue(catalogue);
                    
            var trackedCat = _repo.SearchCatalogue(catalogue.Title);
            
            var item1 = trackedCat.Items.First(i => i.Title == "Title1");
            var item2 = trackedCat.Items.First(i => i.Title == "Title2");
            var item3 = trackedCat.Items.First(i => i.Title == "Title3");
            var item4 = trackedCat.Items.First(i => i.Title == "Title4");
            var item5 = trackedCat.Items.First(i => i.Title == "Title5");
            
            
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
            Item item =new Item( "Titulo", "Descripcion", _catalogue,1,1);
            _catalogue.AddItem(item);
            Item otherItem = new Item("OtherTitle", "O", _catalogue,1,1, "BrandY", "ModelY", "CategoryY");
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
            
            catalogue.CreateItem("Title1", "Description1", catalogue,1,1, "BrandX1", "ModelY1", "CategoryZ1");
            catalogue.CreateItem("Title2", "Description2", catalogue,1,1, "BrandX2", "ModelY2", "CategoryZ2");
            catalogue.CreateItem("Title3", "Description3 Canonico", catalogue,1,1, "BrandX3", "ModelY3", "CategoryZ3");
            catalogue.CreateItem("Title4", "Description4", catalogue,1,1, "BrandX4", "ModelY4", "CategoryZ4");
            catalogue.CreateItem("Title5", "Description5 Canonico", catalogue,1,1, "BrandX5", "ModelY5", "CategoryZ5");
            _repo.AddCatalogue(catalogue);
                    
            var trackedCat = _repo.SearchCatalogue(catalogue.Title);
            
            var item1 = trackedCat.Items.First(i => i.Title == "Title1");
            var item2 = trackedCat.Items.First(i => i.Title == "Title2");
            var item3 = trackedCat.Items.First(i => i.Title == "Title3");
            var item4 = trackedCat.Items.First(i => i.Title == "Title4");
            var item5 = trackedCat.Items.First(i => i.Title == "Title5");
            
            var pair1 = trackedCat.CreatePairInfoForTests(item1, item2);
            var pair2 = trackedCat.CreatePairInfoForTests(item3, item1);
            var pair3 = trackedCat.CreatePairInfoForTests(item4, item5);
            trackedCat.AddPairInfo(pair1);
            trackedCat.AddPairInfo(pair2);
            trackedCat.AddPairInfo(pair3);
            
            _repo.UpdateCatalogue(trackedCat); 
            trackedCat = _repo.SearchCatalogue(catalogue.Title); 
            
            CatalogueDto catDto = CatalogueDto.ToDto(trackedCat);
            
            // Act
            var dtoToConfirm = catDto.Pairs.Find(p => 
                (p.IdA == item1.Id && p.IdB == item2.Id) || 
                (p.IdA == item2.Id && p.IdB == item1.Id)
            );
            
            _service.ConfirmDuplicate(catDto, dtoToConfirm, _actingUser.Email);
            var finalCatalogue = _repo.SearchCatalogue(catalogue.Title);

            // Assert
            Assert.AreEqual(2, finalCatalogue.Pairs.Count);
            Assert.IsTrue(finalCatalogue.Pairs.Contains(pair2));
            Assert.IsTrue(finalCatalogue.Pairs.Contains(pair3));
        }
        
        [TestMethod]
        public void SearchCatalogueDto_WhenCatalogueExists_ShouldReturnDto()
        {
            // Arrange
            
            var catalogue = new Catalogue("Celulares", "Descripción general");
            _repo.AddCatalogue(catalogue);

            // Act
            var result = _service.SearchCatalogueDto("Celulares");

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("Celulares", result.Title);
            Assert.AreEqual("Descripción general", result.Description);
        }

        [TestMethod]
        public void SearchCatalogueDto_WhenCatalogueDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            

            // Act
            var result = _service.SearchCatalogueDto("Inexistente");

            // Assert
            Assert.IsNull(result);
        }

        [TestMethod]
        public void FilterCatalogues_WhenTextMatchesTitle_ShouldReturnMatching()
        {
            // Arrange
            _repo.AddCatalogue(new Catalogue("Electrónica", "Celulares y accesorios"));
            _repo.AddCatalogue(new Catalogue("Hogar", "Cocina y electrodomésticos"));
            _repo.AddCatalogue(new Catalogue("Deportes", "Artículos de gimnasio"));

            // Act
            var result = _service.FilterCatalogues("electrónica");

            // Assert
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Electrónica", result[0].Title);
        }
        
        [TestMethod]
        public void FilterCatalogues_WhenTextMatchesDescription_ShouldReturnMatching()
        {
            // Arrange
            _repo.AddCatalogue(new Catalogue("Electrónica", "Celulares y accesorios"));
            _repo.AddCatalogue(new Catalogue("Hogar", "Cocina y electrodomésticos"));
            _repo.AddCatalogue(new Catalogue("Deportes", "Artículos de gimnasio"));

            // Act
            var result = _service.FilterCatalogues("cocina");

            // Assert
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Hogar", result[0].Title);
        }
        
        [TestMethod]
        public void FilterCatalogues_WhenEmptyText_ShouldReturnAll()
        {
            // Arrange
            _repo.AddCatalogue(new Catalogue("Electrónica", "Celulares y accesorios"));
            _repo.AddCatalogue(new Catalogue("Hogar", "Cocina y electrodomésticos"));
            _repo.AddCatalogue(new Catalogue("Deportes", "Artículos de gimnasio"));

            // Act
            var result = _service.FilterCatalogues("");

            // Assert
            Assert.AreEqual(4, result.Count); // incluye el catálogo de Setup()
        }
        
        [TestMethod]
        public void FilterCatalogues_ShouldBeCaseInsensitive_AndIgnoreAccents()
        {
            // Arrange
            _repo.AddCatalogue(new Catalogue("Electrónica", "Celulares y accesorios"));
            _repo.AddCatalogue(new Catalogue("Hogar", "Cocina y electrodomésticos"));
            _repo.AddCatalogue(new Catalogue("Deportes", "Artículos de gimnasio"));

            // Act
            var result = _service.FilterCatalogues("electronica");

            // Assert
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Electrónica", result[0].Title);
        }
        
        [TestMethod]
        public void FilterItems_WhenMatchesCategoryAndTitle_ShouldReturnCorrectItems()
        {
            var cat = new Catalogue("Celulares", "Desc");
            _repo.AddCatalogue(cat);
        
            cat.CreateItem("iPhone 13", "Apple", cat,1,1, "Apple", "13", "Smartphone");
            cat.CreateItem("Samsung TV", "Televisor", cat,1,1, "Samsung", "Q60", "TV");
        
            var result = _service.FilterItems("iphone", "Smartphone");
        
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("iPhone 13", result[0].Title);
        }

        
        [TestMethod]
        public void SearchCatalogueDto_WhenTitleIsEmpty_ShouldThrowException()
        {
            

            var ex = Assert.ThrowsException<ArgumentException>(() => _service.SearchCatalogueDto(""));
            Assert.AreEqual("Title cant be empty or null.", ex.Message);
        }

        [TestMethod]
        public void GetAllItemsFromAllCatalogues_ShouldReturnItemsFromAllCatalogues()
        {
            
            var cat1 = new Catalogue("Cat1", "Desc1");
            var cat2 = new Catalogue("Cat2", "Desc2");
            _repo.AddCatalogue(cat1);
            _repo.AddCatalogue(cat2);
    
            cat1.CreateItem("ItemA", "DescA", cat1,1,1);
            cat2.CreateItem("ItemB", "DescB", cat2,1,1);

            var all = _service.GetAllItemsFromAllCatalogues();

            Assert.AreEqual(2, all.Count);
            Assert.IsTrue(all.Any(i => i.Title == "ItemA"));
            Assert.IsTrue(all.Any(i => i.Title == "ItemB"));
        }

                [TestMethod]
        public void CreateItem_ShouldLogAuditEntry()
        {
            // Arrange
            Item item = new Item("title", "descripcion", _catalogue,1,1);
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
            Item item = new Item("title", "descripcion", _catalogue,1,1);
            _catalogue.Items.Add(item);
            _repo.UpdateCatalogue(_catalogue);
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
            Item item = new Item("title", "descripcion", _catalogue,1,1);
            ItemDto dto = ItemDto.ToDto(item);
            _service.CreateItem(dto, _actingUser.Email);
            
            // Act
            _service.DeleteItem(1, _catalogue.Title, _actingUser.Email);

            // Assert
            var logs = _auditService.GetAll();
            bool specificLogExists = logs.Any(log => 
                log.Action == "Delete Item" &&
                log.UserEmail == _actingUser.Email && 
                log.Details == $"Item '1' in catalogue '{_catalogue.Title}' has been deleted."
            );
            Assert.IsTrue(specificLogExists);
        }

        [TestMethod]
        public void DuplicateDetected_ShouldLogAuditEntry()
        {
            // Arrange
            Item item1 = new Item("title", "descripcion", _catalogue,1,1, "b", "m", "c");
            Item item2 = new Item("title a", "descripcion a", _catalogue,1,1, "b", "m", "c");
            ItemDto dto1 = ItemDto.ToDto(item1);
            ItemDto dto2 = ItemDto.ToDto(item2);

            // Act
            _service.CreateItem(dto1, _actingUser.Email);
            _service.CreateItem(dto2, _actingUser.Email);

            // Assert
            var logs = _auditService.GetAll();
            Assert.AreEqual(4, logs.Count());
            var log = logs.ElementAt(3);
            Assert.AreEqual("Duplicate detected", log.Action);
            Assert.AreEqual(_actingUser.Email, log.UserEmail);
        }

        [TestMethod]
        public void ConfirmDuplicate_ShouldLogAuditEntry()
        {
            var catalogue = new Catalogue("titleaaaa", "descripcion");
            _repo.AddCatalogue(catalogue);
            Item item1 = new Item("title", "descripcion", catalogue,1,1, "b", "m", "c");
            Item item2 = new Item("title 1", "descripcion", catalogue,1,1, "b", "m", "c");
            ItemDto dto1 = ItemDto.ToDto(item1);
            ItemDto dto2 = ItemDto.ToDto(item2);

            _service.CreateItem(dto1, _actingUser.Email);
            _service.CreateItem(dto2, _actingUser.Email);
            
            var trackedCat = _repo.SearchCatalogue(catalogue.Title);
            var trackedItem1 = trackedCat.Items.First(i => i.Title == "title");
            
            
            var pair = trackedCat.Pairs.Find(p => p.IdA == trackedItem1.Id || p.IdB == trackedItem1.Id);
    
            
            Assert.IsNotNull(pair, "No se encontró el par esperado en la colección del catálogo.");
    
            
            var catalogueDto = CatalogueDto.ToDto(trackedCat);
            var pairDto = catalogueDto.Pairs.Find(p => p.IdA == pair.IdA && p.IdB == pair.IdB);

            //  Act
            
            _service.ConfirmDuplicate(catalogueDto, pairDto, _actingUser.Email);

            var logs = _auditService.GetAll();
            bool specificLogExists = logs.Any(log => 
                log.Action == "Confirmed duplicate"
            );

            Assert.IsTrue(specificLogExists);
        }

        [TestMethod]
        public void DiscardDuplicate_ShouldLogAuditEntry()
        {
            var catalogue = new Catalogue("titleaaa", "descripcion");
            _repo.AddCatalogue(catalogue);
            var item1 = new Item("Title1", "Description", catalogue,1,1, "BrandX", "ModelY", "CategoryZ");
            var item2 = new Item("Title", "Description", catalogue,1,1, "BrandX", "ModelY", "CategoryZ");
            catalogue.Items.Add(item1);
            catalogue.Items.Add(item2);
            var pair1 = catalogue.CreatePairInfoForTests(item1, item2);
            catalogue.AddPairInfo(pair1);
            var catalogueDto = CatalogueDto.ToDto(catalogue);
            var dto = catalogueDto.Pairs.Find(p => p.IdA == item1.Id || p.IdB == item2.Id);

            _service.DiscardDuplicate(catalogueDto, dto, _actingUser.Email);

            var logs = _auditService.GetAll();
            Assert.AreEqual(1, logs.Count());
            var log = logs.First();
            Assert.AreEqual("Discarded duplicate", log.Action);
            Assert.AreEqual(_actingUser.Email, log.UserEmail);
        }

        [TestMethod]
        public void FusionCanonical_ShouldLogAuditEntry()
        {
            var catalogue = new Catalogue("titleaaa", "descripcion");
            _repo.AddCatalogue(catalogue);
            var item1 = new Item("Title1", "Description Canonical", catalogue,1,1, "Brand");
            var item2 = new Item("Title", "Description", catalogue,1,1, "Brand", "ModelY", "CategoryZ");
            catalogue.Items.Add(item1);
            catalogue.Items.Add(item2);
            Cluster cluster = new Cluster(item1, item2);
            catalogue.AddCluster(cluster);
            _repo.UpdateCatalogue(_catalogue);
            ItemDto dto1 = ItemDto.ToDto(item1);

            _service.FusionCanonical(dto1, catalogue.Title, _actingUser.Email);
            var logs = _auditService.GetAll();
            Assert.AreEqual(1, logs.Count());
            var log = logs.First();
            Assert.AreEqual("Fusion members to canonical", log.Action);
            Assert.AreEqual(_actingUser.Email, log.UserEmail);
            StringAssert.Contains(log.Details,
                $"Fusioned members to canonical '{item1.Id}' updating if a field was empty to the longest present in the members: Model: 'ModelY', Category: 'CategoryZ'.");
        }

        [TestMethod]
        public void SearchClusterDtoWithCanonicalId_ShouldReturnClusterDto()
        {
           
            _catalogue.CreateItem("Title1", "Description Canonical", _catalogue,1,1, "Brand");
            _catalogue.CreateItem("Title", "Description", _catalogue,1,1, "Brand", "ModelY", "CategoryZ");

            var trackedCat = _repo.SearchCatalogue(_catalogue.Title);
            var item1 = trackedCat.Items.First(i => i.Title == "Title1");
            var item2 = trackedCat.Items.First(i => i.Title == "Title");
            Cluster cluster = new Cluster(item1, item2);
            trackedCat.AddCluster(cluster);
            ItemDto dto1 = ItemDto.ToDto(item1);

            ClusterDto clusterDto = ClusterDto.ToDto(cluster); 
                ClusterDto result = _service.SearchClusterDtoWithCanonicalId(_catalogue.Title, item1.Id);
            
            Assert.AreEqual(result.Canonical.Id, clusterDto.Canonical.Id);
           
        }
       
        [TestMethod]
        public void ReserveItem_ShouldReserveItem()
        {
            _catalogue.CreateItem("Title1", "Description Canonical", _catalogue,1,1, "Brand");
            _catalogue.CreateItem("Title", "Description", _catalogue,1,2, "Brand", "ModelY", "CategoryZ");
            
            var item1 = _catalogue.Items.First(i => i.Title == "Title1");
            var item2 = _catalogue.Items.First(i => i.Title == "Title");
            Cluster cluster = new Cluster(item1, item2);
            _catalogue.AddCluster(cluster);
            _repo.UpdateCatalogue(_catalogue);
            
            _service.ReserveItem(item1.Id, 1, _catalogue.Title);
            
            Assert.AreEqual(2, cluster.Stock);
            Assert.AreEqual(0, item1.Stock);
           
        }
        
        [TestMethod]
        public void CreateItem_ShouldAssignCreatorToItem()
        {
            // Arrange
            var roles = new HashSet<string> {UserRoles.Supervisor };

            var catalogue = new Catalogue("CatTest", "Desc");
            _repo.AddCatalogue(catalogue);

            var dto = new ItemDto
            {
                CatalogueTitle = "CatTest",
                Title = "Producto X",
                Description = "Descripción del producto",
                Price = 100,
                Stock = 10
            };

            // Act
            var item = _service.CreateItem(dto, _actingUser.Email);

            // Assert
            Assert.IsNotNull(item.CreatedBy);
            Assert.AreEqual(_actingUser.Email, item.CreatedBy.Email);
            Assert.AreEqual(_actingUser.Id, item.CreatedBy.Id);
        }
        
        [TestMethod]
        public void EvaluateStockThreshold_WhenStockBelowThreshold_ShouldCreateNotification()
        {
            // Arrange
            var item = new Item("Mouse", "Gamer", _catalogue, price: 100, stock: 3)
            {
                StockUmbral = 5,
                CreatedBy = _actingUser
            };
            _catalogue.AddItem(item);

            // Act
            _service.EvaluateStockThreshold(_catalogue.Title, item.Id);

            // Assert
            var notification = _actingUser.Notifications.FirstOrDefault();
            Assert.IsNotNull(notification, "Debería haberse creado una notificación.");
            Assert.AreEqual(item, notification.Item);
            Assert.AreEqual(_actingUser, notification.User);
        }

        [TestMethod]
        public void EvaluateStockThreshold_WhenStockEqualsThreshold_ShouldNotCreateNotification()
        {
            var item = new Item("Mouse", "Gamer", _catalogue, price: 100, stock: 3)
            {
                StockUmbral = 3,
                CreatedBy = _actingUser
            };
            _catalogue.AddItem(item);

            _service.EvaluateStockThreshold(_catalogue.Title, item.Id);

            Assert.AreEqual(0, _actingUser.Notifications.Count);
        }
        
        [TestMethod]
        public void EvaluateStockThreshold_WhenItemHasNoCreator_ShouldThrowException()
        {
            var item = new Item("Monitor", "4K", _catalogue, price: 100, stock: 2)
            {
                StockUmbral = 5
            };
            _catalogue.AddItem(item);

            var ex = Assert.ThrowsException<NullReferenceException>(
                () => _service.EvaluateStockThreshold(_catalogue.Title, item.Id));

            Assert.AreEqual("No author recorded for the item.", ex.Message);
        }
        
        [TestMethod]
        public void SearchClusterDtoWithCanonicalId_ReturnsClusterDto_WhenClusterExists()
        {
            Item item1 = new Item("title 1", "descripcion", _catalogue,1,1);
            item1.Id = 1;
            ItemDto dto1 = ItemDto.ToDto(item1);
            Item item2 = new Item("title 2", "descripcion", _catalogue,1,1);
            item2.Id = 2;
            ItemDto dto2 = ItemDto.ToDto(item2);
            

           
            // Act
            _service.CreateItem(dto1, _actingUser.Email);
            _service.CreateItem(dto2, _actingUser.Email);
            
            var trackedCat = _repo.SearchCatalogue(_catalogue.Title);
            var trackedItem1 = trackedCat.Items.First(i => i.Title == "title 1");
            var trackedItem2 = trackedCat.Items.First(i => i.Title == "title 2");
           
            var pair1 = trackedCat.Pairs.Find(p => (p.IdA == trackedItem1.Id && p.IdB == trackedItem2.Id)||(p.IdA == trackedItem2.Id && p.IdB == trackedItem1.Id));
            var catalogueDto = CatalogueDto.ToDto(trackedCat);
            var pairDto1 = catalogueDto.Pairs.Find(p => p.IdA == pair1.IdA && p.IdB == pair1.IdB);
            
            
            _service.ConfirmDuplicate(catalogueDto, pairDto1, _actingUser.Email);


            // Act
            var result = _service.SearchClusterDtoWithCanonicalId(_catalogue.Title, 1);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("title 1", result.Canonical.Title);

            Assert.AreEqual(2, result.Items.Count);
        }

        [TestMethod]
        public void SearchClusterDtoWithCanonicalId_WhenClusterDoesNotExist_ShouldReturnNull()
        {
            // Arrange
            Item item1 = new Item("title 1", "descripcion", _catalogue, 1, 1);
            item1.Id = 1;
            ItemDto dto1 = ItemDto.ToDto(item1);

            Item item2 = new Item("title 2", "descripcion", _catalogue, 1, 1);
            item2.Id = 2;
            ItemDto dto2 = ItemDto.ToDto(item2);

             
            _service.CreateItem(dto1, _actingUser.Email);
            _service.CreateItem(dto2, _actingUser.Email);

            var trackedCat = _repo.SearchCatalogue(_catalogue.Title);
            var trackedItem1 = trackedCat.Items.First(i => i.Title == "title 1");
            var trackedItem2 = trackedCat.Items.First(i => i.Title == "title 2");

            
            var pair1 = trackedCat.Pairs.Find(p =>
                (p.IdA == trackedItem1.Id && p.IdB == trackedItem2.Id) ||
                (p.IdA == trackedItem2.Id && p.IdB == trackedItem1.Id));

            var catalogueDto = CatalogueDto.ToDto(trackedCat);
            var pairDto1 = catalogueDto.Pairs.Find(p => p.IdA == pair1.IdA && p.IdB == pair1.IdB);

            
            _service.ConfirmDuplicate(catalogueDto, pairDto1, _actingUser.Email);

            // Act
            // Assert
            var ex = Assert.ThrowsException<NullReferenceException>(() =>  _service.SearchClusterDtoWithCanonicalId(_catalogue.Title, 99));

            Assert.AreEqual(ex.Message, "CanonicId is not a canonic member.");
        }
        
        [TestMethod]
        public void SearchItem_WhenItemExists_ReturnsItemDto()
        {
            // Arrange
            Item item1 = new Item("title 1", "descripcion", _catalogue, 1, 1);
            item1.Id = 1;
            ItemDto dto1 = ItemDto.ToDto(item1);
            
            _service.CreateItem(dto1, _actingUser.Email);

            // Act
            var result = _service.SearchItem(1);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.Id);
            Assert.AreEqual("title 1", result.Title);
        }
        
        [TestMethod]
        public void SearchItem_WhenItemDoesNotExist_ReturnsNull()
        {
            // Arrange

            // Act
              // Assert
            var ex = Assert.ThrowsException<NullReferenceException>(() =>  _service.SearchItem(99));
            
                        Assert.AreEqual(ex.Message, "Object reference not set to an instance of an object.");
                        
        }

        [TestMethod]
        public void GetPairInfo_WhenPairExists_ReturnsPairInfo()
        {
            // Arrange
            Item item1 = new Item("title 1", "descripcion", _catalogue, 1, 1);
            item1.Id = 1;
            Item item2 = new Item("title 2", "descripcion", _catalogue, 1, 1);
            item2.Id = 2;
            
            _service.CreateItem(ItemDto.ToDto(item1), _actingUser.Email);
            _service.CreateItem(ItemDto.ToDto(item2), _actingUser.Email);

            
            var trackedCat = _repo.SearchCatalogue(_catalogue.Title);

            
            var trackedItem1 = trackedCat.Items.First(i => i.Title == "title 1");
            var trackedItem2 = trackedCat.Items.First(i => i.Title == "title 2");

            var catalogueDto = CatalogueDto.ToDto(trackedCat);

            // Act
            var result = _service.GetPairInfo(catalogueDto, trackedItem1.Id, trackedItem2.Id);

            // Assert
            Assert.IsNotNull(result, "Expected PairInfoDto but got null.");
            Assert.AreEqual(trackedItem1.Id, result.IdA);
            Assert.AreEqual(trackedItem2.Id, result.IdB);
        }
        
        [TestMethod]
        public void GetPairInfo_WhenPairDoesNotExist_ThrowsException_()
        {
            // Arrange
            Item item1 = new Item("title 1", "descripcion", _catalogue, 1, 1);
            item1.Id = 1;

            _service.CreateItem(ItemDto.ToDto(item1), _actingUser.Email);

            var trackedCat = _repo.SearchCatalogue(_catalogue.Title);
            var catalogueDto = CatalogueDto.ToDto(trackedCat);

            // Act + Assert
           
            Assert.IsNull( _service.GetPairInfo(catalogueDto, 1, 99));
        }

        [TestMethod]
        public void ItemDtoState_WhenItemIsClustered_ReturnsInCluster()
        {
            // Arrange
            Item item1 = new Item("title 1", "descripcion", _catalogue, 1, 1) { Id = 1 };
            Item item2 = new Item("title 2", "descripcion", _catalogue, 1, 1) { Id = 2 };

            _service.CreateItem(ItemDto.ToDto(item1), _actingUser.Email);
            _service.CreateItem(ItemDto.ToDto(item2), _actingUser.Email);

            var trackedCat = _repo.SearchCatalogue(_catalogue.Title);
            
            var catDto = CatalogueDto.ToDto(trackedCat);

            var pair = catDto.Pairs.First(p =>
                (p.IdA == 1 && p.IdB == 2) ||
                (p.IdA == 2 && p.IdB == 1));
            
            _service.ConfirmDuplicate(catDto, pair, _actingUser.Email);

            // Act
            string state = _service.ItemDtoState(1, _catalogue.Title);

            // Assert
            Assert.AreEqual("In cluster", state);
        }

        [TestMethod]
        public void ItemDtoState_WhenItemIsAlone_ReturnsNoDuplicateCandidates()
        {
            // Arrange
            Item item1 = new Item("title solo", "desc", _catalogue, 1, 1) { Id = 1 };

            _service.CreateItem(ItemDto.ToDto(item1), _actingUser.Email);

            // Act
            string state = _service.ItemDtoState(1, _catalogue.Title);

            // Assert
            Assert.AreEqual("No duplicate candidates", state);
        }

        [TestMethod]
        public void ItemDtoState_WhenItemHasUnconfirmedDuplicate_ReturnsWithDuplicateCandidates()
        {
            // Arrange
            Item item1 = new Item("title 1", "desc", _catalogue, 1, 1) { Id = 1 };
            Item item2 = new Item("title 2", "desc", _catalogue, 1, 1) { Id = 2 };

            _service.CreateItem(ItemDto.ToDto(item1), _actingUser.Email);
            _service.CreateItem(ItemDto.ToDto(item2), _actingUser.Email);

            var trackedCat = _repo.SearchCatalogue(_catalogue.Title);
            var trackedPair = trackedCat.Pairs.First(p =>
                (p.IdA == 1 && p.IdB == 2) ||
                (p.IdA == 2 && p.IdB == 1));

            // Act
            string state = _service.ItemDtoState(1, _catalogue.Title);

            // Assert
            Assert.AreEqual("With duplicate candidates", state);
        }
        
        [TestMethod]
        public void AssignUmbralCreator_ShouldAssignUserCorrectly()
        {
            var item = new Item("Titulo", "Descripcion", _catalogue, 10, 5);
            _catalogue.Items.Add(item);

            _repo.SaveChanges();

            var itemId = item.Id;

            _service.AssignUmbralCreator(itemId, "_title", "actingUser@mail.com");

            var updatedCatalogue = _repo.Catalogues.First(c => c.Title == "_title");
            var updatedItem = updatedCatalogue.Items.First(i => i.Id == itemId);

            Assert.IsNotNull(updatedItem.CreatedBy);
            Assert.AreEqual("actingUser@mail.com", updatedItem.CreatedBy.Email);
        }
        
        [TestMethod]
        public void AssignUmbralCreator_ShouldThrow_WhenUserNotFound()
        {
            var item = new Item("Titulo", "Descripcion", _catalogue, 10, 5);
            _catalogue.Items.Add(item);
            _repo.SaveChanges();

            var itemId = item.Id;

            var ex = Assert.ThrowsException<ArgumentException>(() => _service.AssignUmbralCreator(itemId, "_title", "noexiste@mail.com"));

            Assert.IsTrue(ex.Message.Contains("User"));
        }

        [TestMethod]
        public void AssignUmbralCreator_ShouldThrow_WhenCatalogueNotFound()
        {
            var item = new Item("Titulo", "Descripcion", _catalogue, 10, 5);
            _catalogue.Items.Add(item);
            _repo.SaveChanges();

            var itemId = item.Id;

            var ex = Assert.ThrowsException<ArgumentException>(() =>
                _service.AssignUmbralCreator(itemId, "Smartphones broken", "actingUser@mail.com"));

            Assert.IsTrue(ex.Message.Contains("Catalogue"));
        }
        
        [TestMethod]
        public void AssignUmbralCreator_ShouldThrow_WhenItemNotFound()
        {
            _repo.SaveChanges();

            int dontExistItem = 9999;

            var ex = Assert.ThrowsException<ArgumentException>(() =>
                _service.AssignUmbralCreator(dontExistItem, "_title", "actingUser@mail.com"));

            Assert.IsTrue(ex.Message.Contains("Item"));
        }


    }
}
