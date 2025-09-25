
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
}
