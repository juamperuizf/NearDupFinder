
using NuGet.Frameworks;

namespace Domain.Tests;
using Domain;

[TestClass]
public class ItemTests
{

    [TestMethod]
    public void CreateItem_WhenNoParameters_ShouldCreateItem()
    {
        //Arrange
        Item item = new Item();

        //Act

        //Assert
        Assert.IsNotNull(item);
    }

    [TestMethod]
    public void CreateItem_WhenTitleIsValid_ShouldSetTitle()
    {
        // Arrange
        string title = "Luis";

        // Act
        Item item = new Item();
        item.Title = title;

        // Assert
        Assert.AreEqual(title, item.Title);
    }

    [TestMethod]
    public void CreateItem_WhenTitleHasAmountOfCharactersInvalid_ShouldThrowException()
    {
        // Arrange
        Item item = new Item();

        // Act
        Exception ex =
            Assert.ThrowsException<ArgumentException>(() => item.Title = new string('a', 121)); //121 caracteres

        // Assert
        Assert.AreEqual("El título no puede tener más de 120 caracteres", ex.Message);
    }

    [TestMethod]
    public void CreateItem_WhenBrandIsSet_ShouldSetBrand()
    {
        // Arrange
        string brand = "Marca";

        // Act
        Item item = new Item();
        item.Brand = brand;

        // Assert
        Assert.AreEqual(brand, item.Brand);
    }

    [TestMethod]
    public void CreateItem_WhenBrandIsNotSet_ShouldNotSetBrand()
    {
        // Arrange
        string title = "aaaa";
        string description = "bbbb";
        Catalogue catalogue = new Catalogue();
        int price = 1;
        int stock = 1;

        // Act
        Item item = new Item(title, description, catalogue, price, stock);

        // Assert
        Assert.AreEqual(title, item.Title);
        Assert.AreEqual(description, item.Description);
        Assert.AreEqual(catalogue, item.Catalogue);
        Assert.IsNull(item.Brand);
    }


    [TestMethod]
    public void CreateItem_WhenBrandHasAmountOfCharactersInvalid_ShouldThrowException()
    {
        // Arrange
        Item item = new Item();

        // Act
        Exception ex =
            Assert.ThrowsException<ArgumentException>(() => item.Brand = new string('a', 61)); //61 caracteres

        // Assert
        Assert.AreEqual("La marca no puede tener más de 60 caracteres", ex.Message);
    }

    [TestMethod]
    public void CreateItem_WhenModelIsSet_ShouldSetModel()
    {
        // Arrange
        string model = "Marca";

        // Act
        Item item = new Item();
        item.Model = model;

        // Assert
        Assert.AreEqual(model, item.Model);
    }

    [TestMethod]
    public void CreateItem_WhenModelIsNotSet_ShouldNotSetModel()
    {
        // Arrange
        string title = "aaaa";
        string description = "bbbb";
        Catalogue catalogue = new Catalogue();
        int price = 1;
        int stock = 1;

        // Act
        Item item = new Item(title, description, catalogue, price, stock);

        // Assert
        Assert.AreEqual(title, item.Title);
        Assert.AreEqual(description, item.Description);
        Assert.AreEqual(catalogue, item.Catalogue);
        Assert.IsNull(item.Model);
    }


    [TestMethod]
    public void CreateItem_WhenModelHasAmountOfCharactersInvalid_ShouldThrowException()
    {
        // Arrange
        Item item = new Item();

        // Act
        Exception ex =
            Assert.ThrowsException<ArgumentException>(() => item.Model = new string('a', 61)); //61 caracteres

        // Assert
        Assert.AreEqual("El modelo no puede tener más de 60 caracteres", ex.Message);
    }

    [TestMethod]
    public void CreateItem_WhenDescriptionIsValid_ShouldSetDescription()
    {
        // Arrange
        string description = "descripcion";

        // Act
        Item item = new Item();
        item.Description = description;

        // Assert
        Assert.AreEqual(description, item.Description);
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void CreateItem_WhenDescriptionIsNullOrWhiteSpace_ShouldThrowException(string description)
    {
        // Arrange
        Item item = new Item();

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => item.Description = description);
        // Assert
        Assert.AreEqual("La descripción no puede ser vacía", ex.Message);
    }

    [TestMethod]
    public void CreateItem_WhenDescriptionHasAmountOfCharactersInvalid_ShouldThrowException()
    {
        // Arrange
        Item item = new Item();

        // Act
        Exception ex =
            Assert.ThrowsException<ArgumentException>(() => item.Description = new string('a', 401)); //401 caracteres

        // Assert
        Assert.AreEqual("La descripción no puede tener más de 400 caracteres", ex.Message);
    }


