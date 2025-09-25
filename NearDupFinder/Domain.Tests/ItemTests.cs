using System.Xml.XPath;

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
}