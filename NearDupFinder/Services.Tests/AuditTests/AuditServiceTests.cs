using Domain;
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
        public void GetByRange_ShouldReturnOnlyLogsWithinRange()
        {
            //Arrange
            var log1 = new AuditLogEntry{UserEmail = "a@mail.com", Action = "CreateItem", Details = "Catalogue = Electronics"};
            var log2 = new AuditLogEntry{UserEmail = "b@mail.com", Action = "delete User", Details = "Catalogue = Electronics"};    
            var log3 = new AuditLogEntry{UserEmail = "c@mail.com",  Action = "edit User", Details = "Catalogue = Electronics"};
            
            log1.Timestamp = DateTimeOffset.UtcNow.AddDays(-3);
            log2.Timestamp = DateTimeOffset.UtcNow.AddDays(-1);
            
            _service.SeedEntry(log1);
            _service.SeedEntry(log2);
            _service.SeedEntry(log3);
            
            var start = DateTimeOffset.UtcNow.AddDays(-2);
            var end = DateTimeOffset.UtcNow.AddHours(1);
            
            //Act
            var result = _service.GetByDate(start, end);
            
            //Assert
            Assert.AreEqual(2, result.Count());
            Assert.IsTrue(result.All(x => x.Timestamp >= start && x.Timestamp <= end));

        }
        
    }
}