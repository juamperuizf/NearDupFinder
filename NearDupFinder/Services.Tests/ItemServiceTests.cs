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

        [TestMethod]
        public void CreateItemService_WithNullRepository_ShouldThrowException()
        {
            // Act
            var ex = Assert.ThrowsException<ArgumentException>(() => new ItemService(null));

            // Assert
            Assert.AreEqual("El repositorio no puede ser nulo", ex.Message);
        }
        
        
        [TestMethod]
        public void AddItem_WhenValidItem_ShouldBeAddedToCatalogue()
        {
            // Arrange
            Item item = new Item("Titulo", "Descripcion", _catalogue);

            // Act
            _service.AddItem(_catalogue, item);

            // Assert
            CollectionAssert.AreEqual(new List<Item>{ item }, _catalogue.Items);
        }
        
        [TestMethod]
        public void AddItem_WhenItemIsNull_ShouldThrowException()
        {
            // Arrange
            Item item = null;

            // Act
            var ex = Assert.ThrowsException<ArgumentException>(() => _service.AddItem(_catalogue, item));

            // Assert
            Assert.AreEqual("El item no puede ser nulo", ex.Message);
        }

        [TestMethod]
        public void AddItem_WhenDuplicateItem_ShouldThrowException()
        {
            Item item = new Item("titulo", "desc", _catalogue);
            _service.AddItem(_catalogue, item);

            Exception ex = Assert.ThrowsException<ArgumentException>(() => _service.AddItem(_catalogue, item));
            Assert.AreEqual("El item ya fue agregado a este catalogo", ex.Message);
        }
        
        [TestMethod]
        public void SearchItem_WhenItemExists_ShouldReturnItem()
        {
            
            Item item = new Item("titulo", "desc", _catalogue);
            _service.AddItem(_catalogue, item);

            Item result = _service.SearchItem(_catalogue, item.Id);

            Assert.AreEqual(item, result);
        }

        [TestMethod]
        public void SearchItem_WhenItemDoesNotExist_ShouldReturnNull()
        {
            
            
            Item item = new Item("titulo", "desc", _catalogue);
            _service.AddItem(_catalogue, item);
            
            Item result = _service.SearchItem(_catalogue , 99999);
            
            Assert.IsNull(result);
        }
        
        [TestMethod]
        public void SearchItem_WhenListIsEmpty_ShouldReturnNull()
        {
            Item result = _service.SearchItem(_catalogue, 1);
            Assert.IsNull(result);
        }
        
        [TestMethod]
        public void DeleteItem_WhenItemExists_ShouldDeleteItem()
        {
            
            Item item1 = new Item("t1", "d1", _catalogue);
            Item item2 = new Item("t2", "d2", _catalogue);

            _service.AddItem(_catalogue, item1);
            _service.AddItem(_catalogue, item2);

            _service.DeleteItem(_catalogue, item1.Id);

            Assert.IsNull(_service.SearchItem(_catalogue, item1.Id));
            Assert.AreEqual(1, _catalogue.Items.Count);
        }
        
        [TestMethod]
        public void DeleteItem_WhenItemDoesNotExist_ShouldThrowException()
        {
            // Arrange

            
            Item i1 = new Item("titulo", "desc", _catalogue);
            Item i2 = new Item("titulo", "desc", _catalogue);
            Item i3 = new Item("titulo", "desc", _catalogue);

            _service.AddItem(_catalogue, i1);
            _service.AddItem(_catalogue, i2);
            _service.AddItem(_catalogue, i3);

            // Act
            Exception ex = Assert.ThrowsException<ArgumentException>(() => _service.DeleteItem(_catalogue, 4));

            // Assert
            Assert.AreEqual("No existe un item con el ID especificado", ex.Message);
        }

        [TestMethod]
        public void GetAll_ShouldReturnAllItemsFromRepository()
        {
            // Arrange
            Item item1 = new Item("t1", "d1", _catalogue);
            Item item2 = new Item("t2", "d2",  _catalogue);
            _service.AddItem( _catalogue, item1);
            _service.AddItem( _catalogue, item2);

            // Act
            List<Item> items = _service.GetAllItems(_catalogue);

            // Assert
            CollectionAssert.AreEqual(new List<Item> { item1, item2 }, items);
        }
        
        [TestMethod]
        public void CreateItem_WhenValidParameters_ShouldAddItemToCatalogue()
        {
            // Arrange
            string title = "Titulo";
            string description = "Descripcion";

            //Act
            Item createdItem = _service.CreateItem(title, description, _catalogue);
            
            //Arrange
            Assert.IsNotNull(createdItem);
            
            Assert.AreEqual(title, createdItem.Title);
            Assert.AreEqual(description, createdItem.Description);
            
            CollectionAssert.Contains(_catalogue.Items, createdItem);
        }

        [TestMethod]
        public void EditItem_WhenItemExists_ShouldUpdateFields()
        {
            // Arrange
            Item item = new Item("TituloOriginal", "DescripcionOriginal", _catalogue, "brand");
            _service.AddItem(_catalogue, item);

            string newTitle = "TituloEditado";
            string newDescription = "DescripcionEditada";

            // Act
            Item editedItem = _service.EditItem( item.Id, newTitle, newDescription, _catalogue);

            // Assert
            Assert.AreEqual(newTitle, editedItem.Title);
            Assert.AreEqual(newDescription, editedItem.Description);
            
            Assert.AreEqual(newTitle, _service.SearchItem(_catalogue, item.Id).Title);
            Assert.AreEqual(newDescription, _service.SearchItem(_catalogue, item.Id).Description);
            Assert.AreEqual(null, _service.SearchItem(_catalogue, item.Id).Brand);
        }
        
        [TestMethod]
        public void EditItem_WhenItemDoesNotExist_ShouldThrowException()
        {
            // Arrange
            int nonExistentItemId = 99999;
            string newTitle = "NuevoTitulo";
            string newDescription = "NuevaDescripcion";

            // Act
            var ex = Assert.ThrowsException<ArgumentException>(() =>
                _service.EditItem( nonExistentItemId, newTitle, newDescription, _catalogue));
            //Assert
            Assert.AreEqual("No existe un item con el ID especificado", ex.Message);
        }
    }
}