using Services.Audit;

namespace ServicesTests.Audit
{
    [TestClass]
    public class AuditServiceTests
    {
        private AuditService _service;


        [TestInitialize]
        public void Setup()
        {
            _service = new AuditService();
        }
        
        [TestMethod]
        public void Log_ShouldAddEntryToList()
        {
            // Arrange
            


            // Act
            _service.Log("user@example.com", "CreateItem", "Catalogue=Electronics");


            // Assert
            var entries = _service.GetAll().ToList();
            Assert.AreEqual(1, entries.Count, "Expected one audit entry.");
            Assert.AreEqual("user@example.com", entries[0].UserEmail);
            Assert.AreEqual("CreateItem", entries[0].Action);
            Assert.AreEqual("Catalogue=Electronics", entries[0].Details);
        }
        
        [TestMethod]
        public void Log_ShouldSetTimestampInUtc()
        {
            // Arrange
            var service = new AuditService();


            // Act
            service.Log("user@example.com", "EditItem",  "Updated title");


            var entry = service.GetAll().First();


            // Assert
            Assert.AreNotEqual(default(DateTime), entry.Timestamp);
            Assert.AreEqual(DateTimeKind.Utc, entry.Timestamp.Kind);
        }
        
        
    }
}