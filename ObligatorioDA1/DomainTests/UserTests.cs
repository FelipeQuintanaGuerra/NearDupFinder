using Domain;

namespace DomainTests;

[TestClass]
public class UserTests
{
    //Tests nombre
    [TestMethod]
    public void UserStoresAndReturnsName()
    {
        var user = new User("Felipe", "Quintana");
        Assert.AreEqual("Felipe", user.Name);
    }
    [TestMethod]
    public void NameCantBeEmpty()
    {
        Assert.ThrowsException<NullReferenceException>(() => new User("", "Quintana"));
    }
    [TestMethod]
    public void NameWithoutNumbers()
    {
        Assert.ThrowsException<ArgumentException>(() => new User("Felipe123", "Quintana"));
    }

    //Tests apellido
    [TestMethod]
    public void UserStoresAndReturnsSurname()
    {
        var user = new User("Felipe", "Quintana");
        Assert.AreEqual("Quintana", user.Surname);
    }
    [TestMethod]
    public void SurnameCantBeEmpty()
    {
        Assert.ThrowsException<NullReferenceException>(() => new User("Felipe", ""));
    }
    [TestMethod]
    public void SurnameCantHaveNumbers()
    {
        Assert.ThrowsException<ArgumentException>(() => new User("Felipe", "Quintana123"));
    }

    
    //Tests email
    [TestMethod]
    public void UserStoresAndReturnsMail()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com");
        Assert.AreEqual("mail@mail.com", user.Mail);
    }
    
    //Tests fecha de nacimiento
    
    //Tests contrasena
}