namespace Repository.Test;
using Repository;

[TestClass]
public class ItemListTest
{
    private ItemList _list;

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
        ItemList _list = new ItemList();

        // Assert
        Assert.IsNotNull(_list);
        CollectionAssert.AreEqual(_list.Items, new List<Domain.Item>());
        
    }
    
    [TestMethod]
    public void AddItemList_WhenNewItem_ShouldBeAdded()
    {
        // Arrange
        ItemList _list = new ItemList();
        Domain.Item i = new Domain.Item();
        
        // Act
        _list.AddItem(i);

        // Assert
        CollectionAssert.AreEqual(_list.Items, new List<Domain.Item>{i});
        
    }

    [TestMethod]
    public void AddItem_WhenDuplicateItem_ShouldThrowException()
    {

        // Arrange
        ItemList _list = new ItemList();
        Domain.Item i = new Domain.Item();
        _list.AddItem(i);

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException> (() => _list.AddItem(i));

        // Assert
        Assert.AreEqual("El item ya fue agregado a la lista", ex.Message);

    }
    
}