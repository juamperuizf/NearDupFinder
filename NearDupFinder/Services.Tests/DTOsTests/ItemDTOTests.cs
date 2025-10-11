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
}