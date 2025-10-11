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
        
        [TestMethod]
        public void ToDomain_WhenNewItem_ShouldReturnItemWithIdZeroAndFieldsCopied()
        {
            // Arrange
            var catalogue = new Catalogue();
            var dto = new ItemDto
            {
                Id = 0,
                Title = "Titulo",
                Description = "Descripcion",
                CatalogueTitle = catalogue.Title,
                Brand = "BrandX",
                Model = "ModelY",
                Category = "CategoryZ"
            };

            // Act
            Item item = dto.ToDomain(catalogue);

            // Assert
            Assert.AreEqual(dto.Title, item.Title);
            Assert.AreEqual(dto.Description, item.Description);
            Assert.AreEqual(catalogue, item.Catalogue);
            Assert.AreEqual(dto.Brand, item.Brand);
            Assert.AreEqual(dto.Model, item.Model);
            Assert.AreEqual(dto.Category, item.Category);
        }

        [TestMethod]
        public void ToDomain_WhenExistingItem_ShouldReturnItemWithSameIdAndFieldsCopied()
        {
            // Arrange
            var catalogue = new Catalogue();
            var dto = new ItemDto
            {
                Id = 5,
                Title = "Titulo",
                Description = "Descripcion",
                CatalogueTitle = catalogue.Title,
                Brand = "BrandX",
                Model = "ModelY",
                Category = "CategoryZ"
            };

            // Act
            Item item = dto.ToDomain(catalogue);

            // Assert
            Assert.AreEqual(5, item.Id);
            Assert.AreEqual(dto.Title, item.Title);
            Assert.AreEqual(dto.Description, item.Description);
            Assert.AreEqual(catalogue, item.Catalogue);
            Assert.AreEqual(dto.Brand, item.Brand);
            Assert.AreEqual(dto.Model, item.Model);
            Assert.AreEqual(dto.Category, item.Category);
        }
        
        
    }
    
}