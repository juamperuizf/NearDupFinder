using Domain;

namespace Domain.Tests;
[TestClass]
public class DuplicateDetectorTests
{
    private DuplicateDetector _detector;
    private Catalogue _catalogue;

    [TestInitialize]
    public void Setup()
    {
        _detector = new DuplicateDetector();
        _catalogue = new Catalogue();
    }
    
    [TestMethod]
    public void CreateDuplicateDetector_ShouldCreateDetector()
    {
        DuplicateDetector detector = new DuplicateDetector();

        Assert.IsNotNull(detector);
    }
    
    [TestMethod] 
    public void ProcessText_ShouldNormalizeTokenizeRemoveStopwordsAndStem(){
        
        string text = "Los perros corriendo y El gato corría.";
        var result = _detector.ProcessText(text);
        
        CollectionAssert.AreEqual(new List<string> {"perr", "corr", "gat", "corri"}, result);

    }
    
    [TestMethod]
    public void ProcessText_WhenTextIsEmptyOrNoise_ShouldReturnEmptyList()
    {
        var detector = new DuplicateDetector();
        
        var result1 = detector.ProcessText("");
        var result2 = detector.ProcessText("    ");
        var result3 = detector.ProcessText("!!! ??? @@@");

        Assert.AreEqual(0, result1.Count);
        Assert.AreEqual(0, result2.Count);
        Assert.AreEqual(0, result3.Count);
    }
    
    
    [DataTestMethod]
    [DataRow("ARBOL", "arbol")]
    [DataRow("PeRRo", "perro")]
    [DataRow("gato", "gato")]
    public void Normalize_WhenHasUppercase_ShouldConvertToLowercase(string input, string expected)
    {
        string result = _detector.NormalizeText(input);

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
        string result = _detector.NormalizeText(input);

        Assert.AreEqual(expected, result);
    }

    [DataTestMethod]
    [DataRow("áRb@L", "arb l")]
    [DataRow("c#sa", "c sa")]
    [DataRow("pe!rro", "pe rro")]
    [DataRow("ga?to", "ga to")]
    public void Normalizate_WhenContainsSpecialChar_ShouldReplaceWithSpace(string input, string expected)
    {

        string result = _detector.NormalizeText(input);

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
        string result = _detector.NormalizeText(input);

        Assert.AreEqual(expected, result);
    }

    [DataTestMethod]
    [DataRow("arb ol", new[] { "arb", "ol" })]
    [DataRow("arb   ol", new[] { "arb", "ol" })]
    [DataRow("  arb   ol  ", new[] { "arb", "ol" })]
    [DataRow("uno dos tres", new[] { "uno", "dos", "tres" })]
    public void Tokenization_WhenContainSpaces_ShouldSplit(string input, string[] expected)
    {
        input = _detector.NormalizeText(input);
        
        var result = _detector.Tokenize(input);
        
        CollectionAssert.AreEqual(expected, result);
    }

    [DataTestMethod]
    [DataRow("a rb o ll", new[] { "rb", "ll" })]
    [DataRow("x casa y perro", new[] { "casa", "perro" })]
    [DataRow("a e i o u", new string[] { })]
    [DataRow("sol mar", new[] { "sol", "mar" })]
    public void Tokenize_WhenTokensHaveLengthOne_ShouldRemoveThem(string input, string[] expected)
    {
        input = _detector.NormalizeText(input);
        List<string> result = _detector.Tokenize(input);
        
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
        double result = _detector.CalculateJaccard(tokensA.ToList(), tokensB.ToList());

        Assert.AreEqual(expected, result, 0.0001);
    }

    [DataTestMethod]
    [DataRow(new string[] { }, new[] { "arb", "ol" })]
    [DataRow(new[] { "arb" }, new string[] { })]
    [DataRow(new string[] { }, new string[] { })]
    public void CalculateJaccard_WhenOneListIsEmpty_ShouldReturnZero(string[] tokensA, string[] tokensB)
    {
        double result = _detector.CalculateJaccard(tokensA.ToList(), tokensB.ToList());

        Assert.AreEqual(0, result);
    }

    [DataTestMethod]
    [DataRow("Ikea", "ikea")]
    [DataRow("ikéA", "ikeA@")]
    [DataRow("ikea", "ikea")]
    public void CalculateBrandEq_WhenBrandsAreEqualNormalized_ShouldReturnOne(string brandA, string brandB)
    {
        int result = _detector.CompareBrands(brandA, brandB);

        Assert.AreEqual(1, result);
    }

