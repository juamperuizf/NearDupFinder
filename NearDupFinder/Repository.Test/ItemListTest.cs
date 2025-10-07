namespace Repository.Test;
using Repository.Interfaces;
using Repository;
using Domain;

[TestClass]
public class ItemListTest
{
    private IItemList _list;

    [TestInitialize]
    public void Setup()
    {
        _list = new ItemList();
    }

    [TestMethod]
    public void CreateItemList_ShouldCreateItemList()
    {
        // Arrange


        // Act


        // Assert
        Assert.IsNotNull(_list);
        CollectionAssert.AreEqual(_list.GetAll(), new List<Item>());

    }

    [TestMethod]
    public void AddItem_WhenNewItem_ShouldBeAdded()
    {
        // Arrange

        Item i = new Item();

        // Act
        _list.AddItem(i);

        // Assert
        CollectionAssert.AreEqual(_list.GetAll(), new List<Item> { i });

    }

    [TestMethod]
    public void AddItem_WhenDuplicateItem_ShouldThrowException()
    {
        Item item = new Item("titulo", "desc", new Catalogue());
        _list.AddItem(item);

        Exception ex = Assert.ThrowsException<ArgumentException>(() => _service.AddItem(item));
        Assert.AreEqual("El item ya fue agregado a la lista", ex.Message);
    }

    [TestMethod]
    public void AddItem_WhenItemIsNull_ShouldThrowException()
    {

        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.AddItem(null));
        Assert.AreEqual("El item no puede ser nulo", ex.Message);
    }


    [TestMethod]
    public void SearchItem_WhenItemExists_ShouldBeReturned()
    {
        // Arrange

        Catalogue cat = new Catalogue();
        Item i1 = new Item("titulo", "desc", cat);
        Item i2 = new Item("titulo", "desc", cat);
        Item i3 = new Item("titulo", "desc", cat);

        _list.AddItem(i1);
        _list.AddItem(i2);
        _list.AddItem(i3);

        // Act

        // Assert
        Assert.AreEqual(i1, _list.SearchItem(i1.Id));
        Assert.AreEqual(i2, _list.SearchItem(i2.Id));
        Assert.AreEqual(i3, _list.SearchItem(i3.Id));

    }

    [TestMethod]
    public void SearchItem_WhenItemDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        Catalogue cat = new Catalogue();
        Item i1 = new Item("titulo", "desc", cat);
        _list.AddItem(i1);

        // Act
        // Assert
        Assert.IsNull(_list.SearchItem(999));
    }
    
    [TestMethod]
    public void SearchItem_WhenListIsEmpty_ShouldReturnNull()
    {
        Assert.IsNull(_list.SearchItem(1));
    }

    [TestMethod]
    public void DeleteItem_WhenItemDoesExist_ShouldDeleteItem()
    {
        // Arrange

        Catalogue cat = new Catalogue();
        Item i1 = new Item("titulo", "desc", cat);
        Item i2 = new Item("titulo", "desc", cat);
        Item i3 = new Item("titulo", "desc", cat);

        _list.AddItem(i1);
        _list.AddItem(i2);
        _list.AddItem(i3);

        // Act
        _list.DeleteItem(i1.Id);

        // Assert
        Assert.AreNotEqual(i1, _list.SearchItem(i1.Id));
        Assert.AreEqual(i2, _list.SearchItem(i2.Id));
        Assert.AreEqual(i3, _list.SearchItem(i3.Id));
        Assert.AreEqual(2, _list.GetAll().Count);
    }

    [TestMethod]
    public void DeleteItem_WhenItemDoesNotExist_ShouldThrowException()
    {
        // Arrange

        Catalogue cat = new Catalogue();
        Item i1 = new Item("titulo", "desc", cat);
        Item i2 = new Item("titulo", "desc", cat);
        Item i3 = new Item("titulo", "desc", cat);

        _list.AddItem(i1);
        _list.AddItem(i2);
        _list.AddItem(i3);

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.DeleteItem(4));

        // Assert
        Assert.AreEqual("No existe un item con el ID especificado", ex.Message);
    }
    
    [TestMethod]
    public void DeleteItem_WhenAllItemsDeleted_ShouldLeaveEmptyList()
    {
        Catalogue cat = new Catalogue();
        Item i1 = new Item("t1", "d1", cat);
        Item i2 = new Item("t2", "d2", cat);
        _list.AddItem(i1);
        _list.AddItem(i2);

        _list.DeleteItem(i1.Id);
        _list.DeleteItem(i2.Id);

        Assert.AreEqual(0, _list.GetAll().Count);
    }

    [TestMethod]
    public void GetAll_WhenEmpty_ShouldReturnEmptyList()
    {
        // Act
        List<Item> items = _list.GetAll();

        // Assert
        Assert.IsNotNull(items);
        Assert.AreEqual(0, items.Count);
    }

    [TestMethod]
    public void GetAll_WhenItemsAdded_ShouldReturnAllItems()
    {
        // Arrange
        Item item1 = new Item( "Item1", "Desc1", new Catalogue());
        Item item2 = new Item( "Item2", "Desc2", new Catalogue());
        _list.AddItem(item1);
        _list.AddItem(item2);

        // Act
        var items = _list.GetAll();

        // Assert
        Assert.AreEqual(2, items.Count);
        CollectionAssert.Contains(items, item1);
        CollectionAssert.Contains(items, item2);
    }

    [TestMethod]
    public void GetAll_ShouldReturnCopy_NotReference()
    {
        // Arrange
        Item item = new Item("Item1", "Desc1", new Catalogue());
        _list.AddItem(item);

        // Act
        List<Item> items = _list.GetAll();
        items.Clear(); 

        // Assert
        Assert.AreEqual(1, _list.GetAll().Count); 
    }
    
}