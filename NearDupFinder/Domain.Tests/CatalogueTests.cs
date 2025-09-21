namespace Domain.Tests;

[TestClass]
public class CatalogueTests
{
    [TestMethod]
    public void CreateCatalogue_WhenValidParameters_ShouldCreateCatalogue()
    {
        Catalogue cat = new Catalogue();
        cat.title = "Electrónica";
        Assert.AreEqual("Electrónica", cat.title);
    }
}