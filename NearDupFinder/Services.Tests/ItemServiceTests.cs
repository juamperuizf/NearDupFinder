using Repository;
using Services;
using Domain;
using Repository.Interfaces;

namespace Services.Tests
{
    [TestClass]
    public class ItemServiceTests
    {
        private ICatalogueList _catalogueRepository;
        private ItemService _service;
        private Catalogue _catalogue;

        [TestInitialize]
        public void Setup()
        {
            _catalogueRepository = new CatalogueList();
            _service = new ItemService(_catalogueRepository);
            _catalogue = new Catalogue();
            _catalogueRepository.AddCatalogue(_catalogue);
        }

        [TestMethod]
        public void CreateItemService_WithValidRepository_ShouldCreateService()
        {
            // Act
            ItemService service = new ItemService(_catalogueRepository);

            // Assert
            Assert.IsNotNull(service);
        }


    }
}