using Repository;
using Services;
using Domain;
using Repository.Interfaces;

namespace Services.Tests;
[TestClass]
public class DuplicateDetectorTests
{
    private ICatalogueList _catalogueRepository;
    private DuplicateDetector _service;
    private Catalogue _catalogue;

    [TestInitialize]
    public void Setup()
    {
        _catalogueRepository = new CatalogueList();
        _service = new DuplicateDetector(_catalogueRepository);
        _catalogue = new Catalogue();
        _catalogueRepository.AddCatalogue(_catalogue);
    }
    
    [TestMethod]
    public void CreateDuplicateDetector_WithValidRepository_ShouldCreateService()
    {
        // Act
        DuplicateDetector service = new DuplicateDetector(_catalogueRepository);

        // Assert
        Assert.IsNotNull(service);
    }

    [TestMethod]
    public void CreateDuplicateDetector_WithNullRepository_ShouldThrowException()
    {
        // Act
        var ex = Assert.ThrowsException<ArgumentException>(() => new DuplicateDetector(null));

        // Assert
        Assert.AreEqual("El repositorio no puede ser nulo", ex.Message);
    }
    
    [DataTestMethod]
    [DataRow("ARBOL", "arbol")]
    [DataRow("PeRRo", "perro")]
    [DataRow("gato", "gato")]
    public void Normalize_WhenHasUppercase_ShouldConvertToLowercase(string input, string expected)
    {
        //Arrange
        

        //Act
        string result = _service.Normalizate(input);

        //Assert
        Assert.AreEqual(expected, result);
    }

    [DataTestMethod]
    [DataRow("Árbol", "arbol")]
    [DataRow("Canción", "cancion")]
    [DataRow("Corazón", "corazon")]
    [DataRow("Pingüino", "pinguino")]
    [DataRow("mañana", "manana")]
    [DataRow("ÉXITO", "exito")]
    public void Normalize_WhenHasAccents_ShouldRemoveAccents(string input, string expected)
    {
        //Arrange           
         

        //Act
        string result = _service.Normalizate(input);

        //Assert
        Assert.AreEqual(expected, result);
    }

    [DataTestMethod]
    [DataRow("áRb@L", "arb l")]
    [DataRow("c#sa", "c sa")]
    [DataRow("pe!rro", "pe rro")]
    [DataRow("ga?to", "ga to")]
    public void Normalizate_WhenContainsSpecialChar_ShouldReplaceWithSpace(string input, string expected)
    {
        //Arrange
         

        //Act
        string result = _service.Normalizate(input);

        //Arrange
        Assert.AreEqual(expected, result);
    }

    [DataTestMethod]
    [DataRow("    Á    rb = (ol     ", "a rb ol")]
    [DataRow("casa     perro", "casa perro")]
    [DataRow("   árbol   ", "arbol")]
    [DataRow("uno   dos   tres", "uno dos tres")]
    [DataRow("   múltiple   espacios   ", "multiple espacios")]
    public void Normalizate_WhenHasMultipleSpaces_ShouldCollapseAndTrim(string input, string expected)
    {
        //Arrange
         


        //Act
        string result = _service.Normalizate(input);

        //Assert
        Assert.AreEqual(expected, result);
    }

    [DataTestMethod]
    [DataRow("arb ol", new[] { "arb", "ol" })]
    [DataRow("arb   ol", new[] { "arb", "ol" })]
    [DataRow("  arb   ol  ", new[] { "arb", "ol" })]
    [DataRow("uno dos tres", new[] { "uno", "dos", "tres" })]
    public void Tokenization_WhenContainSpaces_ShouldSplit(string input, string[] expected)
    {
        // Arrange
        input = _service.Normalizate(input);

        // Act
        var result = _service.Tokenize(input);

        // Assert
        CollectionAssert.AreEqual(expected, result);
    }

    [DataTestMethod]
    [DataRow("a rb o ll", new[] { "rb", "ll" })]
    [DataRow("x casa y perro", new[] { "casa", "perro" })]
    [DataRow("a e i o u", new string[] { })]
    [DataRow("sol mar", new[] { "sol", "mar" })]
    public void Tokenize_WhenTokensHaveLengthOne_ShouldRemoveThem(string input, string[] expected)
    {
        //Arrange
         

        //Act
        input = _service.Normalizate(input);
        List<string> result = _service.Tokenize(input);

        //Assert
        CollectionAssert.AreEqual(expected, result);
    }

