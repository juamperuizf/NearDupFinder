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
            HashSet<string> adminR = new HashSet<string> { UserRoles.Admin };
            HashSet<string> supervisorR = new HashSet<string> { UserRoles.Supervisor };
            HashSet<string> adminSupervisorR = new HashSet<string> { UserRoles.Admin, UserRoles.Supervisor };
            var supervisor = new User("John", "Doe", "john@mail.com", birthDate, "Passs123.", supervisorR);
            var admin = new User("Jane", "Smith", "jane@mail.com", birthDate, "Passs456.", adminR);
            var adminSupervisor = new User("Alice", "Brown", "alice@mail.com", birthDate, "Passs789.", adminSupervisorR);

            // Act
            var dtoSupervisor = UserDto.ToDto(supervisor);
            var dtoAdmin = UserDto.ToDto(admin);
            var dtoAdminSupervisor = UserDto.ToDto(adminSupervisor);

            // Assert - Supervisor
            Assert.AreEqual(supervisor.Name, dtoSupervisor.Name);
            Assert.AreEqual(supervisor.Surname, dtoSupervisor.Surname);
            Assert.AreEqual(supervisor.Email, dtoSupervisor.Email);
            Assert.AreEqual(supervisor.BirthDate, dtoSupervisor.BirthDate);
            Assert.IsFalse(dtoSupervisor.IsAdmin);

            // Assert - Admin
            Assert.AreEqual(admin.Name, dtoAdmin.Name);
            Assert.AreEqual(admin.Surname, dtoAdmin.Surname);
            Assert.AreEqual(admin.Email, dtoAdmin.Email);
            Assert.AreEqual(admin.BirthDate, dtoAdmin.BirthDate);
            Assert.IsTrue(dtoAdmin.IsAdmin);

            // Assert - AdminSupervisor
            Assert.AreEqual(adminSupervisor.Name, dtoAdminSupervisor.Name);
            Assert.AreEqual(adminSupervisor.Surname, dtoAdminSupervisor.Surname);
            Assert.AreEqual(adminSupervisor.Email, dtoAdminSupervisor.Email);
            Assert.AreEqual(adminSupervisor.BirthDate, dtoAdminSupervisor.BirthDate);
            Assert.IsTrue(dtoAdminSupervisor.IsAdmin);
        }
        
        [TestMethod]
        public void GetAllUserDto_WhenGivenAListOfUsers_ShouldReturnMappedDtos()
        {
            
            // Arrange
            HashSet<string> adminR = new HashSet<string> { UserRoles.Admin };
            HashSet<string> supervisorR = new HashSet<string> { UserRoles.Supervisor };
            HashSet<string> adminSupervisorR = new HashSet<string> { UserRoles.Admin, UserRoles.Supervisor };
            DateTime birthDate = new DateTime(1990, 5, 20);
            User user1 = new User("Juan", "Perez", "juan@mail.com", birthDate, "1234aBcd.", supervisorR);
            User user2 = new User("Ana", "Gomez", "ana@mail.com", new DateTime(1995, 8, 15), "abCd5fdfd.d",
                adminR);
            User user3 = new User("Luis", "Lopez", "luis@mail.com", new DateTime(1985, 1, 10), "dsfds2.Dxyz",
                adminSupervisorR);
            List<User> users = new List<User>() { user1, user2, user3 };
            

            // Act
            List<UserDto> dtos = UserDto.GetAllUserDto(users);

            // Assert
            Assert.AreEqual(users.Count, dtos.Count);

            Assert.AreEqual("Juan", dtos[0].Name);
            Assert.AreEqual("Perez", dtos[0].Surname);
            Assert.AreEqual("juan@mail.com", dtos[0].Email);
            Assert.AreEqual(birthDate, dtos[0].BirthDate);
            Assert.IsFalse(dtos[0].IsAdmin); // Supervisor no es admin

            Assert.IsTrue(dtos[1].IsAdmin);  // Admin
            Assert.IsTrue(dtos[2].IsAdmin);  // AdminSupervisor
        }
    }
}