using Domain;
using Repository;                 // ⬅️ para CatalogueList
using Repository.Interfaces;
using Services;
using Services.DTOs;

namespace Services.Tests;

[TestClass]
public class ClusterServicesTests
{
    private ICatalogueList _repo;
    private ClusterServices _service;

    [TestInitialize]
    public void Setup()
    {
        _repo = new CatalogueList();
        _service = new ClusterServices(_repo);
    }

    [TestMethod]
    public void ConfirmDuplicate_WhenItemsNotInAnyCluster_ShouldCreateNewCluster()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
        _repo.AddCatalogue(catalogue); // ⬅️ importante

        var dto = CatalogueDto.ToDto(catalogue);
        var pairDto = new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id };

        // Act
        _service.ConfirmDuplicate(dto, pairDto);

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
        _repo.AddCatalogue(catalogue);

        var dto = CatalogueDto.ToDto(catalogue);

        // Act
        _service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });
        _service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemC.Id });

        // Assert
        Assert.AreEqual(1, catalogue.Clusters.Count);
        var cluster = catalogue.Clusters.First();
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
        _repo.AddCatalogue(catalogue);

        var dto = CatalogueDto.ToDto(catalogue);

        // Act
        _service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemB.Id, IdB = itemC.Id });
        _service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });

        // Assert
        Assert.AreEqual(1, catalogue.Clusters.Count);
        var cluster = catalogue.Clusters.First();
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
        _repo.AddCatalogue(catalogue);

        var dto = CatalogueDto.ToDto(catalogue);

        // Act
        _service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });
        _service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemC.Id, IdB = itemD.Id });
        _service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemC.Id });

        // Assert
        Assert.AreEqual(1, catalogue.Clusters.Count);
        var cluster = catalogue.Clusters.First();
        Assert.AreEqual(4, cluster.Members.Count);
    }

    [TestMethod]
    public void ConfirmDuplicate_WhenItemsInSameCluster_ShouldDoNothing()
    {
        // Arrange
        var catalogue = new Catalogue("Celulares", "Catálogo de celulares");
        var itemA = new Item("iPhone 13", "iPhone 13 con memoria 128GB", catalogue);
        var itemB = new Item("iPhone 13 128Gb", "Smartphone Apple iPhone 13 128Gb", catalogue);
        _repo.AddCatalogue(catalogue);

        var dto = CatalogueDto.ToDto(catalogue);

        // Act
        _service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });
        int clustersBefore = catalogue.Clusters.Count;
        int membersBefore = catalogue.Clusters.First().Members.Count;

        _service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });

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
        _repo.AddCatalogue(catalogue);

        var dto = CatalogueDto.ToDto(catalogue);

        // Act
        _service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });
        _service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemC.Id, IdB = itemA.Id });

        _service.RemoveDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });

        // Assert
        Assert.AreEqual(1, catalogue.Clusters.Count);
        var cluster = catalogue.Clusters.First();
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
        _repo.AddCatalogue(catalogue);

        var dto = CatalogueDto.ToDto(catalogue);

        // Act
        _service.ConfirmDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });
        _service.RemoveDuplicate(dto, new PairInfoDto { IdA = itemA.Id, IdB = itemB.Id });

        // Assert
        Assert.AreEqual(0, catalogue.Clusters.Count);
    }
}
