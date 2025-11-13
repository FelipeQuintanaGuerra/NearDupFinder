using System.Globalization;
using System.Text;
using Lucene.Net.Tartarus.Snowball.Ext;

namespace Domain;

public class DuplicateDetector
{
    private static readonly SpanishStemmer Stemmer = new SpanishStemmer();
    
    public static string Stem(string word)
    {
        Stemmer.SetCurrent(word);
        Stemmer.Stem();
        return Stemmer.Current;
    }
    
    public record DetectionResult(
        double Score,
        double JaccardTitle,
        double JaccardDescription,
        int BrandEq,
        int ModelEq,
        IEnumerable<string> TokensTitleIntersection,
        IEnumerable<string> TokensDescriptionIntersection,
        string Level
    );

    public static DetectionResult Compare(Item item1, Item item2)
    {
        string normTitle1 = Normalize(item1.Title);
        string normTitle2 = Normalize(item2.Title);
        string normDescription1 = Normalize(item1.Description);
        string normDescription2 = Normalize(item2.Description);

        var tokensTitleA = Tokenize(normTitle1);
        var tokensTitleB = Tokenize(normTitle2);
        var tokensTitleIntersection = tokensTitleA.Intersect(tokensTitleB);
        var tokensDescriptionA = Tokenize(normDescription1);
        var tokensDescriptionB = Tokenize(normDescription2);
        var tokensDescriptionIntersection = tokensDescriptionA.Intersect(tokensDescriptionB);

        double jaccardTitle = Jaccard(tokensTitleA, tokensTitleB);
        double jaccardDescription = Jaccard(tokensDescriptionA, tokensDescriptionB);

        int brandEq = AreEqual(item1.Brand, item2.Brand) ? 1 : 0;
        int modelEq = AreEqual(item1.Model, item2.Model) ? 1 : 0;

        double score = Math.Round((0.45 * jaccardTitle
                                   + 0.35 * jaccardDescription
                                   + 0.10 * brandEq
                                   + 0.10 * modelEq), 3);

        string level = score >= 0.75 ? "DUPLICADO SUGERIDO"
            : score >= 0.60 ? "POSIBLE DUPLICADO"
            : "NO DUPLICADO";

      var result = new DetectionResult(  
        score,
        jaccardTitle,
        jaccardDescription,
        brandEq,
        modelEq,
        tokensTitleIntersection,
        tokensDescriptionIntersection,
        level);
      
      return result;
    }
    
    public static string RemoveAccents(string text)
    {
        if (text == "") return string.Empty;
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
    public static string Normalize(string input)
    {
        return RemoveAccents(input.ToLower().Trim());
    }
    
    private static readonly List<string> Stopwords = new List<string>()
    {
        "el", "la", "los", "las", "un", "una", "unos", "unas", "de", "del", "en", "y",
        "a", "por", "para", "con", "sin", "al", "su", "sus", "este", "esta", "estos",
        "estas", "ese", "esa", "esos", "esas", "lo", "que", "se", "o", "u", "es"
    };
    
    public static List<string> Tokenize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return new List<string>();
        }
        List<string> tokens = text.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(t => Normalize(t))
            .Where(t => t.Length > 1 && !Stopwords.Contains(t))
            .Select(t => Stem(t)) 
            .ToList();;
        Console.WriteLine(tokens[0]);
        return tokens;
    }
    
    public static bool AreEqual(string? a, string? b)
    {
        if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b)) return false;
        return Normalize(a) == Normalize(b);
    }
    public static double Jaccard(IEnumerable<string> a, IEnumerable<string> b)
    {
        var setA = a.ToHashSet();
        var setB = b.ToHashSet();

        int inter = setA.Intersect(setB).Count();
        int union = setA.Union(setB).Count();

        return union == 0 ? 0 : Math.Round(((double)inter / union), 2);
    }
}