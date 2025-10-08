using Repositories;

namespace Services;

public class CatalogService
{
    
    
    public CatalogService(CatalogRepository catalogRepository)
    {
        if (catalogRepository == null)
        {
            throw new ArgumentNullException(nameof(catalogRepository), "Repository must not be null");
        }
    }
}