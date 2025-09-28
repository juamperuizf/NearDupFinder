using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Domain;

public class DuplicateDetector
{
    
    public string Normalizate(string input)
    {
        string ret = input.ToLower();
        ret = ret.Normalize(NormalizationForm.FormD);
        
        var sb = new StringBuilder();
        foreach (char c in ret)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                if (!char.IsAsciiLetterOrDigit(c))
                {
                    sb.Append(" ");
                }
                else
                {
                    sb.Append(c);
                }
            }
        }
        ret = sb.ToString();
        
        ret = Regex.Replace(ret, @"\s+", " ").Trim();

        return ret;
    }

    public List<string> Tokenize(string input)
    {
        return input
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(token => token.Length > 1)
            .ToList();
    }
    
    public double CalculateJaccard(List<string> tokensA, List<string> tokensB)
    {
        double inter = tokensA.Intersect(tokensB).Count(); 
        double union = tokensA.Union(tokensB).Count();
        if (union == 0)
            return 0;
        return inter / union;

    }

}