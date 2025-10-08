using Repository;
using Services;
using Domain;
using Repository.Interfaces;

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

            CollectionAssert.AreEqual(new List<User> { user }, _repo.GetAll());
        }
        
        [TestMethod]
        public void AddUser_WhenDuplicateUser_ShouldThrowException()
        {

            // Arrange
            User user = new User();
            user.Email = "Email@mail.com";
            _repo.AddUser(user);

            // Act
            Exception ex = Assert.ThrowsException<ArgumentException>(() => _repo.AddUser(user));

            // Assert
            Assert.AreEqual("El user ya fue agregado a la lista", ex.Message);

        }
 
        [TestMethod]
        public void AddUser_WhenUserIsNull_ShouldThrowException()
        {
            //Arrange
            //Act
            Exception ex = Assert.ThrowsException<ArgumentException>(() => _repo.AddUser(null));
            //Assert
            Assert.AreEqual("El user no puede ser nulo", ex.Message);
        }

        
        [TestMethod]
        public void SearchUser_WhenUserExists_ShouldReturnUser()
        {
            User user = new User();
            user.Email = "mail@mail.com";
            _repo.AddUser(user);

            User result = _service.SearchUser(user.Email);

            Assert.AreEqual(user, result);
        }
        
        [TestMethod]
        public void SearchUser_WhenUserDoesNotExist_ShouldReturnNull()
        {
            User user = new User();
            user.Email = "Email";
            _repo.AddUser(user);
            
            User result = _service.SearchUser("EsteEmailNoExiste");
            
            Assert.IsNull(result);
        }
        
        [TestMethod]
        public void SearchUser_WhenListIsEmpty_ShouldReturnNull()
        {
            
            User result = _service.SearchUser("Email");
            
            Assert.IsNull(result);
        }
        
        [TestMethod]
        public void DeleteUser_WhenUserExists_ShouldDeleteUser()
        {
            User user1 = new User();
            user1.Email = "EmailA";
            User user2 = new User();
            user2.Email = "EmailB";
            

            _repo.AddUser(user1);
            _repo.AddUser(user2);

            _service.DeleteUser(user1.Email);

            Assert.IsNull(_repo.SearchUser(user1.Email));
            Assert.AreEqual(1, _repo.GetAll().Count);
        }
        
       
        [TestMethod]
        public void DeleteUser_WhenUserDoesNotExist_ShouldThrowException()
        {
            Exception ex = Assert.ThrowsException<ArgumentException>(() => _service.DeleteUser("EsteEmailNoExiste"));
            Assert.AreEqual("No existe un user con el Email especificado", ex.Message);
        }
        
        [TestMethod]
        public void GetAll_ShouldReturnAllUsersFromRepository()
        {
            // Arrange
            User user1 = new User();
            user1.Email = "EmailA";
            User user2 = new User();
            user2.Email = "EmailB";
            

            _repo.AddUser(user1);
            _repo.AddUser(user2);

            // Act
            List<User> users = _service.GetAll();

            // Assert
            CollectionAssert.AreEqual(new List<User> { user1, user2 }, users);
        }
        
    }
}