namespace Services.Tests.DTOsTests;
using Domain;
using Services.DTOs;

[TestClass]
public class ClusterDtoTests
{
    [TestMethod]
    public void ClusterToDto_ShouldCopyCanonicalAndMembers()
    {
        // Arrange
        var catalogue = new Catalogue();
        var canonical = new Item("CanonicalTitle", "CanonicalDesc", catalogue,1,1);
        var member1 = new Item("Member1", "Desc1", catalogue,1,1);
        member1.Id = 1;
        var member2 = new Item("Member2", "Desc2", catalogue,1,1);
        member2.Id = 2;
        
        var cluster = new Cluster(canonical, member1);
        cluster.AddMember(member2);

        // Act
        var dto = ClusterDto.ToDto(cluster);

        // Assert
        Assert.IsNotNull(dto.Canonical);
        Assert.AreEqual(cluster.Canonical.Title, dto.Canonical.Title);
        Assert.AreEqual(cluster.Members.Count, dto.Items.Count);
        Assert.AreEqual(cluster.Stock, 3);

    }
    [TestMethod]
    public void GetAllClusterDto_WhenGivenAListOfClusters_ShouldReturnMappedDtos()
    {
        // Arrange
        var catalogue = new Catalogue();
        var item1 = new Item("Title1", "Description1", catalogue,1,1, "BrandX1", "ModelY1", "CategoryZ1");
        var item2 = new Item("Title2", "Description2", catalogue,1,1, "BrandX2", "ModelY2", "CategoryZ2");
        var item3 = new Item("Title3", "Description3 Canonico", catalogue,1,1, "BrandX3", "ModelY3", "CategoryZ3");
        var item4 = new Item("Title4", "Description4", catalogue,1,1, "BrandX4", "ModelY4", "CategoryZ4");
        var item5 = new Item("Title5", "Description5 Canonico", catalogue,1,1, "BrandX5", "ModelY5", "CategoryZ5");

        item1.Id = 1;
        item2.Id = 2;
        item3.Id = 3;
        item4.Id = 4;
        item5.Id = 5;
        
        
        Cluster clusterA = new Cluster(item1, item2);
        clusterA.AddMember(item3);
        Cluster clusterB = new Cluster(item4, item5);
        catalogue.AddCluster(clusterA); 
        catalogue.AddCluster(clusterB);    
        // Act
        var clusters = ClusterDto.GetAllClusterDto(catalogue.Clusters);

        // Assert
        Assert.AreEqual(clusters.Count, catalogue.Clusters.Count);

        Assert.AreEqual(clusters[0].Canonical.Title, catalogue.Clusters[0].Canonical.Title);
        Assert.AreEqual(clusters[1].Canonical.Title, catalogue.Clusters[1].Canonical.Title);
        
           
    }
}