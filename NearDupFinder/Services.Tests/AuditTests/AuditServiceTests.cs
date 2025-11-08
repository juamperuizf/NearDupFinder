using Domain;
using Services.Audit;

namespace ServicesTests.Audit
{
    [TestClass]
    public class AuditServiceTests
    {
        private AuditService _service;
        private string _testFilePath;


        [TestInitialize]
        public void Setup()
        {
            
            _service = new AuditService();
            _testFilePath = Path.Combine(Path.GetTempPath(), $"audit_test_{Guid.NewGuid()}.csv");
        }
        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(_testFilePath))
            {
                File.Delete(_testFilePath);
            }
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
        [TestMethod]
        public void ExportToCsv_ShouldFilterDataAndWriteCorrectFormat()
        {
            
            // Arrange
            var log1 = new AuditLogEntry{UserEmail = "a@mail.com", Action = "CreateItem", Details = "Catalogue = Electronics"};
            var log2 = new AuditLogEntry{UserEmail = "b@mail.com", Action = "delete User", Details = "Catalogue = Electronics"};    
            var log3 = new AuditLogEntry{UserEmail = "c@mail.com",  Action = "edit User", Details = "Catalogue = Electronics"};
            
            log1.Timestamp = DateTimeOffset.UtcNow.AddHours(-5);
            log2.Timestamp = DateTimeOffset.UtcNow.AddHours(-1);
            log3.Timestamp = DateTimeOffset.UtcNow.AddDays(-10);
            
            _service.SeedEntry(log1);
            _service.SeedEntry(log2);
            _service.SeedEntry(log3);
            var start = DateTimeOffset.UtcNow.AddDays(-7).DateTime;
            var end = DateTimeOffset.UtcNow.AddHours(1).DateTime;
            
            // ACT
            _service.ExportToCsv(_testFilePath, start, end);

            // ASSERT
            Assert.IsTrue(File.Exists(_testFilePath));

         
            var lines = File.ReadAllLines(_testFilePath).ToList();
            Assert.AreEqual(3, lines.Count);
            Assert.AreEqual("Timestamp, UserEmail, Action, Details", lines.First());
            
            var exportedLog1 = lines[1].Split(',');
            Assert.AreEqual("a@mail.com", exportedLog1[1]);
            Assert.AreEqual("CreateItem", exportedLog1[2]);
            DateTimeOffset logTimestamp;
            Assert.IsTrue(DateTimeOffset.TryParse(exportedLog1[0], out logTimestamp));
        }
    }
}