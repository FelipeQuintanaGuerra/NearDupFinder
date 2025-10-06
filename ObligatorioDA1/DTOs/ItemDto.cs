namespace DTOs;
using Domain;

public class ItemDto
{
    public string Title { get; set; } = null!;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Description { get; set; } = null!;
    public string Category { get; set; } = string.Empty;
    public Catalog Catalog { get; set; } = null!;
}