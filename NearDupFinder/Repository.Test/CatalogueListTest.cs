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
    
    [TestMethod]
    public void AddCatalogue_WhenNewCatalogue_ShouldBeAdded()
    {
        // Arrange

        Domain.Catalogue c = new Domain.Catalogue();

        // Act
        _list.AddCatalogue(c);

        // Assert
        CollectionAssert.AreEqual(_list.Catalogues, new List<Domain.Catalogue> { c });

    }
}