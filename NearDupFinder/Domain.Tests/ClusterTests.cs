namespace Domain.Tests;
    
using Domain;


[TestClass]
public class ClusterTests
{
    [TestMethod]
    public void CreateCluster_WhenItemsAreValid_ShouldCreateCluster()
    {
        // Arrange
        var cat = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", cat);
        var itemB = new Item("iPhone13 128 Gb", "Smartphone Apple iPhone 13 128Gb", cat);

        // Act
        var cluster = new Cluster(itemA, itemB);

        // Assert
        Assert.AreEqual(2, cluster.Members.Count);
        Assert.IsTrue(cluster.Members.Contains(itemA));
        Assert.IsTrue(cluster.Members.Contains(itemB));
    }
}

