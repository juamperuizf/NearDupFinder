using Repository;
using Services;
using Domain;
using Repository.Interfaces;
using Services.DTOs;

namespace Services.Tests
{
    [TestClass]
    public class UserServiceTests
    {

        private IUserList _repo;
        private UserService _service;

        [TestInitialize]
        public void Setup()
        {
            _repo = new UserList();
            _service = new UserService(_repo);
        }

        [TestMethod]
        public void CreateUserService_WithValidRepository_ShouldCreateService()
        {
            // Arrange


            // Act


            // Assert
            Assert.IsNotNull(_service);
        }
        
        [TestMethod]
        public void CreateUserService_WithNullRepository_ShouldThrowException()
        {
            //Arrange
            // Act
            // Assert
            var ex = Assert.ThrowsException<ArgumentException>(() => new UserService(null));
            Assert.AreEqual("El repositorio no puede ser nulo", ex.Message);
        }
        
        [TestMethod]
        public void AddUser_ShouldDelegateToRepository()
        {
            User user = new User();
            user.Email = "Email@mail.com";
            _service.AddUser(user);

            CollectionAssert.AreEqual(new List<User> { user }, _service.GetAll());
        }
        
        [TestMethod]
        public void AddUser_WhenDuplicateUser_ShouldThrowException()
        {

            // Arrange
            User user = new User();
            user.Email = "Email@mail.com";
            _service.AddUser(user);

            // Act
            Exception ex = Assert.ThrowsException<ArgumentException>(() => _service.AddUser(user));

            // Assert
            Assert.AreEqual("El user ya fue agregado a la lista", ex.Message);

        }
 
        [TestMethod]
        public void AddUser_WhenUserIsNull_ShouldThrowException()
        {
            //Arrange
            //Act
            Exception ex = Assert.ThrowsException<ArgumentException>(() => _service.AddUser(null));
            //Assert
            Assert.AreEqual("El user no puede ser nulo", ex.Message);
        }
        
        [TestMethod]
        public void SearchUser_WhenUserExists_ShouldReturnUser()
        {
            User user = new User();
            user.Email = "mail@mail.com";
            _service.AddUser(user);

            User result = _service.SearchUser(user.Email);

            Assert.AreEqual(user, result);
        }
        
        [TestMethod]
        public void SearchUser_WhenUserDoesNotExist_ShouldReturnNull()
        {
            User user = new User();
            user.Email = "Email@mail.com";
            _service.AddUser(user);
            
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
            User user1 = new User();
            user1.Email = "EmailA@mail.com";
            User user2 = new User();
            user2.Email = "EmailB@mail.com";
            

            _service.AddUser(user1);
            _service.AddUser(user2);

            _service.DeleteUser(user1.Email);

            Assert.IsNull(_service.SearchUser(user1.Email));
            Assert.AreEqual(1, _service.GetAll().Count);
        }
        
        [TestMethod]
        public void DeleteUser_WhenUserDoesNotExist_ShouldThrowException()
        {
            // Arrange

            User u1 = new User();
            u1.Email = "EmailA@mail.com";
            User u2 = new User();
            u2.Email = "EmailB@mail.com";
            User u3 = new User();
            u3.Email = "EmailC@mail.com";

            _service.AddUser(u1);
            _service.AddUser(u2);
            _service.AddUser(u3);

            // Act
            Exception ex = Assert.ThrowsException<ArgumentException>(() => _service.DeleteUser("mail@mail.com"));

            // Assert
            Assert.AreEqual("No existe un user con el Email especificado", ex.Message);
        }
        
        [TestMethod]
        public void GetAll_ShouldReturnAllUsersFromRepository()
        {
            // Arrange
            User user1 = new User();
            user1.Email = "EmailA@mail.com";
            User user2 = new User();
            user2.Email = "EmailB@mail.com";
            

            _service.AddUser(user1);
            _service.AddUser(user2);

            // Act
            List<User> users = _service.GetAll();

            // Assert
            CollectionAssert.AreEqual(new List<User> { user1, user2 }, users);
        }
        
        [TestMethod]
        public void Login_WhenUserExistsAndPasswordMatches_ShouldReturnSuccessTrue()
        {
            // Arrange
            var user = new User();
            user.Name = "Admin";
            user.Surname = "Root";
            user.Email = "admin@mail.com";
            user.Password = "ABab12@#%";
            user.UserRole = User.Role.Admin;
            _service.AddUser(user);

            var dto = new LoginDto
            {
                Email = "admin@mail.com",
                Password = "ABab12@#%"
            };

            // Act
            var result = _service.Login(dto);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual("Admin", result.Name);
            Assert.AreEqual("Root", result.Surname);
            Assert.AreEqual("Admin", result.Role);
            Assert.IsNull(result.ErrorMessage);
        }
        
        [TestMethod]
        public void Login_WhenUserDoesNotExist_ShouldReturnError()
        {
            // Arrange
            var dto = new LoginDto
            {
                Email = "noexiste@mail.com",
                Password = "ABab12@#%"
            };

            // Act
            var result = _service.Login(dto);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Usuario no encontrado", result.ErrorMessage);
        }

        [TestMethod]
        public void Login_WhenPasswordIncorrect_ShouldReturnError()
        {
            // Arrange
            var user = new User();
            user.Name = "Juan";
            user.Surname = "Perez";
            user.Email = "juan@mail.com";
            user.Password = "ABab12@#%";
            user.UserRole = User.Role.Supervisor;
            _service.AddUser(user);

            var dto = new LoginDto
            {
                Email = "juan@mail.com",
                Password = "wABab12@#%"
            };

            // Act
            var result = _service.Login(dto);

            // Assert
            Assert.IsFalse(result.Success);
            Assert.AreEqual("Contraseña incorrecta", result.ErrorMessage);
        }
        
        [TestMethod]
        public void Login_WhenDtoIsNull_ShouldThrowException()
        {
            // Act
            var ex = Assert.ThrowsException<ArgumentException>(() => _service.Login(null));

            // Assert
            Assert.AreEqual("El DTO no puede ser nulo", ex.Message);
        }

    }
}