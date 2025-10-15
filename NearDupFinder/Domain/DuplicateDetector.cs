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

    
    
    
    public List<string> Tokenize(string input) // paso 2
    {
        return input
            .Split(' ') // separar por espacios (sabemos que no quedan tokens vacios porque fue normalizado)
            .Where(token => token.Length > 1) // Filtramos tokens de un caracter
            .ToList();
    }

    public double CalculateJaccard(List<string> tokensA, List<string> tokensB) // calcular jaccard de dos textos Paso 3
    {
        double inter = tokensA.Intersect(tokensB).Count();
        double union = tokensA.Union(tokensB).Count();
        if (union == 0)
            return 0;
        return inter / union;

    }

    public bool ExistsBrand(string brand) // A IMPLEMENTAR
    {
        return true;
    }

    public int CalculateBrandEq(string brandA, string brandB) // calcular si dos marcas existen y son iguales
    {
        string brand1 = Normalizate(brandA);
        string brand2 = Normalizate(brandB);
        if (ExistsBrand(brand1) && ExistsBrand(brand2))
        {
            if (brand1 == brand2)
            {
                return 1;
            }
        }

        return 0; // no existe una o no son iguales

    }

    public bool ExistsModel(string model) // A IMPLEMENTAR
    {
        return true;
    }

    public int CalculateModelEq(string modelA, string modelB) // calcular si dos modelos existen y son iguales
    {
        string model1 = Normalizate(modelA);
        string model2 = Normalizate(modelB);
        if (ExistsModel(model1) && ExistsModel(model2))
        {
            if (model1 == model2)
            {
                return 1;
            }
        }

        return 0; // no existe una o no son iguales

    }

    public double CalculateScore(double scoreTitle, double scoreDescription, double scoreBrand,
        double scoreModel) //Paso 4
    {
        return scoreTitle * 0.45 + scoreDescription * 0.35 + scoreBrand * 0.1 + scoreModel * 0.1;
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

        double brandEq = CalculateBrandEq(itemA.Brand, itemB.Brand);
        double modelEq = CalculateModelEq(itemA.Model, itemB.Model);

        double score = CalculateScore(jaccardTitle, jaccardDescription, brandEq, modelEq);
        string type = CalculatePairInfoType(score);

        return new PairInfo(
            idA, idB, jaccardTitle, jaccardDescription, brandEq, modelEq, score,
            tokensTitleA, tokensTitleB, sharedTokensTitle,
            tokensDescriptionA, tokensDescriptionB, sharedTokensDescription,
            type
        );
    }

    
}