    [DataTestMethod]
    [DataRow(new[] { "arb", "ol", "ito" }, new[] { "ar", "ol", "ote", "arb" }, 0.4)]
    [DataRow(new[] { "casa", "perro" }, new[] { "casa", "perro" }, 1.0)]
    [DataRow(new[] { "sol" }, new[] { "luna" }, 0.0)]
    [DataRow(new[] { "a", "b" }, new[] { "b", "c", "d" }, 0.25)]
    public void CalculateJaccard_WhenTokensShareSome_ShouldReturnFraction(string[] tokensA, string[] tokensB,
        double expected)
    {
        //Arrange
         

        //Act
        double result = _service.CalculateJaccard(tokensA.ToList(), tokensB.ToList());

        //Assert
        Assert.AreEqual(expected, result, 0.0001);
    }

    [DataTestMethod]
    [DataRow(new string[] { }, new[] { "arb", "ol" })]
    [DataRow(new[] { "arb" }, new string[] { })]
    [DataRow(new string[] { }, new string[] { })]
    public void CalculateJaccard_WhenOneListIsEmpty_ShouldReturnZero(string[] tokensA, string[] tokensB)
    {
        //Arrange
         
        //Act
        double result = _service.CalculateJaccard(tokensA.ToList(), tokensB.ToList());

        //Assert
        Assert.AreEqual(0, result);
    }

    [DataTestMethod]
    [DataRow("Ikea", "ikea")]
    [DataRow("ikéA", "ikeA@")]
    [DataRow("ikea", "ikea")]
    public void CalculateBrandEq_WhenBrandsAreEqualNormalized_ShouldReturnOne(string brandA, string brandB)
    {
        //Arrange
         

        //Act
        int result = _service.CalculateBrandEq(brandA, brandB);

        //Assert
        Assert.AreEqual(1, result);
    }

    [DataTestMethod]
    [DataRow("noExiste", "noExistee")] //las pongo diferentes porque no esta implementado el noexiste
    [DataRow("ikéA", "sodimac")]
    [DataRow("ikea", "ikeza")]
    public void CalculateBrandEq_WhenOneBrandIsMissingOrDifferent_ShouldReturnZero(string brandA, string brandB)
    {
        //Arrange
         

        //Act
        int result = _service.CalculateBrandEq(brandA, brandB);

        //Assert
        Assert.AreEqual(0, result);
    }

    [DataTestMethod]
    [DataRow("Ikea", "ikea")]
    [DataRow("ikéA", "ikeA@")]
    [DataRow("ikea", "ikea")]
    public void CalculateModelEq_WhenModelAreEqualNormalized_ShouldReturnOne(string modelA, string modelB)
    {
        //Arrange
         

        //Act
        int result = _service.CalculateModelEq(modelA, modelB);

        //Assert
        Assert.AreEqual(1, result);
    }

    [DataTestMethod]
    [DataRow("noExiste", "noExistee")] //las pongo diferentes porque no esta implementado el noexiste
    [DataRow("ikéA", "sodimac")]
    [DataRow("ikea", "ikeza")]
    public void CalculateModelEq_WhenOneModelIsMissingOrDifferent_ShouldReturnZero(string modelA, string modelB)
    {
        //Arrange
         

        //Act
        int result = _service.CalculateModelEq(modelA, modelB);

        //Assert
        Assert.AreEqual(0, result);
    }

    [TestMethod]
    public void CalculateScore_WhenAllFieldsZero_ShouldReturnZero()
    {
        //Arrange
         
        double jaccardTitle = 0;
        double jaccardDescription = 0;
        double brandEq = 0;
        double modelEq = 0;

        //Act
        double score = _service.CalculateScore(jaccardTitle, jaccardDescription, brandEq, modelEq);

        //Assert
        Assert.AreEqual(0, score);
    }

