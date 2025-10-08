using Repository;
using Services;
using Domain;
using Repository.Interfaces;

namespace Services.Tests
{
    [TestClass]
    public class ItemServiceTests
    {

        private IItemList _repo;
        private ItemService _service;

        [TestInitialize]
        public void Setup()
        {
            _repo = new ItemList();
            _service = new ItemService(_repo);
        }

        [TestMethod]
        public void CreateItemService_WithValidRepository_ShouldCreateService()
        {
            // Arrange


            // Act


            // Assert
            Assert.IsNotNull(_service);
        }

        [TestMethod]
        public void CreateItemService_WithNullRepository_ShouldThrowException()
        {
            //Arrange
            // Act
            // Assert
            var ex = Assert.ThrowsException<ArgumentException>(() => new ItemService(null));
            Assert.AreEqual("El repositorio no puede ser nulo", ex.Message);
        }

        [TestMethod]
        public void AddItem_ShouldDelegateToRepository()
        {
            Item item = new Item("titulo", "desc", new Catalogue());
            _service.AddItem(item);

            CollectionAssert.AreEqual(new List<Item> { item }, _repo.GetAll());
        }

        [TestMethod]
        public void SearchItem_WhenItemExists_ShouldReturnItem()
        {
            Catalogue cat = new Catalogue();
            Item item = new Item("titulo", "desc", cat);
            _repo.AddItem(item);

            Item result = _service.SearchItem(item.Id);

            Assert.AreEqual(item, result);
        }

        [TestMethod]
        public void SearchItem_WhenItemDoesNotExist_ShouldReturnNull()
        {
            
            Catalogue cat = new Catalogue();
            Item item = new Item("titulo", "desc", cat);
            _repo.AddItem(item);
            
            Item result = _service.SearchItem(999);
            
            Assert.IsNull(result);
        }

        [TestMethod]
        public void SearchItem_WhenListIsEmpty_ShouldReturnNull()
        {
            Item result = _service.SearchItem(1);
            Assert.IsNull(result);
        }

        [TestMethod]
        public void DeleteItem_WhenItemExists_ShouldDeleteItem()
        {
            Catalogue cat = new Catalogue();
            Item item1 = new Item("t1", "d1", cat);
            Item item2 = new Item("t2", "d2", cat);

            _repo.AddItem(item1);
            _repo.AddItem(item2);

            _service.DeleteItem(item1.Id);

            Assert.IsNull(_repo.SearchItem(item1.Id));
            Assert.AreEqual(1, _repo.GetAll().Count);
        }

        [TestMethod]
        public void DeleteItem_WhenItemDoesNotExist_ShouldThrowException()
        {
            Exception ex = Assert.ThrowsException<ArgumentException>(() => _service.DeleteItem(999));
            Assert.AreEqual("No existe un item con el ID especificado", ex.Message);
        }

    
    [TestMethod]
    public void GetAll_ShouldReturnAllItemsFromRepository()
    {
        // Arrange
        Item item1 = new Item("t1", "d1", new Catalogue());
        Item item2 = new Item("t2", "d2", new Catalogue());
        _repo.AddItem(item1);
        _repo.AddItem(item2);

        // Act
        List<Item> items = _service.GetAll();

        // Assert
        CollectionAssert.AreEqual(new List<Item> { item1, item2 }, items);
    }
}

}