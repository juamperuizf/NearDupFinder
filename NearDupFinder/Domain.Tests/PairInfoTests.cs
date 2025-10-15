
using Services;

namespace Domain.Tests;
using Domain;

[TestClass]
public class PairInfoTests
{
    
    [TestMethod]
    public void CreatePairInfo_WhenValidParameters_ShouldCreatePairInfo()
    {
        // Arrange
        DuplicateDetector detector = new DuplicateDetector();
        
        // Act
        PairInfo pi = new PairInfo
        (
            1,
            2,
            0.5,
            1.0,
            1,
            1,
            0.775,
            new List<string>{"auto", "rojo"},
            new List<string>{"auto", "azul"},
            new List<string>{"auto"},
            new List<string>{"grande", "viejo"},
            new List<string>{"grande", "nuevo"},
            new List<string>{"grande"},
                ""
        );

        // Assert
        Assert.AreEqual(1, pi.IdA);
        Assert.AreEqual(2, pi.IdB);
        Assert.AreEqual(0.5, pi.JaccardTitle);
        Assert.AreEqual(1, pi.JaccardDescription);
        Assert.AreEqual(1, pi.BrandSimilarity);
        Assert.AreEqual(1, pi.ModelSimilarity);
        Assert.AreEqual(0.775, pi.Score);
        CollectionAssert.AreEqual(new List<string> {"auto", "rojo"}, pi.TokensTitleA);
        CollectionAssert.AreEqual(new List<string> {"auto", "azul"}, pi.TokensTitleB);
        CollectionAssert.AreEqual(new List<string> {"auto"}, pi.TokensTitleShared);
        CollectionAssert.AreEqual(new List<string> {"grande", "viejo"}, pi.TokensDescriptionA);
        CollectionAssert.AreEqual(new List<string> {"grande", "nuevo"}, pi.TokensDescriptionB);
        CollectionAssert.AreEqual(new List<string> {"grande"}, pi.TokensDescriptionShared);
        Assert.AreEqual("",pi.Type );
    }
    
}