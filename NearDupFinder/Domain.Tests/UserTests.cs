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
        string name = "Juan";

        User user = new User();
        user.Name = name;

        Assert.AreEqual(name, user.Name);
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void CreateUser_WhenNameIsNullOrWhiteSpace_ShouldThrowException(string name)
    {
        User user = new User();

        var ex = Assert.ThrowsException<ArgumentNullException>(() => user.Name = name);

        StringAssert.StartsWith(ex.Message, "El nombre no puede ser vacío");
    }

    [TestMethod]
    public void CreateUser_WhenNameHasNumber_ShouldThrowException()
    {
        User user = new User();

        var ex = Assert.ThrowsException<ArgumentException>(() => user.Name = "1");

        Assert.AreEqual("El nombre no puede tener números", ex.Message);
    }

    [DataTestMethod]
    [DataRow("María!")]
    [DataRow("Pepe@Casa")]
    [DataRow("Ana#")]
    [DataRow("Luis$Perez")]
    [DataRow("Pedro%")]
    [DataRow("José&María")]
    [DataRow("Carlos*")]
    [DataRow("Mario(")]
    [DataRow("Lucía)")]
    [DataRow("Nico-")]
    [DataRow("Manuel+")]
    [DataRow("Alma/Flor")]
    [DataRow("Rosa\\Azul")]
    [DataRow("Tomi?")]
    [DataRow("Leo.")]
    [DataRow("Vale,")]
    public void CreateUser_WhenNameHasInvalidCharacters_ShouldThrowException(string name)
    {
        User user = new User();

        var ex = Assert.ThrowsException<ArgumentException>(() => user.Name = name);

        Assert.AreEqual("El nombre no puede tener caracteres especiales", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenNameHasAmountOfCharactersInvalid_ShouldThrowException()
    {
        User user = new User();

        var ex = Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
            user.Name = "abcdefghijklmnoprstuvwxyzabcdef"); // 31 caracteres

        StringAssert.StartsWith(ex.Message, "El nombre no puede tener más de 30 caracteres");
    }

// Surname tests ---------------------------------------------------------------------------------------------------

    [TestMethod]
    public void CreateUser_WhenSurnameIsValid_ShouldSetSurname()
    {
        string surname = "Perez";

        User user = new User();
        user.Surname = surname;

        Assert.AreEqual(surname, user.Surname);
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void CreateUser_WhenSurnameIsNullOrWhiteSpace_ShouldThrowException(string surname)
    {
        User user = new User();

        var ex = Assert.ThrowsException<ArgumentNullException>(() => user.Surname = surname);

        StringAssert.StartsWith(ex.Message, "El apellido no puede ser vacío");
    }

    [TestMethod]
    public void CreateUser_WhenSurnameHasNumber_ShouldThrowException()
    {
        User user = new User();

        var ex = Assert.ThrowsException<ArgumentException>(() => user.Surname = "1");

        Assert.AreEqual("El apellido no puede tener números", ex.Message);
    }

    [DataTestMethod]
    [DataRow("Perez!")]
    [DataRow("Alv@rez")]
    [DataRow("Rami#rez")]
    [DataRow("$Perez")]
    [DataRow("Pedroso%")]
    [DataRow("José&Martinez")]
    [DataRow("Cardozo*")]
    [DataRow("Mario(")]
    [DataRow("Gonzalez)")]
    [DataRow("Hobbins-")]
    [DataRow("Malvarez+")]
    [DataRow("Fer/nandez")]
    [DataRow("GIm\\enez")]
    [DataRow("alvez?")]
    [DataRow("Leo.")]
    [DataRow("Baldo,")]
    public void CreateUser_WhenSurnameHasInvalidCharacters_ShouldThrowException(string surname)
    {
        User user = new User();

        var ex = Assert.ThrowsException<ArgumentException>(() => user.Surname = surname);

        Assert.AreEqual("El apellido no puede tener caracteres especiales", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenSurnameHasAmountOfCharactersInvalid_ShouldThrowException()
    {
        User user = new User();

        var ex = Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
            user.Surname = "abcdefghijklmnoprstuvwxyzabcdef"); // 31 caracteres

        StringAssert.StartsWith(ex.Message, "El apellido no puede tener más de 30 caracteres");
    }


    //Email tests ------------------------------------------------------------------------------------------------------
    [TestMethod]
    public void CreateUser_WhenEmailIsValid_ShouldSetEmail()
    {
        User user = new User();
        string email = "test@mail.com";

        user.Email = email;

        Assert.AreEqual(email, user.Email);
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("   ")]
    public void CreateUser_WhenEmailIsNullOrWhiteSpace_ShouldThrowArgumentNullException(string email)
    {
        User user = new User();

        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Email = email);

        StringAssert.Contains(ex.Message, "El email no puede ser vacío");

    }

    [DataTestMethod]
    [DataRow("test@@mail.com")]
    [DataRow("testmail.com")]
    [DataRow("a@@@a")]
    [DataRow("a@a@a@a")]
    public void CreateUser_WhenEmailDoesNotHaveOnlyOneArroba_ShouldThrowException(string email)
    {
        User user = new User();

        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Email = email);

        Assert.AreEqual("El email debe contener un solo @", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenEmailDoesNotHaveDomain_ShouldThrowException()
    {
        User user = new User();

        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Email = "luis@");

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
        User user = new User();

        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Email = email);

        Assert.AreEqual("El email debe contener punto", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenEmailHasAmountOfCharactersInvalid_ShouldThrowException()
    {

        // Arrange
        User user = new User();

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() =>
            user.Email = "123456789012345678901234567890123456789012@mail.com"); //51 caracteres

        // Assert
        Assert.AreEqual("El email no puede tener más de 50 caracteres", ex.Message);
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
    public void CreateUser_WhenBirthDateIsPast_ShouldThrowException()
    {
        // Arrange
        User user = new User();
        DateTime pastDate = DateTime.Today.AddYears(-101);

        // Act
        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.BirthDate = pastDate );

        // Assert
        Assert.AreEqual("La fecha de nacimiento no es válida", ex.Message);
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
        Assert.AreEqual("La contraseña debe contener al menos un caracter especial", ex.Message);
    }

    [DataTestMethod]
    [DataRow(UserRoles.Admin)]
    [DataRow(UserRoles.Supervisor)]
    [DataRow(UserRoles.Operative)]

    public void AddRole_ShouldContainTheAssignedRole(string roleToAdd)

    {
        // Arrange
        User user = new User();
        
        // Act
        user.AddRole(roleToAdd); 

        // Assert
        Assert.IsTrue(user.Roles.Contains(roleToAdd));
        Assert.AreEqual(1, user.Roles.Count);
    }        
    
    
    [TestMethod]

    public void UserRoles_WhenMultipleRolesAssigned_ShouldContainAllRoles()

    {

        // Arrange
        User user = new User();
        string role1 = UserRoles.Supervisor;
        string role2 = UserRoles.Operative;

        // Act
        user.AddRole(role1); 
        user.AddRole(role2); 

        // Assert
        Assert.IsTrue(user.Roles.Contains(role1));
        Assert.IsTrue(user.Roles.Contains(role2));
        Assert.AreEqual(2, user.Roles.Count);

    }

    [TestMethod]
    public void RemoveRole_WhenRoleExists_ShouldRemoveRoleAndDecreaseCount()
    {
        // Arrange
        User user = new User();
        user.Roles.Add(UserRoles.Operative);

        // Act
        user.RemoveRole(UserRoles.Operative);

        // Assert
        
        Assert.IsFalse(user.Roles.Contains(UserRoles.Operative));
        Assert.AreEqual(0, user.Roles.Count);
    }

    [TestMethod]
    public void HasRole_ShouldReturnTrueOnlyWhenRoleIsPresent()
    {
        // Arrange
        User userWithoutRoles = new User();
        User userWithTwoRoles = new User();
        userWithTwoRoles.AddRole(UserRoles.Admin);
        userWithTwoRoles.AddRole(UserRoles.Supervisor);
        

        
        Assert.IsTrue(userWithTwoRoles.HasRole(UserRoles.Admin));
        Assert.IsFalse(userWithTwoRoles.HasRole(UserRoles.Operative));
        Assert.IsFalse(userWithoutRoles.HasRole(UserRoles.Supervisor));
    }

}