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
            var item = new Item("Title", "Description", catalogue, 1, 1, "BrandX", "ModelY", "CategoryZ", null, 0);

            // Act
            var dto = ItemDto.ToDto(item);

            // Assert
            Assert.AreEqual(item.Id, dto.Id);
            Assert.AreEqual(item.Title, dto.Title);
            Assert.AreEqual(item.Description, dto.Description);
            Assert.AreEqual(item.Catalogue.Title, dto.CatalogueTitle);
            Assert.AreEqual(item.Price, dto.Price);
            Assert.AreEqual(item.Stock, dto.Stock);
            Assert.AreEqual(item.Brand, dto.Brand);
            Assert.AreEqual(item.Model, dto.Model);
            Assert.AreEqual(item.Category, dto.Category);
            Assert.AreEqual(item.StockUmbral, dto.StockUmbral);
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
                Price = 1,
                Stock = 1,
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
            Assert.AreEqual(item.Price, dto.Price);
            Assert.AreEqual(item.Stock, dto.Stock);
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
                Price = 1,
                Stock = 1,
                Brand = "BrandX",
                Model = "ModelY",
                Category = "CategoryZ",
                StockUmbral = 1
            };

            // Act
            Item item = dto.ToDomain(catalogue);

            // Assert
            Assert.AreEqual(5, item.Id);
            Assert.AreEqual(dto.Title, item.Title);
            Assert.AreEqual(dto.Description, item.Description);
            Assert.AreEqual(catalogue, item.Catalogue);
            Assert.AreEqual(item.Price, dto.Price);
            Assert.AreEqual(item.Stock, dto.Stock);
            Assert.AreEqual(dto.Brand, item.Brand);
            Assert.AreEqual(dto.Model, item.Model);
            Assert.AreEqual(dto.Category, item.Category);
            Assert.AreEqual(dto.StockUmbral, item.StockUmbral);
        }
        [TestMethod]
        public void GetAllItemDto_WhenGivenAListOfItems_ShouldReturnMappedDtos()
        {
            // Arrange
            var catalogue = new Catalogue();
            var item1 = new Item("Title1", "Description1", catalogue, 1, 1, "BrandX1", "ModelY1", "CategoryZ1");
            var item2 = new Item("Title2", "Description2", catalogue, 1, 1, "BrandX2", "ModelY2", "CategoryZ2");
            var item3 = new Item("Title3", "Description3", catalogue, 1, 1, "BrandX3", "ModelY3", "CategoryZ3");
            List<Item> itemList = new List<Item> { item1, item2, item3 };
            
            // Act
            var dtos = ItemDto.GetAllItemDto(itemList);

            // Assert
            Assert.AreEqual(itemList.Count, dtos.Count);

            Assert.AreEqual("Title1", dtos[0].Title);
            Assert.AreEqual("Description1", dtos[0].Description);
            Assert.AreEqual(catalogue.Title, dtos[0].CatalogueTitle);
            Assert.AreEqual(1, dtos[0].Price);
            Assert.AreEqual(1, dtos[0].Stock);
            Assert.AreEqual("BrandX1", dtos[0].Brand);
            Assert.AreEqual("ModelY1", dtos[0].Model);
            Assert.AreEqual("CategoryZ1", dtos[0].Category);
            Assert.AreEqual("Title2", dtos[1].Title);
            Assert.AreEqual("Description2", dtos[1].Description);
            Assert.AreEqual(catalogue.Title, dtos[1].CatalogueTitle);
            Assert.AreEqual(1, dtos[1].Price);
            Assert.AreEqual(1, dtos[1].Stock);
            Assert.AreEqual("BrandX2", dtos[1].Brand);
            Assert.AreEqual("ModelY2", dtos[1].Model);
            Assert.AreEqual("CategoryZ2", dtos[1].Category);
           
        }
    }
    
}