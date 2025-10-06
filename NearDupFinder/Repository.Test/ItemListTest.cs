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
}