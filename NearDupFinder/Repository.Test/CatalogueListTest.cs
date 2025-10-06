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
    
    [TestMethod]
    public void AddCatalogue_WhenDuplicateCatalogue_ShouldThrowException()
    {

        // Arrange

        Domain.Catalogue c = new Domain.Catalogue("titulo", "desc");
        _list.AddCatalogue(c);

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.AddCatalogue(c));

        // Assert
        Assert.AreEqual("El catalogue ya fue agregado a la lista", ex.Message);

    }
    
    [TestMethod]
    public void AddCatalogue_WhenCatalogueIsNull_ShouldThrowException()
    {
        //Arrange
        //Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.AddCatalogue(null));
        //Assert
        Assert.AreEqual("El catalogue no puede ser nulo", ex.Message);
    }
    
}