    [TestMethod]
    public void CalculateScore_WhenAllFieldsMax_ShouldReturnOne()
    {
        //Arrange
         
        double jaccardTitle = 1;
        double jaccardDescription = 1;
        double brandEq = 1;
        double modelEq = 1;

        //Act
        double score = _service.CalculateScore(jaccardTitle, jaccardDescription, brandEq, modelEq);

        //Assert
        Assert.AreEqual(1, score);
    }



    [DataTestMethod]
    [DataRow(0.2, 0.5, 0.0, 1.0)]
    [DataRow(0.6, 0.0, 1.0, 0.0)]
    [DataRow(1.0, 0.4, 1.0, 0.0)]
    [DataRow(0.3, 1.0, 0.0, 1.0)]
    [DataRow(0.0, 0.2, 1.0, 0.0)]
    public void CalculateScore_WhenPartialMatch_ShouldReturnWeightedScore(double jaccardTitle,
        double jaccardDescription, double brandEq, double modelEq)
    {
        // Arrange
         

        // Act
        double score = _service.CalculateScore(jaccardTitle, jaccardDescription, brandEq, modelEq);

        // Assert
        Assert.IsTrue(score > 0 && score < 1);
    }


    [DataTestMethod]
    [DataRow(new string[] { }, new string[] { "arb", "ol" })]
    [DataRow(new[] { "arb" }, new string[] { })]
    [DataRow(new string[] { }, new string[] { "fc" })]
    public void SharedTokens_WhenNoSharedTokens_ShouldReturnEmptyList(string[] tokensA, string[] tokensB)
    {
        // Arrange
         

        // Act
        List<string> result = _service.SharedTokens(tokensA.ToList(), tokensB.ToList());

        // Assert
        CollectionAssert.AreEqual(result, new List<string>());
    }

    [DataTestMethod]
    [DataRow(new string[] {"arb"}, new string[] { "arb", "ol" }, new string [] { "arb"})]
    [DataRow(new[] { "arb", "mon", "pop" }, new string[] { "ar", "pop"}, new string [] { "pop"})]         
    [DataRow(new string[] { "ee" }, new string[] { "fc", "ee" }, new string [] { "ee"})]       
    public void SharedTokens_WhenSharedTokens_ShouldReturnSharedTokensList(string[] tokensA, string[] tokensB, string [] sharedTokens)
    {
        // Arrange
         

        // Act
        List<string> result = _service.SharedTokens(tokensA.ToList(), tokensB.ToList());         

        // Assert
        CollectionAssert.AreEqual(result, sharedTokens);
    }
    
    
    [TestMethod]
    public void CalculatePairInfoType_WhenScoreIs065_ShouldReturnPosibleDuplicado()
    {
     
        // Arrange
         
        
        // Act
        string result = _service.CalculatePairInfoType(0.65);         

        // Assert
        Assert.AreEqual("POSIBLE DUPLICADO",result);;   
        
    }
    
    [TestMethod]
    public void CalculatePairInfoType_WhenScoreIs075_ShouldReturnDuplicadoSugerido()
    {
     
        // Arrange
         
        
        // Act
        string result = _service.CalculatePairInfoType(0.75);         

        // Assert
        Assert.AreEqual("DUPLICADO SUGERIDO",result);;   
        
    }
    
    [TestMethod]
    public void CalculatePairInfoType_WhenScoreIs059_ShouldReturnNoDuplicado()
    {
     
        // Arrange
         
        
        // Act
        string result = _service.CalculatePairInfoType(0.59);         

        // Assert
        Assert.AreEqual("NO DUPLICADO",result);;   
        
    }
  
    
    [TestMethod]

