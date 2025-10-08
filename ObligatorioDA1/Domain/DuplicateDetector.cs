using System.Globalization;
using System.Text;

namespace Domain;

public class DuplicateDetector
{
    public record DetectionResult(
        double Score,
        double JaccardTitulo,
        double JaccardDescripcion,
        int MarcaEq,
        int ModeloEq,
        List<string> TokensTituloCompartidos,
        List<string> TokensDescripcionCompartidos,
        string Nivel
    );
    
    public string RemoveAccents(string text)
    {
        if (text == null) return string.Empty;
        var normalizedString = text.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();

        foreach (var c in normalizedString)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                stringBuilder.Append(c);
        }

        return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
    }
    public string Normalize(string input)
    {
        if (input == null) return string.Empty;
        return RemoveAccents(input.ToLower().Trim());
    }
    
    public List<string> Tokenize(string text)
    {
        return text.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length > 1)
            .ToList();
    }
    
    public bool AreEqual(string? a, string? b)
    {
        if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b)) return false;
        return Normalize(a) == Normalize(b);
    }
    public double Jaccard(IEnumerable<string> a, IEnumerable<string> b)
    {
        var setA = a.ToHashSet();
        var setB = b.ToHashSet();

        int inter = setA.Intersect(setB).Count();
        int union = setA.Union(setB).Count();

        return union == 0 ? 0 : Math.Round(((double)inter / union), 2);
    }
}