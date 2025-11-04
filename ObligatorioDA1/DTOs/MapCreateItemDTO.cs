using CsvHelper.Configuration;
using Domain;

namespace DTOs;

public class MapItemDTO : ClassMap<ItemDTO>
{
    public string id { get; set; }
    public string titulo { get; set; }
    
    public string marca { get; set; }
    
    public string modelo { get; set; }
    
    public string descripción { get; set; }
    
    public string categoría { get; set; }

    public int precio { get; set; }
    public int stock { get; set; }
    public string? imagen { get; set; }

    public string catalogo { get; set; }

    public MapItemDTO()
    {
        Map(m => m.Id).Name("id");
        Map(m => m.Title).Name("titulo");
        Map(m => m.Brand).Name("marca");
        Map(m => m.Model).Name("modelo");
        Map(m => m.Description).Name("descripcion");
        Map(m => m.Category).Name("categoria");
        Map(m => m.Price).Name("precio");
        Map(m => m.Stock).Name("stock");
        Map(m => m.ImageBase64).Name("imagen");
        Map(m => m.Catalog).Name("catalogo");
    }
}
