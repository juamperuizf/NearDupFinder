namespace Services.Tests.DTOsTests;
using Domain;
using Services.DTOs;

[TestClass]
public class CatalogueDtoTests
{
    [TestMethod]
    public void CatalogueToDto_ShouldCopyAllFieldsAndCollections()
    {
        // Arrange
        var catalogue = new Catalogue();
        catalogue.Title = "CatalogueTitle";
        catalogue.Description = "CatalogueDescription";

        var item = new Item("ItemTitle", "ItemDesc", catalogue,1,1);
        catalogue.Items.Add(item);

        var cluster = new Cluster(item, item); 
        catalogue.Clusters.Add(cluster);

        var pair = new PairInfo(item.Id, item.Id, 0, 0, 0, 0, 0, new List<string>(), new List<string>(), new List<string>(), new List<string>(), new List<string>(), new List<string>(), "type");
        catalogue.Pairs.Add(pair);

        // Act
        var dto = CatalogueDto.ToDto(catalogue);

        // Assert
        Assert.AreEqual(catalogue.Title, dto.Title);
        Assert.AreEqual(catalogue.Description, dto.Description);
        Assert.AreEqual(catalogue.Items.Count, dto.Item.Count);
        Assert.AreEqual(catalogue.Clusters.Count, dto.Clusters.Count);
        Assert.AreEqual(catalogue.Pairs.Count, dto.Pairs.Count);

        Assert.AreEqual(catalogue.Items[0].Title, dto.Item[0].Title);
    }
    
    [TestMethod]
    public void ToDomain_ShouldCreateCatalogueWithCorrectTitleAndDescription()
    {
        // Arrange
        var dto = new CatalogueDto
        {
            Title = "Catalogo Ejemplo",
            Description = "Descripcion de prueba"
        };

        // Act
        Catalogue catalogue = dto.ToDomain();

        // Assert
        Assert.IsNotNull(catalogue);
        Assert.AreEqual(dto.Title, catalogue.Title);
        Assert.AreEqual(dto.Description, catalogue.Description);
    }
}