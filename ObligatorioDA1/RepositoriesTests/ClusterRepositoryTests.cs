using Domain;
using Repositories;

namespace DomainTests
{
    [TestClass]
    public class CatalogRepositoryTests
    {
        private CatalogRepository _repository;
        private Catalog _catalogA;
        private Catalog _catalogB;

        [TestInitialize]
        public void SetUp()
        {
            _repository = new CatalogRepository();
            _catalogA = new Catalog("Catálogo A", "Electrónica y audio");
            _catalogB = new Catalog("Catálogo B", "Electrodomésticos y hogar");
        }
    }
}