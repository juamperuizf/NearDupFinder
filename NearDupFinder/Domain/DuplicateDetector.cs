using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Lucene.Net.Analysis.Snowball;
using Lucene.Net.Analysis.TokenAttributes;
using Lucene.Net.Util;

namespace Domain;

public class DuplicateDetector
{
    private const double WeightTitle = 0.45;
    private const double WeightDescription = 0.35;
    private const double WeightBrand = 0.10;
    private const double WeightModel = 0.10;
    
    private static readonly HashSet<string> Stopwords = new(StringComparer.OrdinalIgnoreCase)
    {
        "el", "la", "los", "las", "en", "de", "y", "a", "un", "una", "por", "para", "con", "se", "su"
    };
    
    public PairInfo BuildPairInfo(Item itemA, Item itemB)
    {
        ValidateItems(itemA, itemB);
        
        int idA = itemA.Id;
        int idB = itemB.Id;
        
        var tokensTitleA = Tokenize(NormalizeText(itemA.Title));
        var tokensTitleB = Tokenize(NormalizeText(itemB.Title));
        double jaccardTitle = CalculateJaccard(tokensTitleA, tokensTitleB);
        var sharedTitle = GetSharedTokens(tokensTitleA, tokensTitleB);

        var tokensDescA = Tokenize(NormalizeText(itemA.Description));
        var tokensDescB = Tokenize(NormalizeText(itemB.Description));
        double jaccardDesc = CalculateJaccard(tokensDescA, tokensDescB);
        var sharedDesc = GetSharedTokens(tokensDescA, tokensDescB);

        double brandEq = CompareBrands(itemA.Brand ?? "", itemB.Brand ?? "");
        double modelEq = CompareModels(itemA.Model ?? "", itemB.Model ?? "");

        double score = CalculateScore(jaccardTitle, jaccardDesc, brandEq, modelEq);
        string type = GetPairType(score);

        return new PairInfo(
            idA, idB, jaccardTitle, jaccardDesc, brandEq, modelEq, score,
            tokensTitleA, tokensTitleB, sharedTitle,
            tokensDescA, tokensDescB, sharedDesc,
            type
        );
    }
    
    public List<string> ProcessText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return new List<string>();

        string normalized = NormalizeText(text);
        List<string> tokens = Tokenize(normalized);
        List<string> filteredTokens = RemoveStopwords(tokens);
        List<string> stemmedTokens = ApplyStemming(filteredTokens);

        return stemmedTokens;
    }

    public string NormalizeText(string? input)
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

    public List<string> RemoveStopwords(List<string> tokens)
    {
        return tokens.Where(token => !Stopwords.Contains(token)).ToList();
    }
    
    
    public List<string> ApplyStemming(List<string> tokens)
    {
        var analyzer = new SnowballAnalyzer(LuceneVersion.LUCENE_48, "Spanish");
        var stemmedTokens  = new List<string>();

        foreach (var token in tokens)
        {
            using var textReader = new StringReader(token);
            using var tokenStream = analyzer.GetTokenStream("", textReader );
            var currentTerm  = tokenStream.AddAttribute<ICharTermAttribute>();
            tokenStream.Reset();
            
            if (tokenStream.IncrementToken())
                stemmedTokens .Add(currentTerm .ToString());

            tokenStream.End();
        }

        return stemmedTokens ;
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
    
    public int CompareBrands(string brandA, string brandB)
    {
        string brand1 = NormalizeText(brandA);
        string brand2 = NormalizeText(brandB);

        return brand1 == brand2 ? 1 : 0;
    }
    
    public int CompareModels(string modelA, string modelB)
    {
        string model1 = NormalizeText(modelA);
        string model2 = NormalizeText(modelB);

        return model1 == model2 ? 1 : 0;
    }
    
    public double CalculateScore(double title, double description, double brand, double model)
    {
        return title * WeightTitle
               + description * WeightDescription
               + brand * WeightBrand
               + model * WeightModel;
    }
    
    public string GetPairType(double score)
    {
        if (score < 0.6)
            return "NO DUPLICADO";
        if (score >= 0.75)
            return "DUPLICADO SUGERIDO";
        
        return "POSIBLE DUPLICADO";
    }
    
    private static void ValidateItems(Item itemA, Item itemB)
    {
        if (itemA is null || itemB is null)
            throw new ArgumentException("Los ítems no pueden ser nulos");

        if ((itemA.Catalogue != itemB.Catalogue) &&
            itemA.Catalogue.Title != itemB.Catalogue.Title)
            throw new ArgumentException("Los ítems deben pertenecer al mismo catálogo");
    }
    private static string ToLowerCase(string? text) => text?.ToLowerInvariant() ?? string.Empty;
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