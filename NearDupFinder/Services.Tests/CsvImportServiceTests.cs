using System.Text;
using Domain;
using Repository;
using Services;

namespace ServicesTests
{
    [TestClass]
    public class CsvImportServiceTests
    {
        private CatalogueRepositoryInMemory _repo;
        private CsvImportService _service;

        [TestInitialize]
        public void Setup()
        {
            _repo = new CatalogueRepositoryInMemory();
            _service = new CsvImportService(_repo);
        }

        private static Stream ToStream(string csvContent)
        {
            return new MemoryStream(Encoding.UTF8.GetBytes(csvContent));
        }

        [TestMethod]
        public async Task ImportAsync_WhenValidCsv_ShouldCreateItemAndCatalogue()
        {
            string csv = "ID,Title,Brand,Model,Description,Category,Catalogue\n" +
                         ",Televisor,Samsung,QLED,Smart TV,Electrónica,Cat1";
            var stream = ToStream(csv);

            var items = await _service.ImportAsync(stream);

            Assert.AreEqual(1, items.Count);
            Assert.AreEqual("Televisor", items[0].Title);
            Assert.AreEqual("Samsung", items[0].Brand);
            Assert.AreEqual("Cat1", _repo.GetCatalogues().First().Title);
        }

        [TestMethod]
        public async Task ImportAsync_WhenIdIsEmpty_ShouldAssignInternalId()
        {
            string csv = "ID,Title,Brand,Model,Description,Category,Catalogue\n" +
                         ",Producto,,Modelo,Desc,Cat,Cat1";
            var stream = ToStream(csv);

            var items = await _service.ImportAsync(stream);

            Assert.IsTrue(items[0].Id > 0);
        }

        [TestMethod]
        public async Task ImportAsync_WhenCatalogueAlreadyExists_ShouldReuseIt()
        {
            var cat = new Catalogue("CatExistente", "Desc");
            _repo.AddCatalogue(cat);

            string csv = "ID,Title,Brand,Model,Description,Category,Catalogue\n" +
                         ",Prod,,Modelo,Desc,Cat,CatExistente";
            var stream = ToStream(csv);

            await _service.ImportAsync(stream);

            Assert.AreEqual(1, _repo.GetCatalogues().Count);
        }

        [TestMethod]
        public async Task ImportAsync_WhenMoreThan15Rows_ShouldThrow()
        {
            var sb = new StringBuilder("ID,Title,Brand,Model,Description,Category,Catalogue\n");
            for (int i = 0; i < 16; i++)
                sb.AppendLine($",T{i},B{i},M{i},D{i},C{i},Cat{i}");
            var stream = ToStream(sb.ToString());

            await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _service.ImportAsync(stream));
        }

        [TestMethod]
        public async Task ImportAsync_WhenMissingTitle_ShouldThrow()
        {
            string csv = "ID,Title,Brand,Model,Description,Category,Catalogue\n" +
                         ",,B,M,D,C,Cat1";
            var stream = ToStream(csv);

            await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _service.ImportAsync(stream));
        }

        [TestMethod]
        public async Task ImportAsync_WhenIdIsInvalidFormat_ShouldThrow()
        {
            string csv = "ID,Title,Brand,Model,Description,Category,Catalogue\n" +
                         "abc,Prod,B,M,D,C,Cat1";
            var stream = ToStream(csv);

            await Assert.ThrowsExceptionAsync<FormatException>(() => _service.ImportAsync(stream));
        }

        [TestMethod]
        public async Task ImportAsync_WhenDuplicateIdExists_ShouldThrow()
        {
            var cat = new Catalogue("Cat", "Desc");
            var item = new Item("T", "D", cat,1,1) { Id = 10 };
            cat.AddItem(item);
            _repo.AddCatalogue(cat);

            string csv = "ID,Title,Brand,Model,Description,Category,Catalogue\n" +
                         "10,T2,B,M,D,C,Cat";
            var stream = ToStream(csv);

            await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _service.ImportAsync(stream));
        }

        [TestMethod]
        public async Task ImportAsync_WhenMissingDescription_ShouldThrow()
        {
            string csv = "ID,Title,Brand,Model,Description,Category,Catalogue\n" +
                         ",Prod,B,M,,C,Cat";
            var stream = ToStream(csv);

            await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _service.ImportAsync(stream));
        }

        [TestMethod]
        public async Task ImportAsync_WhenMissingCatalogue_ShouldThrow()
        {
            string csv = "ID,Title,Brand,Model,Description,Category,Catalogue\n" +
                         ",Prod,B,M,Desc,C,";
            var stream = ToStream(csv);

            await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => _service.ImportAsync(stream));
        }
    }
}
