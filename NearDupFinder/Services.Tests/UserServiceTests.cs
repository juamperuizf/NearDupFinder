using Repository;
using Services;
using Domain;
using Microsoft.EntityFrameworkCore;
using Services.DTOs;
using Repository.Interfaces;
using Repository.SqlRepository;
using Services.Audit;
using UserRepository = Repository.UserRepository;

namespace Services.Tests
{
    [TestClass]
    public class UserServiceTests
    {

        private IUserRepository _repo;
        private UserService _service;
        private UserDto _dto;
        private AuditService _auditService;
        private SqlContext _sqlContext;
        private HashSet<string> _adminR;
        private HashSet<string> _supervisorR;
        private HashSet<string> _adminSupervisorR;
        private User _user1;
        private User _user2;
        private User _user3;

        [TestInitialize]
        public void Setup()
        { 
            var dbName = Guid.NewGuid().ToString();
            var optionBuilder = new DbContextOptionsBuilder<SqlContext>();
            optionBuilder.UseInMemoryDatabase(dbName);
            _sqlContext = new SqlContext(optionBuilder.Options);
            _sqlContext.Database.EnsureDeleted();
            var auditLogRepo = new AuditLogRepository(_sqlContext);
            _auditService = new AuditService(auditLogRepo);
            _repo = new Repository.SqlRepository.UserRepository(_sqlContext);
            _service = new UserService(_repo, _auditService);
            DateTime BirthDate = new DateTime(2004, 1, 1);
            _adminR = new HashSet<string> { UserRoles.Admin };
            _supervisorR = new HashSet<string> { UserRoles.Supervisor };
            _adminSupervisorR = new HashSet<string> { UserRoles.Admin, UserRoles.Supervisor };
            User user = new User("Jane", "Smith", "jane@mail.com", BirthDate , "Passs456.", _adminR);
            _service.AddUser(user);
            _dto = UserDto.ToDto(user);
            _user1 = new User("Jane", "Smith", "otra1@mail.com", BirthDate , "Passs456.", _adminR);
            _user2 = new User("Jane", "Smith", "otra2@mail.com", BirthDate , "Passs456.", _adminR);
            _user3 = new User("Jane", "Smith", "otra3@mail.com", BirthDate , "Passs456.", _adminR);
        }

        [TestMethod]
        public void CreateUserService_WithValidRepository_ShouldCreateService()
        {

            Assert.IsNotNull(_service);
        }
        
        [TestMethod]
        public void CreateUserService_WithNullRepository_ShouldThrowException()
        {
            var ex = Assert.ThrowsException<ArgumentException>(() => new UserService(null, _auditService));
            Assert.AreEqual("Repository cant be null.", ex.Message);
        }
        
        [TestMethod]
        public void AddUser_ShouldDelegateToRepository()
        {
            User user = new User("Name", "surnmae", "Email@mail.com",  new DateTime(2004, 01,01), "1abcdP.kkk", _adminR);
            _service.AddUser(user);
            Assert.AreEqual(2, _service.GetAll().Count);
            Assert.AreSame(user, _service.GetAll()[1]);
        }
        
        [TestMethod]
        public void AddUser_WhenDuplicateUser_ShouldThrowException()
        {

            // Arrange
            _user1.Email = "Email@mail.com";
            _service.AddUser(_user1);

            // Act
            Exception ex = Assert.ThrowsException<ArgumentException>(() => _service.AddUser(_user1));

            // Assert
            Assert.AreEqual("User already in database.", ex.Message);

        }
 
        [TestMethod]
        public void AddUser_WhenUserIsNull_ShouldThrowException()
        {
            //Act
            Exception ex = Assert.ThrowsException<ArgumentException>(() => _service.AddUser(null));
            //Assert
            Assert.AreEqual("User cant be null.", ex.Message);
        }

        
        [TestMethod]
        public void SearchUser_WhenUserExists_ShouldReturnUser()
        {
            _user1.Email = "mail@mail.com";
            _service.AddUser(_user1);

            User result = _service.SearchUser(_user1.Email);

            Assert.AreEqual(_user1, result);
        }
        
        [TestMethod]
        public void SearchUser_WhenUserDoesNotExist_ShouldReturnNull()
        {
            _user1.Email = "Email@mail.com";
            _service.AddUser(_user1);
            
            User result = _service.SearchUser("EsteEmailNoExiste@mail.com");
            
            Assert.IsNull(result);
        }
        
