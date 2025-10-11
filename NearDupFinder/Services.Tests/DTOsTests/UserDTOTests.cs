using Domain;
using Services.DTOs;

namespace Services.Tests.DTOsTests
{
    [TestClass]
    public class UserDtoTests
    {
        [TestMethod]
        public void ToDto_ShouldMapAllFieldsAndAdminCorrectly()
        {
            // Arrange
            var birthDate = new DateTime(1990, 1, 1);

            var supervisor = new User("John", "Doe", "john@mail.com", birthDate, "Passs123.", User.Role.Supervisor);
            var admin = new User("Jane", "Smith", "jane@mail.com", birthDate, "Passs456.", User.Role.Admin);
            var adminSupervisor = new User("Alice", "Brown", "alice@mail.com", birthDate, "Passs789.", User.Role.AdminSupervisor);

            // Act
            var dtoSupervisor = UserDto.ToDto(supervisor);
            var dtoAdmin = UserDto.ToDto(admin);
            var dtoAdminSupervisor = UserDto.ToDto(adminSupervisor);

            // Assert - Supervisor
            Assert.AreEqual(supervisor.Name, dtoSupervisor.Name);
            Assert.AreEqual(supervisor.Surname, dtoSupervisor.Surname);
            Assert.AreEqual(supervisor.Email, dtoSupervisor.Email);
            Assert.AreEqual(supervisor.BirthDate, dtoSupervisor.BirthDate);
            Assert.IsFalse(dtoSupervisor.EsAdmin);

            // Assert - Admin
            Assert.AreEqual(admin.Name, dtoAdmin.Name);
            Assert.AreEqual(admin.Surname, dtoAdmin.Surname);
            Assert.AreEqual(admin.Email, dtoAdmin.Email);
            Assert.AreEqual(admin.BirthDate, dtoAdmin.BirthDate);
            Assert.IsTrue(dtoAdmin.EsAdmin);

            // Assert - AdminSupervisor
            Assert.AreEqual(adminSupervisor.Name, dtoAdminSupervisor.Name);
            Assert.AreEqual(adminSupervisor.Surname, dtoAdminSupervisor.Surname);
            Assert.AreEqual(adminSupervisor.Email, dtoAdminSupervisor.Email);
            Assert.AreEqual(adminSupervisor.BirthDate, dtoAdminSupervisor.BirthDate);
            Assert.IsTrue(dtoAdminSupervisor.EsAdmin);
        }
    }
}