    public void CreatePairInfo_WhenAllParametersValid_ShouldCreatePairInfo()
    {
     
        // Arrange
        
            string titleA = "Celular Samsung Galaxy S21";
            string brandA = "Samsung";
            string modelA = "Galaxy S21";
            string descriptionA = "Smartphone con pantalla AMOLED y camara triple";
            string categoryA = "Celulares";
            
                 Item itemA = new Item(titleA, descriptionA, _catalogue, brandA, modelA, categoryA );
            
            string titleB = "Samsung Galaxy S21 celular";
            string brandB = "Samsung";
            string modelB = "Galaxy S21";
            string descriptionB = "Celular con camara triple y pantalla amoled";
            string categoryB = "Celulares";
            
                Item itemB = new Item(titleB, descriptionB, _catalogue, brandB, modelB, categoryB);
        

        // Act
        PairInfo pi = _service.CreatePairInfo(itemA, itemB);         

        // Assert
        Assert.IsNotNull(pi);
        Assert.AreEqual(1, pi.JaccardTitle);
        Assert.AreEqual(0.714, pi.JaccardDescription, 0.001);
        Assert.AreEqual(1, pi.BrandEq);
        Assert.AreEqual(1, pi.ModelEq);
        Assert.AreEqual(0.9, pi.Score, 0.001);
        CollectionAssert.AreEqual(new List<string> {"celular", "samsung", "galaxy", "s21"}, pi.TokensTitleA);
        CollectionAssert.AreEqual(new List<string> {"samsung", "galaxy", "s21", "celular"}, pi.TokensTitleB);
        CollectionAssert.AreEqual(new List<string> {"celular", "samsung", "galaxy", "s21"}, pi.TokensTitleShared);
        CollectionAssert.AreEqual(new List<string> {"smartphone", "con", "pantalla", "amoled", "camara", "triple"}, pi.TokensDescriptionA);
        CollectionAssert.AreEqual(new List<string> {"celular", "con", "camara", "triple", "pantalla", "amoled"}, pi.TokensDescriptionB);
        CollectionAssert.AreEqual(new List<string> {"con", "pantalla", "amoled", "camara", "triple"}, pi.TokensDescriptionShared);
        Assert.AreEqual("DUPLICADO SUGERIDO",pi.Type );
        
    }
    
    
    [TestMethod]
    public void CreatePairInfo_WhenDifferentCatalogue_ShouldThrowException()
    {
        
        // Arrange
        
        
        Catalogue catalogueB = new Catalogue("catalogueTitleB", "catalogueDescriptionB");
        
            string titleA = "Celular Samsung Galaxy S21";
            string brandA = "Samsung";
            string modelA = "Galaxy S21";
            string descriptionA = "Smartphone con pantalla AMOLED y camara triple";
            string categoryA = "Celulares";
            
                Item itemA = new Item(titleA, descriptionA, _catalogue, brandA, modelA, categoryA );
            
            string titleB = "Samsung Galaxy S21 celular";
            string brandB = "Samsung";
            string modelB = "Galaxy S21";
            string descriptionB = "Celular con camara triple y pantalla amoled";
            string categoryB = "Celulares";
            
                Item itemB = new Item(titleB, descriptionB, catalogueB, brandB, modelB, categoryB);
        

        Exception ex = Assert.ThrowsException<ArgumentException> (() => _service.CreatePairInfo(itemA, itemB));

        // Assert
        Assert.AreEqual("Los items son de diferente catalogo", ex.Message);
        
    }
    
    [TestMethod]
    public void AddItem_WhenValidPairInfo_ShouldBeAddedToCatalogue()
    {
        // Arrange
         PairInfo pairInfo = new  PairInfo(1, 2);

        // Act
        _service.AddPairInfo(_catalogue, pairInfo);

        // Assert
        CollectionAssert.AreEqual(new List< PairInfo>{  pairInfo }, _catalogue. Pairs);
    }
    
    [TestMethod]
    public void AddPairInfo_WhenPairInfoIsNull_ShouldThrowException()
    {
        // Arrange
        PairInfo pairInfo = null;

        // Act
        var ex = Assert.ThrowsException<ArgumentException>(() => _service.AddPairInfo(_catalogue, pairInfo));

        // Assert
        Assert.AreEqual("El pairInfo no puede ser nulo", ex.Message);
    }

    [TestMethod]
    public void AddPairInfo_WhenDuplicatePairInfo_ShouldThrowException()
    {
        PairInfo pairInfo = new PairInfo(1,2);
        _service.AddPairInfo(_catalogue, pairInfo);

        Exception ex = Assert.ThrowsException<ArgumentException>(() => _service.AddPairInfo(_catalogue, pairInfo));
        Assert.AreEqual("El pairInfo ya fue agregado", ex.Message);
    }
    
    
} 


