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
            user.Name = "nombre";
            _service.AddUser(user);

            CollectionAssert.AreEqual(new List<User> { user }, _repo.GetAll());
        }
        
        [TestMethod]
        public void SearchUser_WhenUserExists_ShouldReturnUser()
        {
            User user = new User();
            user.Name = "nombre";
            _repo.AddUser(user);

            User result = _service.SearchUser(user.Name);

            Assert.AreEqual(user, result);
        }
        
        [TestMethod]
        public void SearchUser_WhenUserDoesNotExist_ShouldReturnNull()
        {
            User user = new User();
            user.Name = "nombre";
            _repo.AddUser(user);
            
            User result = _service.SearchUser("EsteNombreNoExiste");
            
            Assert.IsNull(result);
        }
        
        [TestMethod]
        public void SearchUser_WhenListIsEmpty_ShouldReturnNull()
        {
            
            User result = _service.SearchUser("nombre");
            
            Assert.IsNull(result);
        }
        
    }
}