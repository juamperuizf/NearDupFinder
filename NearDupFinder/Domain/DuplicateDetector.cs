using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Domain;

public class DuplicateDetector
{

    public PairInfo BuildPairInfo(Item itemA, Item itemB)
    {
        if (itemA is null || itemB is null)
            throw new ArgumentException("Los ítems no pueden ser nulos");
        
        if (!ReferenceEquals(itemA.Catalogue, itemB.Catalogue) &&
            itemA.Catalogue.Title != itemB.Catalogue.Title)
            throw new ArgumentException("Los ítems deben pertenecer al mismo catálogo");
        


        int idA = itemA.Id;
        int idB = itemB.Id;
        
        var tokensTitleA = Tokenize(Normalizate(itemA.Title));
        var tokensTitleB = Tokenize(Normalizate(itemB.Title));
        double jaccardTitle = CalculateJaccard(tokensTitleA, tokensTitleB);
        var sharedTitle = GetSharedTokens(tokensTitleA, tokensTitleB);

        var tokensDescA = Tokenize(Normalizate(itemA.Description));
        var tokensDescB = Tokenize(Normalizate(itemB.Description));
        double jaccardDesc = CalculateJaccard(tokensDescA, tokensDescB);
        var sharedDesc = GetSharedTokens(tokensDescA, tokensDescB);

        double brandEq = CalculateBrandSimilarity(itemA.Brand ?? "", itemB.Brand ?? "");
        double modelEq = CalculateModelSimilarity(itemA.Model ?? "", itemB.Model ?? "");

        double score = CalculateScore(jaccardTitle, jaccardDesc, brandEq, modelEq);
        string type = GetPairType(score);

        return new PairInfo(
            idA, idB, jaccardTitle, jaccardDesc, brandEq, modelEq, score,
            tokensTitleA, tokensTitleB, sharedTitle,
            tokensDescA, tokensDescB, sharedDesc,
            type
        );
    }
    
    
    public string Normalizate(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        string result = ToLowerCase(input);
        result = RemoveDiacritics(result);
        result = ReplaceNonAlphanumericWithSpace(result);
        result = CollapseSpaces(result);

        return result;
    }

    
    
    public List<string> Tokenize(string input)
    {
        return input
            .Split(' ')
            .Where(token => token.Length > 1)
            .ToList();
    }
    public List<string> GetSharedTokens(List<string>? tokensA, List<string>? tokensB)
    {
        if (tokensA == null || tokensB == null)
            return new List<string>();

        return tokensA.Intersect(tokensB).ToList();
    }

    
    public double CalculateJaccard(List<string> tokensA, List<string> tokensB)
    {
        double intersection = tokensA.Intersect(tokensB).Count();
        double union = tokensA.Union(tokensB).Count();
        
        return union == 0 ? 0.0 : intersection / union;
    }
    public int CalculateBrandSimilarity(string brandA, string brandB)
    {
        string brand1 = Normalizate(brandA);
        string brand2 = Normalizate(brandB);

        return brand1 == brand2 ? 1 : 0;
    }
    public int CalculateModelSimilarity(string modelA, string modelB)
    {
        string model1 = Normalizate(modelA);
        string model2 = Normalizate(modelB);

        return model1 == model2 ? 1 : 0;
    }

    
    public double CalculateScore(double title, double description, double brand, double model)
    {
        const double weightTitle = 0.45;
        const double weightDescription = 0.35;
        const double weightBrand = 0.10;
        const double weightModel = 0.10;

        return title * weightTitle + description * weightDescription + brand * weightBrand + model * weightModel;
    }
    public string GetPairType(double score)
    {
        if (score < 0.6)
            return "NO DUPLICADO";
        if (score >= 0.75)
            return "DUPLICADO SUGERIDO";
        
        return "POSIBLE DUPLICADO";
    }

    
    private static string ToLowerCase(string text) => text?.ToLowerInvariant() ?? string.Empty;
    private static string RemoveDiacritics(string text)
    {
        var normalized = text.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder();

        foreach (char c in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(c);
            if (category != UnicodeCategory.NonSpacingMark)
                builder.Append(c);
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }
    private static string ReplaceNonAlphanumericWithSpace(string text)
    {
        var builder = new StringBuilder();
        foreach (char c in text)
            builder.Append(char.IsAsciiLetterOrDigit(c) ? c : ' ');
        return builder.ToString();
    }
    private static string CollapseSpaces(string text)
        => Regex.Replace(text, @"\s+", " ").Trim();
    
}