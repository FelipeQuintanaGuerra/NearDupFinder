using CsvHelper.Configuration;
using Domain;

namespace DTOs;

public class MapCreateItemDTO : ClassMap<CreateItemDTO>
{
    public string id { get; set; }
    public string titulo { get; set; }
    
    public string marca { get; set; }
    
    public string modelo { get; set; }
    
    public string descripción { get; set; }
    
    public string categoría { get; set; }
    
    public string catalogo { get; set; }

    public MapCreateItemDTO()
    {
        Map(m => m.Id).Name("id");
        Map(m => m.Title).Name("titulo");
        Map(m => m.Brand).Name("marca");
        Map(m => m.Model).Name("modelo");
        Map(m => m.Description).Name("descripcion");
        Map(m => m.Category).Name("categoria");
        Map(m => m.Catalog).Name("catalogo");
    }
}