        [TestMethod]
        public void SearchUser_WhenListIsEmpty_ShouldReturnNull()
        {
            
            User result = _service.SearchUser("Email@mail.com");
            
            Assert.IsNull(result);
        }
        
        [TestMethod]
        public void DeleteUser_WhenUserExists_ShouldDeleteUser()
        {
            User admin = new User("Jane", "Smith", "admin@mail.com", new DateTime(2004, 1, 1), "Passs456.", _adminR);
            _service.AddUser(admin);
          
            _user1.Email = "EmailA@mail.com";
           
            _user2.Email = "EmailB@mail.com";
            

            _service.AddUser(_user1);
            _service.AddUser(_user2);

            _service.DeleteUser(_user1.Email,admin.Email);

            Assert.IsNull(_service.SearchUser(_user1.Email));
            Assert.AreEqual(3, _service.GetAll().Count);
        }
        
        [TestMethod]
        public void DeleteUser_WhenUserDoesNotExist_ShouldThrowException()
        {
            // Arrange
            User admin = new User("Jane", "Smith", "admin@mail.com", new DateTime(2004, 1, 1), "Passs456.", _adminR);
            _service.AddUser(admin);
            _user1.Email = "EmailA@mail.com";
            _user2.Email = "EmailB@mail.com";
            _user3.Email = "EmailC@mail.com";

            _service.AddUser(_user1);
            _service.AddUser(_user2);
            _service.AddUser(_user3);

            // Act
            Exception ex = Assert.ThrowsException<ArgumentException>(() => _service.DeleteUser("mail@mail.com",admin.Email));

            // Assert
            Assert.AreEqual("No user with that email exists.", ex.Message);
        }
        
        [TestMethod]
        public void GetAll_ShouldReturnAllUsersFromRepository()
        {
            // Arrange
            
            _user1.Email = "EmailA@mail.com";
            _user2.Email = "EmailB@mail.com";
            

            _service.AddUser(_user1);
            _service.AddUser(_user2);

            // Act
            List<User> users = _service.GetAll();

            // Assert
            Assert.AreEqual(3, users.Count);
            }
        
        [TestMethod]
        public void CreateUser_WhenValidDto_ShouldCreateUserWithCorrectData()
        {
            // Arrange
            
            string password = "Password123.";
            User admin = new User("admiun", "admi", "admintest@mail.com", new DateTime(2004, 1, 1), "Passs456.", _adminR);
            _service.AddUser(admin);
            User user = new User("Test", "CreateUser", "CreateUserTest@mail.com", new DateTime(2004, 1, 1), "Passs456.", _adminR);
            UserDto dto = UserDto.ToDto(user);
            
            // Act
            
            User createdUser = _service.CreateUser(dto, password, admin.Email );

            // Assert
            Assert.IsNotNull(createdUser);
            Assert.AreEqual(dto.Name, createdUser.Name);
            Assert.AreEqual(dto.Surname, createdUser.Surname);
            Assert.AreEqual(dto.Email, createdUser.Email);
            Assert.AreEqual(dto.BirthDate, createdUser.BirthDate);
            Assert.IsTrue(createdUser.IsAdmin());
        }

        [TestMethod]
        public void CreateUser_WhenSupervisorTriesValidDto_ShouldThrowException()
        {
            // Arrange

            string password = "Password123.";
            User sup = new User("Jane", "Smith", "sup@mail.com", new DateTime(2004, 1, 1), "Passs456.",
                _supervisorR);
            _service.AddUser(sup);

            // Act
            Exception ex =
                Assert.ThrowsException<UnauthorizedAccessException>(() => _service.CreateUser(_dto, password, sup.Email));


            // Assert
            Assert.AreEqual(ex.Message, "Only a admin can create user." );
            }
        
