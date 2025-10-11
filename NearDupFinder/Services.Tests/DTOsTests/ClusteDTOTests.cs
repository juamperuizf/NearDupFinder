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
        var canonical = new Item("CanonicalTitle", "CanonicalDesc", catalogue);
        var member1 = new Item("Member1", "Desc1", catalogue);
        var member2 = new Item("Member2", "Desc2", catalogue);

        var cluster = new Cluster(canonical, member1);
        cluster.AddMember(member2);

        // Act
        var dto = ClusterDto.ToDto(cluster);

        // Assert
        Assert.IsNotNull(dto.Canonical);
        Assert.AreEqual(cluster.Canonical.Title, dto.Canonical.Title);
        Assert.AreEqual(cluster.Members.Count, dto.Items.Count);
        
    }
}