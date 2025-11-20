using System.ComponentModel.DataAnnotations.Schema;

namespace Domain;

public class Duplicate
{
    public int Id { get; private set; }
    public Item Item1 { get; set;}
    public Item Item2 { get; set;}
    public double Score { get; set;}
    public double JaccardTitle { get; set;}
    public double JaccardDescription { get; set;}
    public int BrandEq { get; set;}
    public int ModelEq { get; set;}
    [NotMapped]
    public IEnumerable<string> TokensTitleIntersection { get; set;}
    public Catalog Catalog { get; set; }
    
    [NotMapped]
    public IEnumerable<string> TokensDescriptionIntersection { get; set;}
    public string Level { get; set;}
    public bool IsDuplicate = true;

    private Duplicate()
    {
    }

    public Duplicate(Item item1, Item item2)
    {
        var detectionResult = DuplicateDetector.Compare(item1, item2);
        Item1 = item1;
        Item2 = item2;
        Score = detectionResult.Score;
        JaccardTitle = detectionResult.JaccardTitle;
        JaccardDescription = detectionResult.JaccardDescription;
        BrandEq = detectionResult.BrandEq;
        ModelEq = detectionResult.ModelEq;
        TokensTitleIntersection = detectionResult.TokensTitleIntersection;
        TokensDescriptionIntersection = detectionResult.TokensDescriptionIntersection;
        Level = detectionResult.Level;
        Catalog = item1.Catalog;
    }
}