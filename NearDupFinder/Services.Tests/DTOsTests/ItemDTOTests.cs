namespace Services.Tests.DTOsTests;
using Domain;
using Services.DTOs;

public class ItemDTOTests
{
    [TestClass]
    public class ItemDtoTests
    {
        [TestMethod]
        public void ItemToDto_ShouldCopyAllFieldsCorrectly()
        {
            // Arrange
            var catalogue = new Catalogue();
            var item = new Item("Title", "Description", catalogue, "BrandX", "ModelY", "CategoryZ");

            // Act
            var dto = ItemDto.ToDto(item);

            // Assert
            Assert.AreEqual(item.Id, dto.Id);
            Assert.AreEqual(item.Title, dto.Title);
            Assert.AreEqual(item.Description, dto.Description);
            Assert.AreEqual(item.Catalogue.Title, dto.CatalogueTitle);
            Assert.AreEqual(item.Brand, dto.Brand);
            Assert.AreEqual(item.Model, dto.Model);
            Assert.AreEqual(item.Category, dto.Category);
        }
    }
    [TestMethod]
    public void ToNewDomain_ShouldCreateNewItemWithCorrectFields()
    {
        // Arrange
        var catalogue = new Catalogue { Title = "Catálogo Test" };
        var dto = new ItemDto
        {
            Title = "Título",
            Description = "Descripción",
            CatalogueTitle = catalogue.Title,
            Brand = "BrandX",
            Model = "ModelY",
            Category = "CategoryZ"
        };

        // Act
        var item = dto.ToNewDomain(catalogue);

        // Assert
        Assert.AreEqual(dto.Title, item.Title);
        Assert.AreEqual(dto.Description, item.Description);
        Assert.AreEqual(catalogue, item.Catalogue);
        Assert.AreEqual(dto.Brand, item.Brand);
        Assert.AreEqual(dto.Model, item.Model);
        Assert.AreEqual(dto.Category, item.Category);

        // Como es autoincremental, el Id debería ser distinto de 0 (nuevo Item)
        Assert.AreNotEqual(0, item.Id);
    }
}