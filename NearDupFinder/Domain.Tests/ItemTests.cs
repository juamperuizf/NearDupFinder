
namespace Domain.Tests;
using Domain;

[TestClass]
public class ItemTests
{
    
    //id
    //Title
    //Marca
    //Modelo
    //Descripcion
    //Categoria
    //CAtalogo
    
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
    
    
    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void CreateItem_WhenTitleIsNullOrWhiteSpace_ShouldThrowException(string title)
    {
        // Arrange
        Item item = new Item();
          
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => item.Title = title);
        // Assert
        Assert.AreEqual("El titulo no puede ser vacio", ex.Message);
    }
    
    [TestMethod]
    public void CreateItem_WhenTitleHasAmountOfCharactersInvalid_ShouldThrowException()
    {
        // Arrange
        Item item = new Item();
        
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => item.Title = "12345678901234567890123456789012345678901234567890123456789012345678901"); //71 caracteres

        // Assert
        Assert.AreEqual("El titulo no puede tener mas de 70 caracteres", ex.Message);
    }
}
