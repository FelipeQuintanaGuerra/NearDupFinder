namespace DTOs;
using Domain;

public class CreateItemDTO
{
    public int Id { get; set; }
    public string Title { get; set; }
    
    public string Brand { get; set; }
    
    public string Model { get; set; }
    
    public string Description { get; set; }
    
    public string Category { get; set; }
    
    public Catalog Catalog { get; set; }
    
}