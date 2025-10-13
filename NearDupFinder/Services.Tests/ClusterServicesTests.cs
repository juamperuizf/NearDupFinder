using Domain;
using Services.DTOs;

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
        var catalogueDto = CatalogueDto.ToDto(catalogue);
        var pairDto = new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id };

        // Act
        service.ConfirmDuplicate(catalogueDto, pairDto);

        // Assert
        Assert.AreEqual(1, catalogue.Clusters.Count);
    }

    [TestMethod]
    public void ConfirmDuplicate_WhenFirstItemAlreadyInCluster_ShouldAddSecondItem()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
        var itemC = new Item("iPhone 13 de 128Gb", "Celular Apple iPhone 13 128gb", catalogue);

        var service = new ClusterServices();
        var dto = CatalogueDto.ToDto(catalogue);

        // Act
        service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });
        service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemC.Id });

        // Assert
        Assert.AreEqual(1, catalogue.Clusters.Count);
        Cluster cluster = catalogue.Clusters.First();
        Assert.AreEqual(3, cluster.Members.Count);
    }

    [TestMethod]
    public void ConfirmDuplicate_WhenSecondItemAlreadyInCluster_ShouldAddFirstItem()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
        var itemC = new Item("iPhone 13 de 128Gb", "Celular Apple iPhone 13 128gb", catalogue);

        var service = new ClusterServices();
        var dto = CatalogueDto.ToDto(catalogue);

        // Act
        service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemB.Id, IdB = itemC.Id });
        service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });

        // Assert
        Assert.AreEqual(1, catalogue.Clusters.Count);
        Cluster cluster = catalogue.Clusters.First();
        Assert.AreEqual(3, cluster.Members.Count);
    }

    [TestMethod]
    public void ConfirmDuplicate_WhenItemsAlreadyClustered_ShouldMergeThem()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
        var itemC = new Item("iPhone 13 de 128Gb", "Celular Apple iPhone 13 128gb", catalogue);
        var itemD = new Item("iphone 13 128 Gb", "Smartphone apple iPhone 13 128 Gb", catalogue);

        var service = new ClusterServices();
        var dto = CatalogueDto.ToDto(catalogue);

        // Act
        service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });
        service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemC.Id, IdB = itemD.Id });
        service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemC.Id });

        // Assert
        Assert.AreEqual(1, catalogue.Clusters.Count);
        Cluster cluster = catalogue.Clusters.First();
        Assert.AreEqual(4, cluster.Members.Count);
    }

    [TestMethod]
    public void ConfirmDuplicate_WhenItemsInSameCluster_ShouldDoNothing()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);

        var service = new ClusterServices();
        var dto = CatalogueDto.ToDto(catalogue);

        // Act
        service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });
        int clustersBefore = catalogue.Clusters.Count;
        int membersBefore = catalogue.Clusters.First().Members.Count;

        service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });

        // Assert
        Assert.AreEqual(clustersBefore, catalogue.Clusters.Count);
        Assert.AreEqual(membersBefore, catalogue.Clusters.First().Members.Count);
    }


    [TestMethod]
    public void RemoveFromCluster_WhenIsValid_ShouldRemoveThem()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
        var itemC = new Item("iPhone 13 de 128Gb", "Celular Apple iPhone 13 128gb", catalogue);

        var service = new ClusterServices();
        var dto = CatalogueDto.ToDto(catalogue);

        // Act
        service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });
        service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemC.Id, IdB = itemA.Id });

        // Quitamos A y verificamos que quede B y C
        service.RemoveDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });

        // Assert
        Assert.AreEqual(1, catalogue.Clusters.Count);
        Cluster cluster = catalogue.Clusters.First();
        Assert.AreEqual(2, cluster.Members.Count);
        Assert.IsFalse(cluster.Members.Contains(itemA));
    }

    [TestMethod]
    public void RemoveFromCluster_WhenHasOnlyOneItem_ShouldRemoveCluster()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);

        var service = new ClusterServices();
        var dto = CatalogueDto.ToDto(catalogue);

        // Act
        service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });
        service.RemoveDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });

        // Assert
        Assert.AreEqual(0, catalogue.Clusters.Count);
    }
}