        [TestMethod]
        public void EditUser_AdminCanEditUser_ShouldUpdateFields()
        {
            // Arrange
            string newPassword = "Newpass123.";
            User admin = new User("Jane", "Smith", "admin@mail.com", new DateTime(2004, 1, 1), "Passs456.", _adminR);
            _service.AddUser(admin);
            User user = new User("aaaa", "bbbbb", "edit@mail.com", new DateTime(2004, 1, 1), "Passs456.", _adminR);
            _service.AddUser(user);
            User u = new User("Jane", "Smith", "edit@mail.com", new DateTime(2004, 1, 1), "Passs456.", _adminR);
            UserDto dto = UserDto.ToDto(u);

            // Act
            User edited = _service.EditUser(dto, newPassword, true, admin.Email);

            // Assert
            Assert.AreEqual("Jane", edited.Name);
            Assert.AreEqual("Smith", edited.Surname);
            Assert.AreEqual(User.HashPassword(newPassword), edited.Password);
            Assert.IsTrue(edited.MustChangePassword);
        }

        [TestMethod]
        public void EditUser_WhenSupCanEditUser_ShouldThrowException()
        {
            // Arrange
            string newPassword = "Newpass123.";
            User sup = new User("Jane", "Smith", "admin@mail.com", new DateTime(2004, 1, 1), "Passs456.", _supervisorR);
            _service.AddUser(sup);
            User user = new User("aaaa", "bbbbb", "edit@mail.com", new DateTime(2004, 1, 1), "Passs456.", _adminR);
            _service.AddUser(user);
            User u = new User("Jane", "Smith", "edit@mail.com", new DateTime(2004, 1, 1), "Passs456.", _adminR);
            UserDto dto = UserDto.ToDto(u);

            // Act
            Exception ex =
                Assert.ThrowsException<UnauthorizedAccessException>(() => _service.EditUser(_dto, newPassword, false, sup.Email));
            
            //Assert
            Assert.AreEqual(ex.Message, "Only a admin can edit user.");
    }
        [TestMethod]
        public void EditUser_WhenUserDoesNotExist_ShouldThrowException()
        {
            // Arrange
            string newPassword = "Newpass123.";
            User admin = new User("Jane", "Smith", "admin@mail.com", new DateTime(2004, 1, 1), "Passs456.", _adminR);
            _service.AddUser(admin);
            User user = new User("aaaa", "bbbbb", "edit@mail.com", new DateTime(2004, 1, 1), "Passs456.", _adminR);
            User u = new User("Jane", "Smith", "edit@mail.com", new DateTime(2004, 1, 1), "Passs456.", _adminR);
            UserDto dto = UserDto.ToDto(u);

            // Act 
            Exception ex = Assert.ThrowsException<ArgumentException>(() => _service.EditUser(dto, newPassword,false, admin.Email));
            
            //Assert
            Assert.AreEqual("User to edit not found.", ex.Message);
        }
        
        [TestMethod]
        public void Login_WhenEmailAndPasswordAreCorrect_ShouldReturnUser()
        {
            // Arrange
            string email = "test@example.com";
            string password = "1abcdP.kkk";

            User user = new User("John", "Doe", email, DateTime.Now.AddYears(-25), password, _adminR)
            {
                MustChangePassword = false
            };
            _service.AddUser(user);

            // Act
            var result = _service.Login(email, password, false);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(email, result.Email);
        }
        
        [TestMethod]
        public void Login_WhenPasswordIncorrect_ShouldThrowUnauthorizedAccessException()
        {
            // Arrange
            string email = "john@example.com";
            string wrongPassword = "WrongPassword";
            User user = new User("John", "Doe", email, DateTime.Now.AddYears(-25), "Passs123.", _adminR);
            _service.AddUser(user);
            
            // Act
            Exception ex = Assert.ThrowsException<UnauthorizedAccessException>(() =>
                _service.Login(email, wrongPassword, false)
            );

            // Assert
            Assert.AreEqual("Incorrect password.", ex.Message);
        }
        
