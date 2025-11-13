using Domain;
using Microsoft.EntityFrameworkCore;
using Repository.SqlRepository;
using Domain;

namespace Repository.Test;
using Repository.Interfaces;
using Repository;


[TestClass]
public class CatalogueListTest
{
    private ICatalogueList _list;
    private SqlContext _sqlContext;
    private Catalogue  _catalogue;

    [TestInitialize]
    public void Setup()
    {
        var optionBuilder = new DbContextOptionsBuilder<SqlContext>();
        optionBuilder.UseInMemoryDatabase("TestDb");
        _sqlContext = new SqlContext(optionBuilder.Options);
        _sqlContext.Database.EnsureDeleted();
        _list = new CatalogueRepository(_sqlContext);
        _catalogue = new Catalogue ("t", "d");
    }
    
    [TestMethod]
    public void CreateCatalogueList_ShouldCreateCatalogueList()
    {
        // Arrange


        // Act


        // Assert
        Assert.IsNotNull(_list);
        CollectionAssert.AreEquivalent(_list.Catalogues, new List<Domain.Catalogue>());

    }
    
    [TestMethod]
    public void AddCatalogue_WhenNewCatalogue_ShouldBeAdded()
    {
        // Arrange

        // Act
        _list.AddCatalogue(_catalogue);

        // Assert
        CollectionAssert.AreEquivalent(_list.Catalogues, new List<Domain.Catalogue> { _catalogue });

    }
    
    [TestMethod]
    public void AddCatalogue_WhenDuplicateCatalogue_ShouldThrowException()
    {

        // Arrange
        
        _list.AddCatalogue(_catalogue);

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.AddCatalogue(_catalogue));

        // Assert
        Assert.AreEqual("Catalogue already exists in the database.", ex.Message);

    }
    
    [TestMethod]
    public void AddCatalogue_WhenCatalogueIsNull_ShouldThrowException()
    {
        //Arrange
        //Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.AddCatalogue(null));
        //Assert
        Assert.AreEqual("Catalogue cant be null.", ex.Message);
    }
    
    [TestMethod]
    public void SearchCatalogue_WhenCatalogueExists_ShouldBeReturned()
    {
        // Arrange
        
        Catalogue c1 = new Catalogue("titulo1", "desc");
        Catalogue c2 = new Catalogue("titulo2", "desc");
        Catalogue c3 = new Catalogue("titulo3", "desc");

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
        
        _list.AddCatalogue(_catalogue);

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

        
        Catalogue c1 = new Catalogue("titulo1", "desc");
        Catalogue c2 = new Catalogue("titulo2", "desc");
        Catalogue c3 = new Catalogue("titulo3", "desc");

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

        
        Catalogue c1 = new Catalogue("titulo1", "desc");
        Catalogue c2 = new Catalogue("titulo2", "desc");
        Catalogue c3 = new Catalogue("titulo3", "desc");

        _list.AddCatalogue(c1);
        _list.AddCatalogue(c2);
        _list.AddCatalogue(c3);

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.DeleteCatalogue("EsteTituloNoExiste"));

        // Assert
        Assert.AreEqual("No catalogue exists with that title.", ex.Message);
    }
    
    [TestMethod]
    public void DeleteCatalogue_WhenAllCataloguesDeleted_ShouldLeaveEmptyList()
    {
        Catalogue c1 = new Catalogue("t1", "d1");
        Catalogue c2 = new Catalogue("t2", "d2");
        _list.AddCatalogue(c1);
        _list.AddCatalogue(c2);

        _list.DeleteCatalogue(c1.Title);
        _list.DeleteCatalogue(c2.Title);

        Assert.AreEqual(0, _list.Catalogues.Count);
    }
    [TestMethod]
    public void SearchCatalogue_ShouldEagerLoadRelatedCollections()
    {
        // Arrange
        
        _list.AddCatalogue(_catalogue); 
        
        var trackedCatalogue = _list.SearchCatalogue("Titulo");
    
       
        var item = new Item("itemA", "desc", trackedCatalogue, 10.0, 5); 
        trackedCatalogue.Items.Add(item); 
        _sqlContext.Items.Add(item);
        _sqlContext.SaveChanges();
    
        // Act
        var result = _list.SearchCatalogue("Titulo");

        // Assert
        Assert.IsNotNull(result);
        Assert.IsFalse(result.Items.Count == 0); 
        Assert.IsTrue(result.Items.Any(i => i.Title == "itemA")); 
        Assert.IsNotNull(result.Clusters); 
        Assert.IsNotNull(result.Pairs); 
    }
    
    [TestMethod]
    public void UpdateCatalogue_WhenCatalogueExists_ShouldUpdateDescription()
    {
        // Arrange
        _list.AddCatalogue(_catalogue);

        string newDescription = "Descripción nueva.";
        _catalogue.Description = newDescription;

        // Act
        _list.UpdateCatalogue(_catalogue);

        // Assert
       
       Catalogue updated = _list.SearchCatalogue("Titulo");
       
        Assert.AreEqual(newDescription, updated.Description);
        Assert.AreEqual(1, _list.Catalogues.Count); 
    }
    
    [TestMethod]
    public void UpdateCatalogue_WhenCatalogueIsNull_ShouldThrowException()
    {
        // Arrange
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.UpdateCatalogue(null));

        // Assert
        Assert.AreEqual("El catalogue no puede ser nulo", ex.Message);
    }
    
}