namespace Domain.Tests;

using Domain;

[TestClass]
public class UserTests
{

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

        Assert.AreEqual("Name cant be empty. (Parameter 'Name')", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenNameHasNumber_ShouldThrowException()
    {
        User user = new User();

        var ex = Assert.ThrowsException<ArgumentException>(() => user.Name = "1");

        Assert.AreEqual("Name cant have numbers.", ex.Message);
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

        Assert.AreEqual("Name cant have special characters.", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenNameHasAmountOfCharactersInvalid_ShouldThrowException()
    {
        User user = new User();

        var ex = Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
            user.Name = "abcdefghijklmnoprstuvwxyzabcdef");

        Assert.AreEqual("Name cant have more than 30 characters. (Parameter 'Name')", ex.Message);
    }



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
        
        Assert.AreEqual("Surname cant be empty. (Parameter 'Surname')", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenSurnameHasNumber_ShouldThrowException()
    {
        User user = new User();

        var ex = Assert.ThrowsException<ArgumentException>(() => user.Surname = "1");

        Assert.AreEqual("Surname cant have numbers.", ex.Message);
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

        Assert.AreEqual("Surname cant have special characters.", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenSurnameHasAmountOfCharactersInvalid_ShouldThrowException()
    {
        User user = new User();

        var ex = Assert.ThrowsException<ArgumentOutOfRangeException>(() =>
            user.Surname = "abcdefghijklmnoprstuvwxyzabcdef");

        Assert.AreEqual("Surname cant have more than 30 characters. (Parameter 'Surname')", ex.Message);
    }
    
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

        StringAssert.Contains(ex.Message, "Email cant be empty.");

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

        Assert.AreEqual("Email must contain only one @.", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenEmailDoesNotHaveDomain_ShouldThrowException()
    {
        User user = new User();

        Exception ex = Assert.ThrowsException<ArgumentException>(() => user.Email = "luis@");

        Assert.AreEqual("Email must contain domain.", ex.Message);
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

        Assert.AreEqual("Email must contain fullstop.", ex.Message);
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
        Assert.AreEqual("Email cant have more than 50 characters.", ex.Message);
    }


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
        Assert.AreEqual("Birth date is not valid.", ex.Message);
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
        Assert.AreEqual("Birth date is not valid.", ex.Message);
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
        Assert.AreEqual("Password must contain at least 8 characters.", ex.Message);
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
        Assert.AreEqual("Password must contain at least one uppercase.", ex.Message);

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
        Assert.AreEqual("Password must contain at least one lowercase.", ex.Message);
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
        Assert.AreEqual("Password must contain at least one number.", ex.Message);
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
        Assert.AreEqual("Password must contain at least one special character.", ex.Message);
    }

    [DataTestMethod]
    [DataRow(UserRoles.Admin)]
    [DataRow(UserRoles.Supervisor)]
    [DataRow(UserRoles.Operator)]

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
        string role2 = UserRoles.Operator;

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
        user.Roles.Add(UserRoles.Operator);

        // Act
        user.RemoveRole(UserRoles.Operator);

        // Assert
        
        Assert.IsFalse(user.Roles.Contains(UserRoles.Operator));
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
        Assert.IsFalse(userWithTwoRoles.HasRole(UserRoles.Operator));
        Assert.IsFalse(userWithoutRoles.HasRole(UserRoles.Supervisor));
    }
    
    [TestMethod]
    public void UpdateUser_ShouldUpdateData_AddRoles_AndChangePassword()
    {
        // Arrange
        var user = new User();
    
        // Act
        user.UpdateUser(
            "NewName",
            "NewSurname",
            new DateTime(1995, 1, 1),
            "newPass1.",
            passwordChanged: true,
            dtoIsAdmin: true,
            dtoIsSupervisor: true,
            dtoIsOperator: true
        );

        // Assert
        Assert.AreEqual("NewName", user.Name);
        Assert.AreEqual("NewSurname", user.Surname);
        Assert.AreEqual(new DateTime(1995, 1, 1), user.BirthDate);
        Assert.AreEqual(User.HashPassword("newPass1."), user.Password);
        Assert.IsTrue(user.MustChangePassword);

        Assert.IsTrue(user.IsAdmin());
        Assert.IsTrue(user.IsSupervisor());
        Assert.IsTrue(user.IsOperator());
    }

    [TestMethod]
    public void UpdateUser_ShouldRemoveRoles_AndNotChangePassword()
    {
        // Arrange
        var user = new User();
        user.BirthDate = new DateTime(1995, 1, 1);
        user.AddRole(UserRoles.Admin);
        user.AddRole(UserRoles.Supervisor);
        user.AddRole(UserRoles.Operator);

        // Act
        user.UpdateUser(
            "A",
            "B",
            user.BirthDate,
            "ignoredPass",
            passwordChanged: false,
            dtoIsAdmin: false,
            dtoIsSupervisor: false,
            dtoIsOperator: false
        );

        // Assert
        Assert.IsFalse(user.MustChangePassword);

        Assert.IsFalse(user.IsAdmin());
        Assert.IsFalse(user.IsSupervisor());
        Assert.IsFalse(user.IsOperator());
    }


}