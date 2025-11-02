using Domain;

namespace DTOs;

public class ItemDTO
{
    public string Id {get; set;}
    public string Title { get; set; }
    public string Brand {  get; set; }
    public string Model {get; set; }
    public string Description {get; set; }
    public string Category { get; set; }
    public int Price { get; set; }
    public int Stock { get; set; }
    public string? ImageBase64 { get; set; }
    public Catalog Catalog { get; set; }
}