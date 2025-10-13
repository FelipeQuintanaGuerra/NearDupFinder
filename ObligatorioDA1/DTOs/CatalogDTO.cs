using Domain;

namespace DTOs;

public class CatalogDTO
{
    public string Title { get; set; }
    public string Description { get; set; }
    public List<Item> Items { get; set; } = new();
}