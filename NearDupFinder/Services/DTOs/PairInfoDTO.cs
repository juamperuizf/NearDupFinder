using Domain;

namespace Services.DTOs;

public class PairInfoDto
{
    public int IdA { get; set; }

    public int IdB { get; set; }

    public double JaccardTitle { get; set; }

    public double JaccardDescription { get; set; }

    public double BrandEq { get; set; }

    public double ModelEq { get; set; }

    public double Score { get; set; }

    public List<string> TokensTitleA { get; set; }

    public List<string> TokensTitleB { get; set; }

    public List<string> TokensTitleShared { get; set; }

    public List<string> TokensDescriptionA { get; set; }

    public List<string> TokensDescriptionB { get; set; }

    public List<string> TokensDescriptionShared { get; set; }

    public string Type { get; set; }
    
    public static PairInfoDto ToDto(PairInfo pairInfo)
    {
        return new PairInfoDto
        {
            IdA = pairInfo.IdA,
            IdB = pairInfo.IdB,
            JaccardTitle = pairInfo.JaccardTitle,
            JaccardDescription = pairInfo.JaccardDescription,
            BrandEq = pairInfo.BrandSimilarity,
            ModelEq = pairInfo.ModelSimilarity,
            Score = pairInfo.Score,
            TokensTitleA = pairInfo.TokensTitleA,
            TokensTitleB = pairInfo.TokensTitleB,
            TokensTitleShared = pairInfo.TokensTitleShared,
            TokensDescriptionA = pairInfo.TokensDescriptionA,
            TokensDescriptionB = pairInfo.TokensDescriptionB,
            TokensDescriptionShared = pairInfo.TokensDescriptionShared,
            Type = pairInfo.Type

        };
    }
    
}
 