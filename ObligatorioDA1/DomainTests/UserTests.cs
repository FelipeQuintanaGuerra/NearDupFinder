using Domain;

namespace DomainTests;

[TestClass]
public class UserTests
{
    //Tests nombre
    [TestMethod]
    public void UserStoresAndReturnsName()
    {
        var user = new User("Felipe");
        Assert.AreEqual("Felipe", user.Name);
    }
    [TestMethod]
    public void NotAnEmptyName()
    {
        Assert.ThrowsException<ArgumentException>(() => new User(""));
    }
    [TestMethod]
    public void NameWithoutNumbers()
    {
        Assert.ThrowsException<ArgumentException>(() => new User("Felipe123"));
    }

    //Tests apellido
    [TestMethod]
    public void UserStoresAndReturnsSurname()
    {
        var user = new User("Felipe", "Quintana");
        Assert.AreEqual("Quintana", user.Surname);
    }

    
}