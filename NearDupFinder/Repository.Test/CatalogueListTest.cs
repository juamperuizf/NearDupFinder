using Microsoft.EntityFrameworkCore;
using Repository.SqlRepository;

namespace Repository.Test;
using Repository.Interfaces;
using Repository;


[TestClass]
public class CatalogueListTest
{
    private ICatalogueList _list;
    private SqlContext _sqlContext;

    [TestInitialize]
    public void Setup()
    {
        _list = new CatalogueList();
        var optionBuilder = new DbContextOptionsBuilder<SqlContext>();
        optionBuilder.UseInMemoryDatabase("TestDb");
        _sqlContext = new SqlContext(optionBuilder.Options);
        _sqlContext.Database.EnsureDeleted();
        _list = new CatalogueRepository(_sqlContext);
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
    
    [TestMethod]
    public void SearchCatalogue_WhenCatalogueExists_ShouldBeReturned()
    {
        // Arrange

        Domain.Catalogue cat = new Domain.Catalogue();
        Domain.Catalogue c1 = new Domain.Catalogue("titulo1", "desc");
        Domain.Catalogue c2 = new Domain.Catalogue("titulo2", "desc");
        Domain.Catalogue c3 = new Domain.Catalogue("titulo3", "desc");

        _list.AddCatalogue(c1);
        _list.AddCatalogue(c2);
        _list.AddCatalogue(c3);

        // Act

        // Assert
        Assert.AreEqual(c1, _list.SearchCatalogue(c1.Title));
        Assert.AreEqual(c2, _list.SearchCatalogue(c2.Title));
        Assert.AreEqual(c3, _list.SearchCatalogue(c3.Title));

    }
    
    [TestMethod]
    public void SearchCatalogue_WhenCatalogueDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        Domain.Catalogue c = new Domain.Catalogue("titulo", "desc");
        _list.AddCatalogue(c);

        // Act
        // Assert
        Assert.IsNull(_list.SearchCatalogue("noExisteEsteTitulo"));
    }
    
    [TestMethod]
    public void SearchCatalogue_WhenListIsEmpty_ShouldReturnNull()
    {
        Assert.IsNull(_list.SearchCatalogue("EsteTituloNoExiste"));
    }
    
    [TestMethod]
    public void DeleteCatalogue_WhenCatalogueDoesExist_ShouldDeleteCatalogue()
    {
        // Arrange

        
        Domain.Catalogue c1 = new Domain.Catalogue("titulo1", "desc");
        Domain.Catalogue c2 = new Domain.Catalogue("titulo2", "desc");
        Domain.Catalogue c3 = new Domain.Catalogue("titulo3", "desc");

        _list.AddCatalogue(c1);
        _list.AddCatalogue(c2);
        _list.AddCatalogue(c3);

        // Act
        _list.DeleteCatalogue(c1.Title);

        // Assert
        Assert.AreNotEqual(c1, _list.SearchCatalogue(c1.Title));
        Assert.AreEqual(c2, _list.SearchCatalogue(c2.Title));
        Assert.AreEqual(c3, _list.SearchCatalogue(c3.Title));
        Assert.AreEqual(2, _list.Catalogues.Count);
    }
    
    [TestMethod]
    public void DeleteCatalogue_WhenCatalogueDoesNotExist_ShouldThrowException()
    {
        // Arrange

        
        Domain.Catalogue c1 = new Domain.Catalogue("titulo1", "desc");
        Domain.Catalogue c2 = new Domain.Catalogue("titulo2", "desc");
        Domain.Catalogue c3 = new Domain.Catalogue("titulo3", "desc");

        _list.AddCatalogue(c1);
        _list.AddCatalogue(c2);
        _list.AddCatalogue(c3);

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.DeleteCatalogue("EsteTituloNoExiste"));

        // Assert
        Assert.AreEqual("No existe un catalogue con el titulo especificado", ex.Message);
    }
    
    [TestMethod]
    public void DeleteCatalogue_WhenAllCataloguesDeleted_ShouldLeaveEmptyList()
    {
        Domain.Catalogue c1 = new Domain.Catalogue("t1", "d1");
        Domain.Catalogue c2 = new Domain.Catalogue("t2", "d2");
        _list.AddCatalogue(c1);
        _list.AddCatalogue(c2);

        _list.DeleteCatalogue(c1.Title);
        _list.DeleteCatalogue(c2.Title);

        Assert.AreEqual(0, _list.Catalogues.Count);
    }
    
}