    [TestMethod]
    public void CreateItem_WhenCategoryIsSet_ShouldSetCategory()
    {
        // Arrange
        string category = "Marca";

        // Act
        Item item = new Item();
        item.Category = category;

        // Assert
        Assert.AreEqual(category, item.Category);
    }

    [TestMethod]
    public void CreateItem_WhenCategoryIsNotSet_ShouldNotSetCategory()
    {
        // Arrange
        string title = "aaaa";
        string description = "bbbb";
        Catalogue catalogue = new Catalogue();
        int price = 1;
        int stock = 1;

        // Act
        Item item = new Item(title, description, catalogue, price, stock);

        // Assert
        Assert.AreEqual(title, item.Title);
        Assert.AreEqual(description, item.Description);
        Assert.AreEqual(catalogue, item.Catalogue);
        Assert.IsNull(item.Category);
    }

    [TestMethod]
    public void CreateItem_WhenCategoryHasAmountOfCharactersInvalid_ShouldThrowException()
    {
        // Arrange
        Item item = new Item();

        // Act
        Exception ex =
            Assert.ThrowsException<ArgumentException>(() => item.Category = new string('a', 41)); //41 caracteres

        // Assert
        Assert.AreEqual("La categoría no puede tener más de 40 caracteres", ex.Message);
    }

    [TestMethod]
    public void CreateItem_WhenCatalogueIsValid_ShouldSetCatalogue()
    {
        // Arrange
        Catalogue catalogue = new Catalogue("titulo", "descripcion");

        // Act
        Item item = new Item();
        item.Catalogue = catalogue;

        // Assert
        Assert.AreEqual(catalogue, item.Catalogue);
    }


    [TestMethod]
    public void SetCatalog_WhenNull_ShouldThrowException()
    {
        // Arrange
        var catalogue = new Catalogue();
        var item = new Item("Titulo", "Desc", catalogue, 1, 1);

        // Act 
        Exception ex = Assert.ThrowsException<ArgumentException>(() => item.Catalogue = null);

        //Assert
        Assert.AreEqual("El item debe estar asociado a un catalogo", ex.Message);
    }

    [TestMethod]
    public void CreateItem_ShouldAssignIdAutomatically()
    {
        Catalogue catalogue = new Catalogue();
        Item item1 = new Item("Titulo1", "Desc1", catalogue,1 ,1);
        Item item2 = new Item("Titulo2", "Desc2", catalogue, 1 ,1);

        Assert.IsTrue(item1.Id > 0);
        Assert.IsTrue(item2.Id > item1.Id);
    }

    [TestMethod]
    public void CreateItem_WhenPriceIsValid_ShouldSetPrice()
    {
        // Arrange
        int price = 1;

        // Act
        Item item = new Item();
        item.Price = price;

        // Assert
        Assert.AreEqual(price, item.Price);
    }

    [TestMethod]
    public void CreateItem_WhenPriceIsZeroOrLower_ShouldThrowException()
    {
        // Arrange
        Item item = new Item();

        // Act
        Exception ex =
            Assert.ThrowsException<ArgumentException>(() => item.Price = 0);

        // Assert
        Assert.AreEqual("El precio no puede ser menor a 0", ex.Message);
    }

    [TestMethod]
    public void CreateItem_WhenStockIsValid_ShouldSetStock()
    {
        // Arrange
        int stock = 1;

        // Act
        Item item = new Item();
        item.Stock = stock;

        // Assert
        Assert.AreEqual(stock, item.Stock);
    }
    
    [TestMethod]
    public void CreateItem_WhenStockIsLowerThanZero_ShouldThrowException()
    {
        // Arrange
        Item item = new Item();

        // Act
        Exception ex =
            Assert.ThrowsException<ArgumentException>(() => item.Stock = -1);

        // Assert
        Assert.AreEqual("El stock no puede ser menor a 0", ex.Message);
    }

    [TestMethod]
    public void CreateItem_WhenImageBase64IsValid_ShouldSetImageBase64()
    {
        // Arrange
        string image = "image";

        // Act
        Item item = new Item();
        item.ImageBase64 = image;

        // Assert
        Assert.AreEqual(image, item.ImageBase64);
    }
    
    [TestMethod]
    public void CreateItem_WhenStockUmbralIsValid_ShouldSetStockUmbral()
    {
        // Arrange
        int umbral = 4;

        // Act
        Item item = new Item();
        item.StockUmbral = umbral;

        // Assert
        Assert.AreEqual(umbral, item.StockUmbral);
    }

    [TestMethod]
    public void CreateItem_WhenStockUmbralIsLowerThanZero_ShouldThrowException()
    {
        // Arrange
        Item item = new Item();

        // Act
        Exception ex =
            Assert.ThrowsException<ArgumentException>(() => item.StockUmbral = -1);

        // Assert
        Assert.AreEqual("El umbral del stock no puede ser menor a 0", ex.Message);
    }
}