    [DataTestMethod]
    [DataRow("noExiste", "noExistee")]
    [DataRow("ikéA", "sodimac")]
    [DataRow("ikea", "ikeza")]
    public void CalculateBrandEq_WhenOneBrandIsMissingOrDifferent_ShouldReturnZero(string brandA, string brandB)
    {
        int result = _detector.CompareBrands(brandA, brandB);

        Assert.AreEqual(0, result);
    }

    [DataTestMethod]
    [DataRow("Ikea", "ikea")]
    [DataRow("ikéA", "ikeA@")]
    [DataRow("ikea", "ikea")]
    public void CalculateModelEq_WhenModelAreEqualNormalized_ShouldReturnOne(string modelA, string modelB)
    {
        int result = _detector.CompareModels(modelA, modelB);

        Assert.AreEqual(1, result);
    }

    [DataTestMethod]
    [DataRow("noExiste", "noExistee")]
    [DataRow("ikéA", "sodimac")]
    [DataRow("ikea", "ikeza")]
    public void CalculateModelEq_WhenOneModelIsMissingOrDifferent_ShouldReturnZero(string modelA, string modelB)
    {
        int result = _detector.CompareModels(modelA, modelB);

        Assert.AreEqual(0, result);
    }

    [TestMethod]
    public void CalculateScore_WhenAllFieldsZero_ShouldReturnZero()
    {
        double jaccardTitle = 0;
        double jaccardDescription = 0;
        double brandEq = 0;
        double modelEq = 0;
        
        double score = _detector.CalculateScore(jaccardTitle, jaccardDescription, brandEq, modelEq);

        Assert.AreEqual(0, score);
    }

    [TestMethod]
    public void CalculateScore_WhenAllFieldsMax_ShouldReturnOne()
    {
        double jaccardTitle = 1;
        double jaccardDescription = 1;
        double brandEq = 1;
        double modelEq = 1;

        double score = _detector.CalculateScore(jaccardTitle, jaccardDescription, brandEq, modelEq);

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
        double score = _detector.CalculateScore(jaccardTitle, jaccardDescription, brandEq, modelEq);
        
        Assert.IsTrue(score > 0 && score < 1);
    }


    [DataTestMethod]
    [DataRow(new string[] { }, new string[] { "arb", "ol" })]
    [DataRow(new[] { "arb" }, new string[] { })]
    [DataRow(new string[] { }, new string[] { "fc" })]
    public void SharedTokens_WhenNoSharedTokens_ShouldReturnEmptyList(string[] tokensA, string[] tokensB)
    {
        List<string> result = _detector.GetSharedTokens(tokensA.ToList(), tokensB.ToList());

        CollectionAssert.AreEqual(result, new List<string>());
    }

    [DataTestMethod]
    [DataRow(new string[] {"arb"}, new string[] { "arb", "ol" }, new string [] { "arb"})]
    [DataRow(new[] { "arb", "mon", "pop" }, new string[] { "ar", "pop"}, new string [] { "pop"})]         
    [DataRow(new string[] { "ee" }, new string[] { "fc", "ee" }, new string [] { "ee"})]      
    
    public void SharedTokens_WhenSharedTokens_ShouldReturnSharedTokensList(string[] tokensA, string[] tokensB, string [] sharedTokens)
    {
        List<string> result = _detector.GetSharedTokens(tokensA.ToList(), tokensB.ToList());         


        CollectionAssert.AreEqual(result, sharedTokens);
    }
    
    [TestMethod]
    public void BuildPairInfo_WhenItemsValid_ShouldReturnExpectedPairInfo()
    {
        var itemA = new Item(
            "Celular Samsung Galaxy S21",
            "Smartphone con pantalla AMOLED y camara triple",
            _catalogue,
            1,
            1,
            "Samsung",
            "Galaxy S21",
            "Celulares");

        var itemB = new Item(
            "Samsung Galaxy S21 celular",
            "Celular con camara triple y pantalla amoled",
            _catalogue,
            1,
            1,
            "Samsung",
            "Galaxy S21",
            "Celulares");

        var result = _detector.BuildPairInfo(itemA, itemB);

        Assert.IsNotNull(result);
        Assert.AreEqual(itemA.Id, result.IdA);
        Assert.AreEqual(itemB.Id, result.IdB);

        Assert.AreEqual(1.0, result.JaccardTitle, 0.001);
        Assert.AreEqual(0.714, result.JaccardDescription, 0.001);
        Assert.AreEqual(1, result.BrandSimilarity);
        Assert.AreEqual(1, result.ModelSimilarity);
        Assert.AreEqual(0.9, result.Score, 0.001);
        Assert.AreEqual("DUPLICADO SUGERIDO", result.Type);
        
        CollectionAssert.AreEqual(new List<string> {"celular", "samsung", "galaxy", "s21"}, result.TokensTitleA);
        CollectionAssert.AreEqual(new List<string> {"samsung", "galaxy", "s21", "celular"}, result.TokensTitleB);
        CollectionAssert.AreEqual(new List<string> {"celular", "samsung", "galaxy", "s21"}, result.TokensTitleShared);
        CollectionAssert.AreEqual(
            new List<string> {"con", "pantalla", "amoled", "camara", "triple"},
            result.TokensDescriptionShared);
    }
    
