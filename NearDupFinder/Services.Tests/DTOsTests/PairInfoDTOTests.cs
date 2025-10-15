namespace Services.Tests.DTOsTests;
using Domain;
using Services.DTOs;

[TestClass]
public class PairInfoDtoTests
{
    [TestMethod]
    public void PairInfoToDto_ShouldCopyAllFieldsCorrectly()
    {
        // Arrange
        var pairInfo = new PairInfo(
            idA: 1,
            idB: 2,
            jaccardTitle: 0.8,
            jaccardDescription: 0.6,
            brandSimilarity: 1.0,
            modelSimilarity: 0.5,
            score: 0.7,
            tokensTitleA: new List<string> { "a", "b" },
            tokensTitleB: new List<string> { "b", "c" },
            tokensTitleShared: new List<string> { "b" },
            tokensDescriptionA: new List<string> { "x", "y" },
            tokensDescriptionB: new List<string> { "y", "z" },
            tokensDescriptionShared: new List<string> { "y" },
            type: "Tipo"
        );

        // Act
        var dto = PairInfoDto.ToDto(pairInfo);

        // Assert
        Assert.AreEqual(pairInfo.IdA, dto.IdA);
        Assert.AreEqual(pairInfo.IdB, dto.IdB);
        Assert.AreEqual(pairInfo.JaccardTitle, dto.JaccardTitle);
        Assert.AreEqual(pairInfo.JaccardDescription, dto.JaccardDescription);
        Assert.AreEqual(pairInfo.BrandSimilarity, dto.BrandEq);
        Assert.AreEqual(pairInfo.ModelSimilarity, dto.ModelEq);
        Assert.AreEqual(pairInfo.Score, dto.Score);
        CollectionAssert.AreEqual(pairInfo.TokensTitleA, dto.TokensTitleA);
        CollectionAssert.AreEqual(pairInfo.TokensTitleB, dto.TokensTitleB);
        CollectionAssert.AreEqual(pairInfo.TokensTitleShared, dto.TokensTitleShared);
        CollectionAssert.AreEqual(pairInfo.TokensDescriptionA, dto.TokensDescriptionA);
        CollectionAssert.AreEqual(pairInfo.TokensDescriptionB, dto.TokensDescriptionB);
        CollectionAssert.AreEqual(pairInfo.TokensDescriptionShared, dto.TokensDescriptionShared);
        Assert.AreEqual(pairInfo.Type, dto.Type);
    }
}