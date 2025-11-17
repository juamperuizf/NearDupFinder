using Microsoft.EntityFrameworkCore;
using Repository.SqlRepository;

namespace Repository.Test;
using Repository.Interfaces;
using Repository;
using Domain;

[TestClass]
public class LogListTests
{
    private IAuditLogRepository _list;
    private SqlContext _sqlContext;

    [TestInitialize]
    public void Setup()
    {
        var optionBuilder = new DbContextOptionsBuilder<SqlContext>();
        optionBuilder.UseInMemoryDatabase("TestDb");
        _sqlContext = new SqlContext(optionBuilder.Options);
        _sqlContext.Database.EnsureDeleted();
        _list = new AuditLogRepository(_sqlContext);

    }
    
    [TestMethod]
    public void Add_ShouldAddEntryToDatabase()
    {
        // Arrange
        var entry = new AuditLogEntry
        {
            UserEmail = "test@example.com",
            Action = "Test Action",
            Details = "Some details"
        };

        // Act
        _list.Add(entry);

        // Assert
        var savedEntry = _sqlContext.AuditLogs.FirstOrDefault();
        Assert.IsNotNull(savedEntry);
        Assert.AreEqual("test@example.com", savedEntry.UserEmail);
        Assert.AreEqual("Test Action", savedEntry.Action);
        Assert.AreEqual("Some details", savedEntry.Details);
    }
    
    [TestMethod]
    public void Add_ShouldThrowException_WhenEntryIsNull()
    {
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => _list.Add(null));

        
    }
    
}