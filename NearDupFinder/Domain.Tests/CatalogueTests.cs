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
    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
public void CreateCatalogue_WhenEmptyTitle_ShouldThrowException(string title)
{
    // Arrange
    Catalogue catalogue = new Catalogue();
    
    // Act
    Exception ex = Assert.ThrowsException<ArgumentException>(() => catalogue.Title = title);
    
    // Assert
    Assert.AreEqual("El título no puede ser vacío", ex.Message);
}
 
[TestMethod]
public void CreateCatalogue_WhenTitleHasMoreThan120Characters_ShouldThrowException()
{
    // Arrange
    Catalogue catalogue = new Catalogue();
    string title = new string('A', 121); // title = AAAAAAAAA...A
    
    // Act
    Exception ex = Assert.ThrowsException<ArgumentException>(() => catalogue.Title = title);
    
    //Assert
    Assert.AreEqual("El título no puede tener más de 120 caracteres",ex.Message);
}
/*
[TestMethod]
public void CreateCatalogue_WhenDescriptionHasMoreThan400Characters_ShouldFail()
{
    Catalogue cat = new Catalogue();
    cat.description = new string('A', 401); // description = AAAAAAAAA...A
    Assert.IsTrue(cat.description.Length > 400);
}*/
}
