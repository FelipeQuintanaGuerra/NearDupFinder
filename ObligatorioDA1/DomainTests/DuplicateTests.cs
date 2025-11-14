using Domain;

namespace DomainTests;

[TestClass]
public class DuplicateTests
{
    [TestMethod]
    public void ConstructorComputesDetectionValues()
    { 
        var catalog1 = new Catalog("Title","Description"); 
        var item1 = new Item(null, "Samsung Galaxy S21",  "Samsung", "S21", "Smartphone con cámara de 64MP", "",100,5,null, catalog1, null); 
        var item2 = new Item(null, "Samsung Galaxy S21 Ultra","Samsung", "S21 Ultra", "Smartphone Samsung con gran cámara", "",100,5, null,catalog1, null);

        var duplicate = new Duplicate(item1, item2);

        Assert.IsNotNull(duplicate);
        Assert.AreEqual(item1, duplicate.Item1);
        Assert.AreEqual(item2, duplicate.Item2);
        Assert.IsTrue(duplicate.Score >= 0 && duplicate.Score <= 1, "Score fuera de rango [0,1]");
        Assert.IsTrue(duplicate.JaccardTitle >= 0);
        Assert.IsTrue(duplicate.JaccardDescription >= 0);
        Assert.IsNotNull(duplicate.Level);
    }
}
    