        [TestMethod]
        public void Login_WhenEmailOrPasswordIsNullOrWhiteSpace_ShouldThrowArgumentException()
        {
            // Arrange
            string emptyEmail = "";
            string password = "SomePassword";

            // Act
            Exception ex1 = Assert.ThrowsException<ArgumentException>(() =>
                _service.Login(emptyEmail, password, false)
            );

            Exception ex2 = Assert.ThrowsException<ArgumentException>(() =>
                    _service.Login("user@example.com", "   ", false) 
            );

            // Assert
            Assert.AreEqual("Email and password are required.", ex1.Message);
            Assert.AreEqual("Email and password are required.", ex2.Message);
        }
        [TestMethod]
        public void Login_WhenUserNotFound_ShouldThrowArgumentException()
        {
            // Arrange
            string email = "nonexistent@example.com";
            string password = "password123";

            // Act
            Exception ex = Assert.ThrowsException<ArgumentException>(() =>
                _service.Login(email, password, false)
            );

            // Assert
            Assert.AreEqual("User not found.", ex.Message);
        }
        [TestMethod]
        public void Login_WhenUserMustChangePassword_ShouldThrowException()
        {
            // Arrange
            string email = "user@example.com";
            string password = "Password123!";
            
            var user = new User("Name", "Surname", email, DateTime.Now.AddYears(-25), password, _adminR)
            {
                MustChangePassword = true
            };
            
            _service.AddUser(user);
    
            // Act 
            Exception ex = Assert.ThrowsException<UnauthorizedAccessException>(() => _service.Login(email, password, false));
           
            //Assert
            Assert.AreEqual("Should change password before accesing system.", ex.Message);
        }
        
        [TestMethod]
        public void ChangePassword_WhenValid_ShouldUpdatePasswordAndUnsetFlag()
        {
            // Arrange
            string newPassword = "NewPass456.";
            string confirmPassword = "NewPass456.";
            string email = "user@example.com";
            string password = "Password123!";
            var user = new User("Name", "Surname", email, DateTime.Now.AddYears(-25), password, _adminR);
            _service.AddUser(user);

            // Act
            _service.ChangePassword(user.Email, newPassword, confirmPassword);

            // Assert
            Assert.AreEqual(User.HashPassword(newPassword), user.Password);
            Assert.IsFalse(user.MustChangePassword);
        }
        
        [TestMethod]
        public void ChangePassword_WhenNewOrConfirmPasswordIsEmpty_ShouldThrowException()
        {
            // Arrange
            string newPassword = "";
            string confirmPassword = "SomePassword";
            string email = "user@example.com";
            string password = "Password123!";
            var user = new User("Name", "Surname", email, DateTime.Now.AddYears(-25), password, _adminR);
            _service.AddUser(user);
            
            // Act
            Exception ex = Assert.ThrowsException<ArgumentException>(() =>
                _service.ChangePassword(user.Email, newPassword, confirmPassword)
            );

            // Assert
            Assert.AreEqual("Should add new password in both fields.", ex.Message);

           
            ex = Assert.ThrowsException<ArgumentException>(() =>
                _service.ChangePassword(user.Email, "SomePassword", "")
            );

            Assert.AreEqual("Should add new password in both fields.", ex.Message);
        }
        
        
        [TestMethod]
        public void ChangePassword_WhenPasswordsDoNotMatch_ShouldThrowException()
        {
            // Arrange
            string newPassword = "Password123.";
            string confirmPassword = "Password456.";
            string email = "user@example.com";
            string password = "Password123!";
            var user = new User("Name", "Surname", email, DateTime.Now.AddYears(-25), password, _adminR);
            _service.AddUser(user);

            // Act
            Exception ex = Assert.ThrowsException<ArgumentException>(() =>
                _service.ChangePassword(user.Email, newPassword, confirmPassword)
            );

            // Assert
            Assert.AreEqual("Passwords do not match.", ex.Message);
        }
        [TestMethod]
        public void EditUser_CannotChangeLastAdminToSupervisor_ShouldThrowException()
        {
            // Arrange
            
            var actingUser = _service.SearchUser("jane@mail.com"); 
            var dto = new UserDto
            {
                Name = "Admin Mod",
                Surname = "Uno Mod",
                Email = "jane@mail.com",
                BirthDate = new DateTime(1990, 1, 1),
                IsAdmin= false, 
                IsSupervisor = true
            };
            
            // Act
            Exception ex = Assert.ThrowsException<InvalidOperationException>(() =>
                _service.EditUser(dto, "newpassword", false,  actingUser.Email)
            );

            // Assert
            Assert.AreEqual("Cant take away last admin role.", ex.Message);
        }
        
        [TestMethod]
        public void DeleteUser_WhenIsLastUser_ShouldThrowException()
        {
            User admin = new User("Jane", "Smith", "admin@mail.com", new DateTime(2004, 1, 1), "Passs456.", _adminR);
            _service.AddUser(admin);
                // Arrange
                var repo = new UserRepository();
                var service = new UserService(repo, _auditService);

                var user = new User("Admin", "Admin", "admin@mail.com", new DateTime(1990, 1, 1), "Pass.123", _adminSupervisorR);
                repo.AddUser(user);

                // Act
                Exception ex = Assert.ThrowsException<InvalidOperationException>(
                    () => service.DeleteUser(user.Email,admin.Email)
                );

                // Assert
                StringAssert.Contains(ex.Message, "Can not eliminate the last admin registrated.");
            }
        