    [TestMethod]
    public void BuildPairInfo_WhenItemsFromDifferentCatalogues_ShouldThrowArgumentException()
    {
        var cat2 = new Catalogue("OtroCat", "desc");
        var itemA = new Item("iPhone 13", "desc", _catalogue, 1 , 1);
        var itemB = new Item("iPhone 13", "desc", cat2, 1, 1);
        
        var ex = Assert.ThrowsException<ArgumentException>(() =>
            _detector.BuildPairInfo(itemA, itemB));

        Assert.AreEqual("Los ítems deben pertenecer al mismo catálogo", ex.Message);
    }
    
    [TestMethod]
    public void BuildPairInfo_WhenAnyItemIsNull_ShouldThrowArgumentException()
    {
        var validItem = new Item("iPhone 13", "desc", _catalogue, 1, 1);
        
        var ex1 = Assert.ThrowsException<ArgumentException>(() => _detector.BuildPairInfo(null, validItem));
        Assert.AreEqual("Los ítems no pueden ser nulos", ex1.Message);

        var ex2 = Assert.ThrowsException<ArgumentException>(() => _detector.BuildPairInfo(validItem, null));
        Assert.AreEqual("Los ítems no pueden ser nulos", ex2.Message);
    }

    
    [TestMethod]
    public void RemoveStopWords_WhenContainsCommonWords_ShouldRemoveThem()
    {
        var detector = new DuplicateDetector();
        var tokens = detector.Tokenize("los perros corren en el parque");
        var result = detector.RemoveStopwords(tokens);
        
        CollectionAssert.AreEqual(new List<string> {"perros", "corren", "parque"}, result);
    }
    
    [TestMethod]
    public void RemoveStopWords_WhenNotContainsCommonWords_ShouldReturn()
    {
        var detector = new DuplicateDetector();
        var tokens = detector.Tokenize("celular apple iphone 12 pro max");
        var result  = detector.RemoveStopwords(tokens);
        
        CollectionAssert.AreEqual(new List<string> {"celular", "apple", "iphone","12", "pro", "max"}, result);
    }

    [TestMethod]
    public void RemoveStopWords_WhenOnlyContainsCommonWords_ShouldReturnEmptyList()
    {
        var detector = new DuplicateDetector();
        var tokens = detector.Tokenize("un la las por el");
        var result  = detector.RemoveStopwords(tokens);

        CollectionAssert.AreEqual(new List<string>(), result);
    }

    
    [TestMethod]
    public void ApplyStemming_ShouldReturnStemmedTokens()
    {
        var detector = new DuplicateDetector();
        var tokens = new List<string> { "corriendo", "corría", "hablando", "perros" };

        var result = detector.ApplyStemming(tokens);

        Assert.AreEqual(tokens.Count, result.Count);
        CollectionAssert.AreEqual(new List<string> { "corr", "corr", "habl", "perr" }, result);
    }
    
    [TestMethod]
    public void ApplyStemming_ShouldReducePluralsAndGenderVariants()
    {
        var detector = new DuplicateDetector();
        var tokens = new List<string> { "perros", "perro", "casas", "casa", "niños", "niñas" };

        var result = detector.ApplyStemming(tokens);

        CollectionAssert.AreEqual(new List<string> { "perr", "perr", "cas", "cas", "niñ", "niñ" }, result);
    }
    
    [TestMethod]
    public void ApplyStemming_WhenTokensAreStemmed_ShouldReturn()
    {
        var detector = new DuplicateDetector();
        var tokens = new List<string> { "iphon", "samsung", "galaxi", "s21" };

        var result = detector.ApplyStemming(tokens);

        CollectionAssert.AreEqual(tokens, result);
    }
    
    [TestMethod]
    public void ApplyStemming_WhenArentTokens_ShouldReturnEmptyList()
    {
        var detector = new DuplicateDetector();
        var tokens = new List<string>();

        var result = detector.ApplyStemming(tokens);

        Assert.AreEqual(0, result.Count);
    }
} 




