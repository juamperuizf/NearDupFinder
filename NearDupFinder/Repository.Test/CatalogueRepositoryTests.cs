using Domain;
using Microsoft.EntityFrameworkCore;
using Repository.SqlRepository;

namespace Repository.Test;
using Repository.Interfaces;
using Repository;


[TestClass]
public class CatalogueRepositoryTests
{
    private ICatalogueRepository _repository;
    private SqlContext _sqlContext;
    private Catalogue  _catalogue;

    [TestInitialize]
    public void Setup()
    {
        var optionBuilder = new DbContextOptionsBuilder<SqlContext>();
        optionBuilder.UseInMemoryDatabase("TestDb");
        _sqlContext = new SqlContext(optionBuilder.Options);
        _sqlContext.Database.EnsureDeleted();
        _repository = new SqlRepository.CatalogueRepository(_sqlContext);
        _catalogue = new Catalogue ("t", "d");
    }
    
    [TestMethod]
    public void CreateCatalogueList_ShouldCreateCatalogueList()
    {
        // Arrange


        // Act


        // Assert
        Assert.IsNotNull(_repository);
        CollectionAssert.AreEquivalent(_repository.GetCatalogues(), new List<Catalogue>());

    }
    
    [TestMethod]
    public void AddCatalogue_WhenNewCatalogue_ShouldBeAdded()
    {
        // Arrange

        // Act
        _repository.AddCatalogue(_catalogue);

        // Assert
        CollectionAssert.AreEquivalent(_repository.GetCatalogues(), new List<Catalogue> { _catalogue });

    }
    
    [TestMethod]
    public void AddCatalogue_WhenDuplicateCatalogue_ShouldThrowException()
    {

        // Arrange
        
        _repository.AddCatalogue(_catalogue);

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _repository.AddCatalogue(_catalogue));

        // Assert
        Assert.AreEqual("Catalogue already exists in the database.", ex.Message);

    }
    
    [TestMethod]
    public void AddCatalogue_WhenCatalogueIsNull_ShouldThrowException()
    {
        //Arrange
        //Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _repository.AddCatalogue(null));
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

        _repository.AddCatalogue(c1);
        _repository.AddCatalogue(c2);
        _repository.AddCatalogue(c3);

        // Act

        // Assert
        Assert.AreEqual(c1, _repository.SearchCatalogue(c1.Title));
        Assert.AreEqual(c2, _repository.SearchCatalogue(c2.Title));
        Assert.AreEqual(c3, _repository.SearchCatalogue(c3.Title));

    }
    
    [TestMethod]
    public void SearchCatalogue_WhenCatalogueDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        
        _repository.AddCatalogue(_catalogue);

        // Act
        // Assert
        Assert.IsNull(_repository.SearchCatalogue("noExisteEsteTitulo"));
    }
    
    [TestMethod]
    public void SearchCatalogue_WhenListIsEmpty_ShouldReturnNull()
    {
        Assert.IsNull(_repository.SearchCatalogue("EsteTituloNoExiste"));
    }
    
    [TestMethod]
    public void DeleteCatalogue_WhenCatalogueDoesExist_ShouldDeleteCatalogue()
    {
        // Arrange

        
        Catalogue c1 = new Catalogue("titulo1", "desc");
        Catalogue c2 = new Catalogue("titulo2", "desc");
        Catalogue c3 = new Catalogue("titulo3", "desc");

        _repository.AddCatalogue(c1);
        _repository.AddCatalogue(c2);
        _repository.AddCatalogue(c3);

        // Act
        _repository.DeleteCatalogue(c1.Title);

        // Assert
        Assert.AreNotEqual(c1, _repository.SearchCatalogue(c1.Title));
        Assert.AreEqual(2, _repository.GetCatalogues().Count);
    }
    
    [TestMethod]
    public void DeleteCatalogue_WhenCatalogueDoesNotExist_ShouldThrowException()
    {
        // Arrange

        
        Catalogue c1 = new Catalogue("titulo1", "desc");
        Catalogue c2 = new Catalogue("titulo2", "desc");
        Catalogue c3 = new Catalogue("titulo3", "desc");

        _repository.AddCatalogue(c1);
        _repository.AddCatalogue(c2);
        _repository.AddCatalogue(c3);

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _repository.DeleteCatalogue("EsteTituloNoExiste"));

        // Assert
        Assert.AreEqual("No catalogue exists with that title.", ex.Message);
    }
    
    [TestMethod]
    public void DeleteCatalogue_WhenAllCataloguesDeleted_ShouldLeaveEmptyList()
    {
        Catalogue c1 = new Catalogue("t1", "d1");
        Catalogue c2 = new Catalogue("t2", "d2");
        _repository.AddCatalogue(c1);
        _repository.AddCatalogue(c2);

        _repository.DeleteCatalogue(c1.Title);
        _repository.DeleteCatalogue(c2.Title);

        Assert.AreEqual(0, _repository.GetCatalogues().Count);
    }
    [TestMethod]
    public void SearchCatalogue_ShouldEagerLoadRelatedCollections()
    {
        // Arrange
        
        _repository.AddCatalogue(_catalogue); 
        
        var trackedCatalogue = _repository.SearchCatalogue("t");
    
       
        var item = new Item("itemA", "desc", trackedCatalogue, 10.0, 5); 
        trackedCatalogue.Items.Add(item); 
        _sqlContext.SaveChanges();
    
        // Act
        var result = _repository.SearchCatalogue("t");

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
        _repository.AddCatalogue(_catalogue);

        string newDescription = "Descripción nueva.";
        _catalogue.Description = newDescription;

        // Act
        _repository.UpdateCatalogue(_catalogue);

        // Assert
       
       Catalogue updated = _repository.SearchCatalogue("t");
       
        Assert.AreEqual(newDescription, updated.Description);
        Assert.AreEqual(1, _repository.GetCatalogues().Count); 
    }
    
    [TestMethod]
    public void UpdateCatalogue_WhenCatalogueIsNull_ShouldThrowException()
    {
        // Arrange
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _repository.UpdateCatalogue(null));

        // Assert
        Assert.AreEqual("Catalogue cant be null.", ex.Message);
    }
    

    
}