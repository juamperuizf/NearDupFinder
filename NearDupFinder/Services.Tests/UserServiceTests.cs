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
        
        
        
        
    }
}