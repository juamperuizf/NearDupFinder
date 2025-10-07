namespace Repository.Test;
using Repository.Interfaces;
using Repository;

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
        CollectionAssert.AreEqual(_list.Items, new List<Domain.Item>());

    }

    [TestMethod]
    public void AddItem_WhenNewItem_ShouldBeAdded()
    {
        // Arrange

        Domain.Item i = new Domain.Item();

        // Act
        _list.AddItem(i);

        // Assert
        CollectionAssert.AreEqual(_list.Items, new List<Domain.Item> { i });

    }

    [TestMethod]
    public void AddItem_WhenDuplicateItem_ShouldThrowException()
    {

        // Arrange

        Domain.Catalogue cat = new Domain.Catalogue();
        Domain.Item i = new Domain.Item("titulo", "desc", cat);
        _list.AddItem(i);

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.AddItem(i));

        // Assert
        Assert.AreEqual("El item ya fue agregado a la lista", ex.Message);

    }
    
    [TestMethod]
    public void AddItem_WhenItemIsNull_ShouldThrowException()
    {
        //Arrange
        //Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.AddItem(null));
        //Assert
        Assert.AreEqual("El item no puede ser nulo", ex.Message);
    }

    [TestMethod]
    public void SearchItem_WhenItemExists_ShouldBeReturned()
    {
        // Arrange

        Domain.Catalogue cat = new Domain.Catalogue();
        Domain.Item i1 = new Domain.Item("titulo", "desc", cat);
        Domain.Item i2 = new Domain.Item("titulo", "desc", cat);
        Domain.Item i3 = new Domain.Item("titulo", "desc", cat);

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
        Domain.Catalogue cat = new Domain.Catalogue();
        Domain.Item i1 = new Domain.Item("titulo", "desc", cat);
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

        Domain.Catalogue cat = new Domain.Catalogue();
        Domain.Item i1 = new Domain.Item("titulo", "desc", cat);
        Domain.Item i2 = new Domain.Item("titulo", "desc", cat);
        Domain.Item i3 = new Domain.Item("titulo", "desc", cat);

        _list.AddItem(i1);
        _list.AddItem(i2);
        _list.AddItem(i3);

        // Act
        _list.DeleteItem(i1.Id);

        // Assert
        Assert.AreNotEqual(i1, _list.SearchItem(i1.Id));
        Assert.AreEqual(i2, _list.SearchItem(i2.Id));
        Assert.AreEqual(i3, _list.SearchItem(i3.Id));
        Assert.AreEqual(2, _list.Items.Count);
    }

    [TestMethod]
    public void DeleteItem_WhenItemDoesNotExist_ShouldThrowException()
    {
        // Arrange

        Domain.Catalogue cat = new Domain.Catalogue();
        Domain.Item i1 = new Domain.Item("titulo", "desc", cat);
        Domain.Item i2 = new Domain.Item("titulo", "desc", cat);
        Domain.Item i3 = new Domain.Item("titulo", "desc", cat);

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
        Domain.Catalogue cat = new Domain.Catalogue();
        Domain.Item i1 = new Domain.Item("t1", "d1", cat);
        Domain.Item i2 = new Domain.Item("t2", "d2", cat);
        _list.AddItem(i1);
        _list.AddItem(i2);

        _list.DeleteItem(i1.Id);
        _list.DeleteItem(i2.Id);

        Assert.AreEqual(0, _list.Items.Count);
    }


}