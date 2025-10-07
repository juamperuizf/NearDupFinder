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
        
        [TestMethod]
        public void CreateItemService_WithNullRepository_ShouldThrowException()
        {
            //Arrange
            // Act
            // Assert
            var ex = Assert.ThrowsException<ArgumentException>(() => new ItemService(null));
            Assert.AreEqual("El repositorio no puede ser nulo", ex.Message);
        }
    }
}