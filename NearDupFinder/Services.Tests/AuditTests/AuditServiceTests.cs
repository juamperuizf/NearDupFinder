using Services.Audit;

namespace ServicesTests.Audit
{
    [TestClass]
    public class AuditServiceTests
    {
        [TestMethod]
        public void Log_ShouldAddEntryToList()
        {
            // Arrange
            var service = new AuditService();


            // Act
            service.Log("user@example.com", "CreateItem", "Item", "123", "Catalogue=Electronics");


            // Assert
            var entries = service.GetAll().ToList();
            Assert.AreEqual(1, entries.Count, "Expected one audit entry.");
            Assert.AreEqual("user@example.com", entries[0].UserEmail);
            Assert.AreEqual("CreateItem", entries[0].Action);
            Assert.AreEqual("Item", entries[0].EntityType);
            Assert.AreEqual("123", entries[0].EntityId);
            Assert.AreEqual("Catalogue=Electronics", entries[0].Details);
        }
        
        [TestMethod]
        public void Log_ShouldSetTimestampInUtc()
        {
            // Arrange
            var service = new AuditService();


            // Act
            service.Log("user@example.com", "EditItem", "Item", "321", "Updated title");


            var entry = service.GetAll().First();


            // Assert
            Assert.AreNotEqual(default(DateTime), entry.Timestamp);
            Assert.AreEqual(DateTimeKind.Utc, entry.Timestamp.Kind);
        }
        
    }
}