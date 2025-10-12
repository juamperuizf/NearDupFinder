using Domain;
using Repository;
using Repository.Interfaces;
using Services;
using Services.DTOs;

namespace ServicesTests
{
    [TestClass]
    public class CatalogueServicesTests
    {

        private ICatalogueList _repo;
        private CatalogueServices _service;

        [TestInitialize]
        public void Setup()
        {
            _repo = new CatalogueList();
            _service = new CatalogueServices(_repo);
        }

        [TestMethod]
        public void CreateCatalogue_WhenIsValid_ShouldPersistAndReturnDto()
        {
            // Arrange
            var dto = new CatalogueDto { Title = "Electrónica", Description = "General" };

            // Act
             _service.CreateCatalogue(dto);
             var result = _repo.SearchCatalogue("Electrónica");

            // Assert
            Assert.AreEqual(1, _repo.Catalogues.Count);
            Assert.AreEqual("Electrónica", result.Title);
            Assert.AreEqual("General", result.Description);
        }
        
    }
}
