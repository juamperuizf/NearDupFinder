
namespace Domain.Tests;
using Domain;

[TestClass]
public class ItemTests
{
    
    //id
    //Titulo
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
    public void CreateItem_WhenTituloIsValid_ShouldSetTitulo()
    {
        // Arrange
        string titulo = "Luis";
        
        // Act
        Item item = new Item();
        item.Titulo = titulo;

        // Assert
        Assert.AreEqual(titulo, item.Titulo);
    }
}
