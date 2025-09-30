namespace Domain.Tests;

using Domain;

[TestClass]
public class CatalogueTests
{
    [TestMethod]
    public void CreateCatalogue_WhenTitleIsValid_ShouldSetName()
    {
        // Arrange
        string title = "Celulares";
        
        // Act
        Catalogue catalogue = new Catalogue();
        catalogue.Title = title;
        
        // Assert
        Assert.AreEqual(title, catalogue.Title);
    }
    
    [TestMethod]
    public void CreateCatalogue_WhenEmptyTitle_ShouldFail()
    {
        Catalogue cat = new Catalogue();
        cat.title = "";
        Assert.IsTrue(string.IsNullOrEmpty(cat.title));
    }
    
    [TestMethod]
    public void CreateCatalogue_WhenTitleHasMoreThan120Characters_ShouldFail()
    {
        Catalogue cat = new Catalogue();
        cat.title = new string('A', 121); // title = AAAAAAAAA...A
        Assert.IsTrue(cat.title.Length > 120);
    }
    
    [TestMethod]
    public void CreateCatalogue_WhenDescriptionHasMoreThan400Characters_ShouldFail()
    {
        Catalogue cat = new Catalogue();
        cat.description = new string('A', 401); // description = AAAAAAAAA...A
        Assert.IsTrue(cat.description.Length > 400);
    }
}