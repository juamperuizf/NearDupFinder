using Repository;
using Services;

namespace Services.Tests
{
    [TestClass]
    public class ItemServiceTests
    {
        [TestMethod]
        public void CreateItemService_WithValidRepository_ShouldCreateService()
        {
            // Arrange
            ItemList repo = new ItemList();

            // Act
            ItemService service = new ItemService(repo);

            // Assert
            Assert.IsNotNull(service);
        }
    }
}