        [TestMethod]
        public void DeleteUser_WhenIsLastAdmin_ShouldThrowException()
        {
            // Arrange
            var repo = new UserRepository();
            var service = new UserService(repo, _auditService);


            var admin = new User("Admin", "Admin", "admin@mail.com", new DateTime(1990, 1, 1), "Pass.123", _adminSupervisorR);
            var supervisor = new User("Sup", "Sup", "sup@mail.com", new DateTime(1995, 5, 5), "Pass.123", _supervisorR);
            repo.AddUser(admin);
            repo.AddUser(supervisor);

            // Act
            Exception ex = Assert.ThrowsException<InvalidOperationException>(
                () => service.DeleteUser(admin.Email,admin.Email)
            );

            // Assert
            StringAssert.Contains(ex.Message, "Can not eliminate the last admin registrated.");
        }

        [TestMethod]
        public void DeleteUser_WhenMultipleAdmins_ShouldDeleteSuccessfully()
        {
            // Arrange
            var repo = new UserRepository();
            var service = new UserService(repo, _auditService);


            var admin1 = new User("Admin", "Admin", "a1@mail.com", new DateTime(1990, 1, 1), "Pass.123", _adminSupervisorR);
            var admin2 = new User("Admin", "Admin", "a2@mail.com", new DateTime(1992, 1, 1), "Pass.123", _adminSupervisorR);
            repo.AddUser(admin1);
            repo.AddUser(admin2);

            // Act
            service.DeleteUser(admin1.Email,admin2.Email);

            // Assert
            var remaining = service.GetAll().ToList();
            Assert.AreEqual(1, remaining.Count);
            Assert.AreEqual(admin2.Email, remaining[0].Email);
        }

        [TestMethod]
        public void DeleteUser_WhenSupervisorAndAdminExist_ShouldDeleteSupervisor()
        {
            User admin = new User("Jane", "Smith", "admin@mail.com", new DateTime(2004, 1, 1), "Passs456.", _adminR);
            _service.AddUser(admin);
            // Arrange
            var repo = new UserRepository();
            var service = new UserService(repo, _auditService);


            var admin1 = new User("Admin", "Admin", "admin@mail.com", new DateTime(1990, 1, 1), "Pass.123", _adminSupervisorR);
            var supervisor = new User("Sup", "Sup", "sup@mail.com", new DateTime(1995, 5, 5), "Pass.123", _supervisorR);
            repo.AddUser(admin1);
            repo.AddUser(supervisor);

            // Act
            service.DeleteUser(supervisor.Email,admin.Email);

            // Assert
            var remaining = service.GetAll().ToList();
            Assert.AreEqual(1, remaining.Count);
            Assert.AreEqual(admin.Email, remaining[0].Email);
        }
        
        [TestMethod]
        public void CreateUser_ShouldLogAuditEntry()
        {
            // Arrange
            var actingUser = _service.SearchUser("jane@mail.com"); 
            var dto = new UserDto
            {
                Name = "Admin Mod",
                Surname = "Uno Mod",
                Email = "mail1@mail.com",
                BirthDate = new DateTime(1990, 1, 1),
                IsAdmin = true, 
                IsSupervisor = true
            };
            
            // Act
            _service.CreateUser(dto, "Pass1234.", actingUser.Email);

            // Assert
            var logs = _auditService.GetAll();
            Assert.AreEqual(1, logs.Count());
            var log = logs.First();
            Assert.AreEqual("Created user", log.Action);
            Assert.AreEqual(actingUser.Email, log.UserEmail);
            StringAssert.Contains(log.Details, $"Created user '{dto.Email}'.");
        }
        
