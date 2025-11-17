using Domain;
using Services.Audit;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using Repository;
using Repository.Interfaces;
using Repository.SqlRepository;

namespace ServicesTests.AuditTests
{
    [TestClass]
    public class AuditServiceTests
    {
        private AuditService _service;
        private IAuditLogRepository _repo;
        private SqlContext _sqlContext;
        private string _testFilePathX;
        private string _testFilePathC;


        [TestInitialize]
        public void Setup()
        {

            var dbName = Guid.NewGuid().ToString();
            var optionBuilder = new DbContextOptionsBuilder<SqlContext>();
            optionBuilder.UseInMemoryDatabase(dbName);
            _sqlContext = new SqlContext(optionBuilder.Options);
            _sqlContext.Database.EnsureDeleted();
            _repo = new AuditLogRepository(_sqlContext);
            _service = new AuditService(_repo);
            _testFilePathC = Path.Combine(Path.GetTempPath(), $"audit_test_{Guid.NewGuid()}.csv");
            _testFilePathX = Path.Combine(Path.GetTempPath(), $"audit_test_{Guid.NewGuid()}.xlsx");
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(_testFilePathC))
            {
                File.Delete(_testFilePathC);
            }
            if (File.Exists(_testFilePathX))
            {
                File.Delete(_testFilePathX);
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
            var log1 = new AuditLogEntry
                { UserEmail = "a@mail.com", Action = "CreateItem", Details = "Catalogue = Electronics" };
            var log2 = new AuditLogEntry
                { UserEmail = "b@mail.com", Action = "delete User", Details = "Catalogue = Electronics" };
            var log3 = new AuditLogEntry
                { UserEmail = "c@mail.com", Action = "edit User", Details = "Catalogue = Electronics" };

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
            var log1 = new AuditLogEntry
                { UserEmail = "a@mail.com", Action = "CreateItem", Details = "Catalogue = Electronics" };
            var log2 = new AuditLogEntry
                { UserEmail = "b@mail.com", Action = "delete User", Details = "Catalogue = Electronics" };
            var log3 = new AuditLogEntry
                { UserEmail = "c@mail.com", Action = "edit User", Details = "Catalogue = Electronics" };

            log1.Timestamp = DateTimeOffset.UtcNow.AddHours(-5);
            log2.Timestamp = DateTimeOffset.UtcNow.AddHours(-1);
            log3.Timestamp = DateTimeOffset.UtcNow.AddDays(-10);

            _service.SeedEntry(log1);
            _service.SeedEntry(log2);
            _service.SeedEntry(log3);
            var start = DateTimeOffset.UtcNow.AddDays(-7).DateTime;
            var end = DateTimeOffset.UtcNow.AddHours(1).DateTime;

            // ACT
            _service.ExportToCsv(_testFilePathC, start, end);

            // ASSERT
            Assert.IsTrue(File.Exists(_testFilePathC));


            var lines = File.ReadAllLines(_testFilePathC).ToList();
            Assert.AreEqual(3, lines.Count);
            Assert.AreEqual("Timestamp, UserEmail, Action, Details", lines.First());

            var exportedLog1 = lines[1].Split(',');
            Assert.AreEqual("a@mail.com", exportedLog1[1]);
            Assert.AreEqual("CreateItem", exportedLog1[2]);
            DateTimeOffset logTimestamp;
            Assert.IsTrue(DateTimeOffset.TryParse(exportedLog1[0], out logTimestamp));
        }

        [TestMethod]
        public void ExportToXlsx_ShouldFilterDataAndWriteCorrectWorkbookContent()
        {
            // Arrange
            // Rango: Últimos 7 días hasta 1 hora en el futuro
            var start = DateTimeOffset.UtcNow.AddDays(-7);
            var end = DateTimeOffset.UtcNow.AddHours(1);

            var log1 = new AuditLogEntry
                { UserEmail = "a@mail.com", Action = "CreateItem", Details = "Catalogue = Electronics" };
            var log2 = new AuditLogEntry
                { UserEmail = "b@mail.com", Action = "delete User", Details = "Catalogue = Electronics" };
            var log3 = new AuditLogEntry
                { UserEmail = "c@mail.com", Action = "edit User", Details = "Catalogue = Electronics" };
            log1.Timestamp = DateTimeOffset.UtcNow.AddHours(-5);
            log2.Timestamp = DateTimeOffset.UtcNow.AddHours(-1);
            log3.Timestamp = DateTimeOffset.UtcNow.AddDays(-10);
            _service.SeedEntry(log1);
            _service.SeedEntry(log2);
            _service.SeedEntry(log3);

            // ACT
            _service.ExportToXlsx(_testFilePathX, start, end);

            // ASSERT
            Assert.IsTrue(File.Exists(_testFilePathX), "El archivo XLSX debería haber sido creado.");

            using var workbook = new XLWorkbook(_testFilePathX);
            var worksheet = workbook.Worksheet("AuditLog");

            Assert.AreEqual(3, worksheet.LastRowUsed().RowNumber());
            Assert.AreEqual("Timestamp", worksheet.Cell(1, 1).Value.ToString());
            Assert.AreEqual("UserEmail", worksheet.Cell(1, 2).Value.ToString());
            Assert.AreEqual("a@mail.com", worksheet.Cell(2, 2).Value.ToString());
            Assert.AreEqual("CreateItem", worksheet.Cell(2, 3).Value.ToString());
            Assert.IsTrue(worksheet.Cell(2, 1).DataType == XLDataType.DateTime);
        }

    }
}
