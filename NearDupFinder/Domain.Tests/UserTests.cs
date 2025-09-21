namespace Domain.Tests;

using Domain;
[TestClass]
public class UserTests
{
/*
    [TestMethod]
    public void CreateUser_WhenValidParameters_ShouldCreateUser()
    {
        //Arrange
        User user = new User();
        
        //Act
        
        //Assert
        Assert.IsNotNull(user);
    }*/
    
    [TestMethod]
    public void CreateUser_WhenNameIsValid_ShouldSetName()
    {
        // Arrange
        string name = "Juan";
        string email = "test@mail.com";

        // Act
        User user = new User(name, email);

        // Assert
        Assert.AreEqual(name, user.Name);
    }
    
    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void CreateUser_WhenNameIsNullOrWhiteSpace_ShouldThrowException(string name)
    {
        
        // Arrange
        string email = "test@mail.com";
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => new User(name, email));
        // Assert
        Assert.AreEqual("El nombre no puede ser vacio", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenNameHasNumber_ShouldThrowException()
    {
        
        // Arrange
        string email = "test@mail.com";
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => new User("1", email));
        // Assert
        Assert.AreEqual("El nombre no puede tener numeros", ex.Message);
    }
    
    [DataTestMethod]
   
    [DataRow("María!")]        // con signo de exclamación
    [DataRow("Pepe@Casa")]     // con arroba
    [DataRow("Ana#")]         // con numeral
    [DataRow("Luis$Perez")]    // con signo pesos
    [DataRow("Pedro%")]        // con porcentaje
    [DataRow("José&María")]    // con ampersand
    [DataRow("Carlos*")]       // con asterisco
    [DataRow("Mario(")]        // con paréntesis
    [DataRow("Lucía)")]        // con paréntesis
    [DataRow("Nico-")]      // guion
    [DataRow("Manuel+")]      // con +
    [DataRow("Alma/Flor")]     // con slash
    [DataRow("Rosa\\Azul")]    // con backslash
    [DataRow("Tomi?")]         // con interrogación
    [DataRow("Leo.")]          // con punto
    [DataRow("Vale,")]         // con coma
    public void CreateUser_WhenNameHasInvalidCharacters_ShouldThrowException(string name)
    {

        // Arrange
        string email = "test@mail.com";
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => new User(name, email));
        // Assert
        Assert.AreEqual("El nombre no puede tener caracteres especiales", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenNameHasAmountOfCharactersInvalid_ShouldThrowException()
    {

        // Arrange
        string email = "test@mail.com";
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => new User("abcdefghijklmnoprstuvwxyzabcdef", email)); //31 caracteres

        // Assert
        Assert.AreEqual("El nombre no puede tener mas de 30 caracteres", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenEmailIsValid_ShouldSetEmail()
    {
        // Arrange
        string name = "Juan";
        string email = "test@mail.com";

        // Act
        User user = new User(name, email);

        // Assert
        Assert.AreEqual(email, user.Email);
    }
    
    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void CreateUser_WhenEmailIsNullOrWhiteSpace_ShouldThrowException(string email)
    {
        
        // Arrange
        string name = "Juan";
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => new User(name, email));
        // Assert
        Assert.AreEqual("El email no puede ser vacio", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenEmailDoesNotHaveOnlyOneArroba_ShouldThrowException()
    {
        
        // Arrange
        string name = "Juan";
        string email = "testmail.com";
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => new User(name, email));
        // Assert
        Assert.AreEqual("El email debe contener un @", ex.Message);
    }
    
}