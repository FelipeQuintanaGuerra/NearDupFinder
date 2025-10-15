using Domain;

namespace DTOs;

public class DuplicateDTO
{
    public Item Item1 { get; set;}
    public Item Item2 { get; set;}
    public double Score { get; set;}
    public double JaccardTitle { get; set;}
    public double JaccardDescription { get; set;}
    public int BrandEq { get; set;}
    public int ModelEq { get; set;}
    public IEnumerable<string> TokensTitleIntersection { get; set;}
    public IEnumerable<string> TokensDescriptionIntersection { get; set;}
    public string Level { get; set;}
    public bool IsDuplicate { get; set; }

}