namespace Repository.Test;
using Repository;

[TestClass]
public class CatalogueListTest
{
    private CatalogueList _list;

    [TestInitialize]
    public void Setup()
    {
        _list = new CatalogueList();
    }
    
    [TestMethod]
    public void CreateCatalogueList_ShouldCreateCatalogueList()
    {
        // Arrange


        // Act


        // Assert
        Assert.IsNotNull(_list);
        CollectionAssert.AreEqual(_list.Catalogues, new List<Domain.Catalogue>());

    }
}