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
        
        // Act
        User user = new User();
        user.Name = name;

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
          User user = new User();
          
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Name = name);
        // Assert
        Assert.AreEqual("El nombre no puede ser vacio", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenNameHasNumber_ShouldThrowException()
    {
        
        // Arrange
        User user = new User();
        
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Name = "1");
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
        User user = new User();
       
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() =>  user.Name = name);
        // Assert
        Assert.AreEqual("El nombre no puede tener caracteres especiales", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenNameHasAmountOfCharactersInvalid_ShouldThrowException()
    {

        // Arrange
        User user = new User();
        
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Name = "abcdefghijklmnoprstuvwxyzabcdef"); //31 caracteres

        // Assert
        Assert.AreEqual("El nombre no puede tener mas de 30 caracteres", ex.Message);
    }
    
    
    // Surname tests ---------------------------------------------------------------------------------------------------
    [TestMethod]
    public void CreateUser_WhenSurnameIsValid_ShouldSetSurname()
    {
        // Arrange
        string surname = "Perez";
        
        // Act
        User user = new User();
        user.Surname = surname;

        // Assert
        Assert.AreEqual(surname, user.Surname);
    }
    
    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void CreateUser_WhenSurnameIsNullOrWhiteSpace_ShouldThrowException(string surname)
    {
        // Arrange
        User user = new User();

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Surname = surname);

        // Assert
        Assert.AreEqual("El apellido no puede ser vacío", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenSurnameHasNumber_ShouldThrowException()
    {
        // Arrange
        User user = new User();
        
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Surname = "1");
        // Assert
        Assert.AreEqual("El apellido no puede tener numeros", ex.Message);
    }
    
    [DataTestMethod]
    [DataRow("Perez!")]           // con signo de exclamación
    [DataRow("Alv@rez")]          // con arroba
    [DataRow("Rami#rez")]         // con numeral
    [DataRow("$Perez")]           // con signo pesos
    [DataRow("Pedroso%")]         // con porcentaje
    [DataRow("José&Martinez")]    // con ampersand
    [DataRow("Cardozo*")]         // con asterisco
    [DataRow("Mario(")]           // con paréntesis
    [DataRow("Gonzalez)")]        // con paréntesis
    [DataRow("Hobbins-")]         // guion
    [DataRow("Malvarez+")]        // con +
    [DataRow("Fer/nandez")]       // con slash
    [DataRow("GIm\\enez")]        // con backslash
    [DataRow("alvez?")]           // con interrogación
    [DataRow("Leo.")]             // con punto
    [DataRow("Baldo,")]           // con coma
    public void CreateUser_WhenSurnameHasInvalidCharacters_ShouldThrowException(string surname)
    {
        // Arrange
        User user = new User();
       
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() =>  user.Surname = surname);
        
        // Assert
        Assert.AreEqual("El apellido no puede tener caracteres especiales", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenSurnameHasAmountOfCharactersInvalid_ShouldThrowException()
    {

        // Arrange
        User user = new User();
        
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Surname = "abcdefghijklmnoprstuvwxyzabcdef"); //31 caracteres

        // Assert
        Assert.AreEqual("El apellido no puede tener mas de 30 caracteres", ex.Message);
    }
    
    //Email tests ------------------------------------------------------------------------------------------------------
    [TestMethod]
    public void CreateUser_WhenEmailIsValid_ShouldSetEmail()
    {
        // Arrange
        User user = new User();
        string email = "test@mail.com";

        // Act
        user.Email = email;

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
        User user = new User();
        
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Email = email);
        // Assert
        Assert.AreEqual("El email no puede ser vacio", ex.Message);
    }
    
    [DataTestMethod]
    [DataRow("test@@mail.com")]
    [DataRow("testmail.com")]
    [DataRow("a@@@a")]
    [DataRow("a@a@a@a")]
    public void CreateUser_WhenEmailDoesNotHaveOnlyOneArroba_ShouldThrowException(string email)
    {
        // Arrange
        User user = new User();
        
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Email = email);
        // Assert
        Assert.AreEqual("El email debe contener un solo @", ex.Message);
    }
        
    [TestMethod]
    public void CreateUser_WhenEmailDoesNotHaveDomain_ShouldThrowException()
    {
        // Arrange
        User user = new User();
        
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Email = "luis@");
        // Assert
        Assert.AreEqual("El email debe contener dominio", ex.Message);
    }
    
    [DataTestMethod]
    [DataRow("test@mailcom")]
    [DataRow("tes.t@mail.com")]
    [DataRow("test@mail.com.")]
    [DataRow("test@mail..com")]
    [DataRow("test@.mailcom")]
    [DataRow("test@mailcom.")]
    
    public void CreateUser_WhenEmailDoesNotHaveDot_ShouldThrowException(string email)
    {
        // Arrange
        User user = new User();
        
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Email = email);
        // Assert
        Assert.AreEqual("El email debe contener punto", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenEmailHasAmountOfCharactersInvalid_ShouldThrowException()
    {

        // Arrange
        User user = new User();
        
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Email = "123456789012345678901234567890123456789012@mail.com"); //51 caracteres

        // Assert
        Assert.AreEqual("El email no puede tener mas de 50 caracteres", ex.Message);
    }
    
    
    //BirthDate tests---------------------------------------------------------------------------------------------------
    [TestMethod]
    public void CreateUser_WhenBirthDateIsValid_ShouldSetBirthDate()
    {
        // Arrange
        User user = new User();
        DateTime birth = new DateTime(2000, 1, 1);

        // Act
        user.BirthDate = birth;

        // Assert
        Assert.AreEqual(birth.Date, user.BirthDate);
    }
    [TestMethod]
    public void CreateUser_WhenBirthDateIsNull_ShouldThrowException()
    {
        // Arrange
        User user = new User();

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.BirthDate = default);

        // Assert
        Assert.AreEqual("La fecha de nacimiento es obligatoria", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenBirthDateIsFuture_ShouldThrowException()
    {
        // Arrange
        User user = new User();
        DateTime futureDate = DateTime.Today.AddDays(1);

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.BirthDate = futureDate);

        // Assert
        Assert.AreEqual("La fecha de nacimiento no es válida", ex.Message);
    }

    //Password tests
    
    [TestMethod]
    public void CreateUser_WhenPasswordIsValid_ShouldSetPassword()
    {
        // Arrange
        var user = new User();
        string plainPassword = "ABab12@#%";

        // Act
        user.Password = plainPassword;

        // Assert
        Assert.AreNotEqual(plainPassword, user.Password);

    }

    [TestMethod]
    public void CreateUser_WhenPasswordLength_ShouldThrowException()
    {
        //Arrange
        User user = new User();
        string password = "Aa1%";
        
        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Password = password);

        // Assert
        Assert.AreEqual("La contraseña debe contener al menos 8 caracteres", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenPasswordDoesNotContainUppercase_ShouldThrowException()
    {
        //Arrange
        User user = new User();
        string password = "daab12@#%%";
        
        //Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Password = password);
        
        //Assert
        Assert.AreEqual("La contraseña debe contener al menos una mayúscula", ex.Message);
        
    }

    [TestMethod]
    public void CreateUser_WhenPasswordDoesNotContainLowercase_ShouldThrowException()
    {
        //Arrange
        User user = new User();
        string password = "DAAB12@#%%";

        //Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Password = password);

        //Assert
        Assert.AreEqual("La contraseña debe contener al menos una minúscula", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenPasswordDoesNotContainNumber_ShouldThrowException()
    {
        //Arrange
        User user = new User();
        string password = "DAabUnDoS@#%%";

        //Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Password = password);

        //Assert
        Assert.AreEqual("La contraseña debe contener al menos un número", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenPasswordDoesNotContainSpecialChar_ShouldThrowException()
    {
        //Arrange
        User user = new User();
        string password = "DAab123UnDoS123";

        //Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Password = password);

        //Assert
        Assert.AreEqual("La contraseña debe contener al menos un caracter espacial", ex.Message);
    }

}