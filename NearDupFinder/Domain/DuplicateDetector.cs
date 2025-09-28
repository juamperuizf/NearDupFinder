using System.Globalization;
using System.Text;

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

        return ret;
    }
}