        [TestMethod]
        public void EditUser_ShouldLogAuditEntry()
        {
            // Arrange
            var actingUser = _service.SearchUser("jane@mail.com");
            User user = new User("name", "surname", "mail1@mail.com", new DateTime(1990, 1, 1), "Pass1234.", _adminR);
            _repo.AddUser(user);
            var dto = UserDto.ToDto(user);
            
            // Act
            _service.EditUser(dto, "Pass1234.", false, actingUser.Email);

            // Assert
            var logs = _auditService.GetAll();
            Assert.AreEqual(1, logs.Count());
            var log = logs.First();
            Assert.AreEqual("Edited user", log.Action);
            Assert.AreEqual(actingUser.Email, log.UserEmail);
            StringAssert.Contains(log.Details, $"Edited user '{user.Email}'.");
        }


        [TestMethod]
        public void GetAllUserDto_WhenGivenAListOfUsers_ShouldReturnMappedDtos()
        {
            // Arrange
            var admin1 = new User("Admin", "Admin", "admfein@mail.com", new DateTime(1990, 1, 1), "Pass.123", _adminSupervisorR);
            var supervisor = new User("Sup", "Sup", "supfe@mail.com", new DateTime(1995, 5, 5), "Pass.123", _supervisorR);
            _service.AddUser(admin1);
            _service.AddUser(supervisor);
            // Act
            var users = _service.GetAllUserDto();

            // Assert
            Assert.AreEqual(users.Count, _service.GetAll().Count);
            Assert.AreEqual(users[0].Email, _service.GetAll()[0].Email);
        }

        [TestMethod]
        public void CreateFirstItem_ShouldCreate_ForPreCharge()
        {
            // Arrange
            
            
            // Act
            _service.CreateFirstUser("Admin", "Admin", "admfein@mail.com", new DateTime(1990, 1, 1), "Pass.123");

            // Assert
            Assert.IsTrue(_service.GetAll().Count>0);
        }
        
        [TestMethod]
        public void GetNotificationsForUser_WhenUserHasNotifications_ShouldReturnDtos()
        {
            // Arrange
            var item = new Item("Mouse", "Gamer", new Catalogue("c", "d"), 100, 1);
            var notif1 = new Notification(_user1, item);
            var notif2 = new Notification(_user1, item);

            _user1.Notifications.Add(notif1);
            _user1.Notifications.Add(notif2);
            _repo.UpdateUser(_user1);

            // Act
            var result = _service.GetNotificationsForUser(_user1.Email);

            // Assert
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual(result[0].Id, notif1.Id);
            Assert.AreEqual(result[1].Id, notif2.Id);
        }
        
        [TestMethod]
        public void GetNotificationsForUser_WhenUserDoesNotExist_ShouldThrowException()
        {
            var ex = Assert.ThrowsException<ArgumentException>(
                () => _service.GetNotificationsForUser("noexiste@mail.com"));

            Assert.AreEqual("User not found.", ex.Message);
        }
        
        [TestMethod]
        public void MarkNotificationAsRead_WhenValid_ShouldMarkAsRead()
        {
            // Arrange
            var item = new Item("TV", "4K", new Catalogue("c", "d"), 100, 2);
            var notif = new Notification(_user1, item);

            _user1.Notifications.Add(notif);
            _repo.UpdateUser(_user1);

            // Act
            _service.MarkNotificationAsRead(notif.Id, _user1.Email);

            // Assert
            var updated = _repo.SearchUser(_user1.Email);
            Assert.IsTrue(updated.Notifications.First().IsRead);
        }
        
        [TestMethod]
        public void HasUserChangedPassword_WhenMustChangePasswordIsTrue_ReturnsFalse()
        {
           
            // Arrange
            string email = "user@example.com";
            string password = "Password123!";
            var user = new User("Name", "Surname", email, DateTime.Now.AddYears(-25), password, _adminR);
            user.MustChangePassword = true;
            _service.AddUser(user);

            // Act
            var result = _service.HasUserChangedPassword("user@example.com");

            // Assert
            Assert.IsFalse(result);
        }
        
        [TestMethod]
        public void HasUserChangedPassword_WhenMustChangePasswordIsFalse_ReturnsTrue()
        {
           
            // Arrange
            string email = "user@example.com";
            string password = "Password123!";
            var user = new User("Name", "Surname", email, DateTime.Now.AddYears(-25), password, _adminR);
            user.MustChangePassword = false;
            _service.AddUser(user);

            // Act
            var result = _service.HasUserChangedPassword("user@example.com");

            // Assert
            Assert.IsTrue(result);
        }
    }
}