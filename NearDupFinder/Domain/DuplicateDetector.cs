using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Domain;

public class DuplicateDetector
{

    public string Normalizate(string input)
    {
        string result = ToLowerCase(input);
        result = RemoveDiacritics(result);
        result = ReplaceNonAlphanumericWithSpace(result);
        result = CollapseSpaces(result);

        return result;
    }
    
    public List<string> Tokenize(string input) // paso 2
    {
        return input
            .Split(' ')
            .Where(token => token.Length > 1)
            .ToList();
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

    public List<string> SharedTokens(List<string> tokensA, List<string> tokensB)
    {
        List<string> vacio = new List<string>();
        if (tokensA == vacio || tokensB == vacio)
        {
            return vacio;
        }

        return tokensA.Intersect(tokensB).ToList();
    }

    public string CalculatePairInfoType(double score)
    {
        if (score < 0.6)
        {
            return "NO DUPLICADO";
        }
        else if (score >= 0.75)
        {
            return "DUPLICADO SUGERIDO";
        }
        else
        {
            return "POSIBLE DUPLICADO";
        }

    }

    private void ValidatePairInfoNull(PairInfo pairInfo)
    {
        if (pairInfo == null)
        {
            throw new ArgumentException("El pairInfo no puede ser nulo");
        }
    }
    
    public PairInfo BuildPairInfo(Item itemA, Item itemB)
    {
        if (itemA == null || itemB == null)
            throw new ArgumentException("Los ítems no pueden ser nulos");
        if (itemA.Catalogue != itemB.Catalogue)
            throw new ArgumentException("Los ítems deben pertenecer al mismo catálogo");

        // --- Copiar literalmente toda la lógica de Catalogue.CreatePairInfo ---
        int idA = itemA.Id;
        int idB = itemB.Id;

        string titleA = Normalizate(itemA.Title);
        string titleB = Normalizate(itemB.Title);
        var tokensTitleA = Tokenize(titleA);
        var tokensTitleB = Tokenize(titleB);
        double jaccardTitle = CalculateJaccard(tokensTitleA, tokensTitleB);
        var sharedTokensTitle = SharedTokens(tokensTitleA, tokensTitleB);

        string descriptionA = Normalizate(itemA.Description);
        string descriptionB = Normalizate(itemB.Description);
        var tokensDescriptionA = Tokenize(descriptionA);
        var tokensDescriptionB = Tokenize(descriptionB);
        double jaccardDescription = CalculateJaccard(tokensDescriptionA, tokensDescriptionB);
        var sharedTokensDescription = SharedTokens(tokensDescriptionA, tokensDescriptionB);

        double brandEq = CalculateBrandSimilarity(itemA.Brand, itemB.Brand);
        double modelEq = CalculateModelSimilarity(itemA.Model, itemB.Model);

        double score = CalculateScore(jaccardTitle, jaccardDescription, brandEq, modelEq);
        string type = CalculatePairInfoType(score);

        return new PairInfo(
            idA, idB, jaccardTitle, jaccardDescription, brandEq, modelEq, score,
            tokensTitleA, tokensTitleB, sharedTokensTitle,
            tokensDescriptionA, tokensDescriptionB, sharedTokensDescription,
            type
        );
    }
    private static string ToLowerCase(string text) => text.ToLowerInvariant();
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