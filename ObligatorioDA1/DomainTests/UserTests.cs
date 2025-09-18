using Domain;

namespace DomainTests;

[TestClass]
public class UserTests
{
    //Tests nombre
    [TestMethod]
    public void UserStoresAndReturnsName()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com");
        Assert.AreEqual("Felipe", user.Name);
    }
    [TestMethod]
    public void NameCantBeEmpty()
    {
        Assert.ThrowsException<NullReferenceException>(() => new User("", "Quintana", "mail@mail.com"));
    }
    [TestMethod]
    public void NameWithoutNumbers()
    {
        Assert.ThrowsException<ArgumentException>(() => new User("Felipe123", "Quintana", "mail@mail.com"));
    }

    //Tests apellido
    [TestMethod]
    public void UserStoresAndReturnsSurname()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com");
        Assert.AreEqual("Quintana", user.Surname);
    }
    [TestMethod]
    public void SurnameCantBeEmpty()
    {
        Assert.ThrowsException<NullReferenceException>(() => new User("Felipe", "", "mail@mail.com"));
    }
    [TestMethod]
    public void SurnameCantHaveNumbers()
    {
        Assert.ThrowsException<ArgumentException>(() => new User("Felipe", "Quintana123", "mail@mail.com"));
    }

    
    //Tests email
    [TestMethod]
    public void UserStoresAndReturnsMail()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com");
        Assert.AreEqual("mail@mail.com", user.Mail);
    }
    [TestMethod]
    public void MailIsValidFormat()
    {
        Assert.ThrowsException<ArgumentException>(() => new User("Felipe", "Quintana", "mail"));
    }

    
    //Tests fecha de nacimiento
    [TestMethod]
    public void UserStoresAndReturnsBirthDate()
    {
        var birthDate = new DateTime(2000, 1, 1);
        var user = new User("Felipe", "Quintana", "felipe@mail.com",birthDate);
        Assert.AreEqual(birthDate, user.BirthDate);
    }

    
    //Tests contrasena
}