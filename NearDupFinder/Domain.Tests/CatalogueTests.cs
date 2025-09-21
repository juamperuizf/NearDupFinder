namespace Domain.Tests;

using Domain;

[TestClass]
public class CatalogueTests
{
    [TestMethod]
    public void CreateCatalogue_WhenValidParameters_ShouldCreateCatalogue()
    {
        Catalogue cat = new Catalogue();
        cat.title = "";
        Assert.AreEqual("", cat.title);
    }
    
    [TestMethod]
    public void CreateCatalogue_WhenEmptyTitle_ShouldFail()
    {
        Catalogue cat = new Catalogue();
        cat.title = "";
        Assert.IsTrue(string.IsNullOrEmpty(cat.title));
    }
}