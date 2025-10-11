using System.Reflection;
using Repository;
using Services;
using Domain;
using Services.DTOs;
using Repository.Interfaces;

namespace Services.Tests
{
    [TestClass]
    public class ItemServiceTests
    {
        private ItemService _service;
        private Catalogue _catalogue;
        private ItemDto _dto;
        
        [TestInitialize]
        public void Setup()
        {
            _catalogue = new Catalogue();
            _service = new ItemService();
            Item item = new Item( "Titulo", "Descripcion", _catalogue);
            _dto = ItemDto.ToDto(item);
        }

        [TestMethod]
        public void CreateItemService_ShouldCreateItemService()
        {
            // Act
            ItemService service = new ItemService();

            // Assert
            Assert.IsNotNull(service);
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

            string newTitle = "TituloEditado";
            string newDescription = "DescripcionEditada";

            // Act
            Item editedItem = _catalogue.EditItem( item.Id, newTitle, newDescription, _catalogue);

            // Assert
            Assert.AreEqual(newTitle, editedItem.Title);
            Assert.AreEqual(newDescription, editedItem.Description);
            
            Assert.AreEqual(newTitle, _catalogue.SearchItem(item.Id).Title);
            Assert.AreEqual(newDescription, _catalogue.SearchItem(item.Id).Description);
            Assert.AreEqual(null, _catalogue.SearchItem(item.Id).Brand);
        }
        
        
    }
}