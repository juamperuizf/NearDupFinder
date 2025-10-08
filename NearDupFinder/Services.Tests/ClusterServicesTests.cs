using Domain;

namespace Services.Tests;

[TestClass]
public class ClusterServicesTests
{
    [TestMethod]
    public void ConfirmDuplicate_WhenItemsNotInAnyCluster_ShouldCreateNewCluster()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);

        var service = new ClusterServices();

        // Act
        service.ConfirmDuplicate(catalogue, itemA, itemB);

        // Assert
        Assert.AreEqual(1, catalogue.Clusters.Count);
    }
    
}