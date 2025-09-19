using Domain;

namespace DomainTests;

[TestClass]
public class UserTests
{
    //Tests nombre
    [TestMethod]
    public void UserStoresAndReturnsName()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.");
        Assert.AreEqual("Felipe", user.Name);
    }

    [TestMethod]
    public void NameCantBeEmpty()
    {
        Assert.ThrowsException<NullReferenceException>(() =>
            new User("", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1."));
    }

    [TestMethod]
    public void NameWithoutNumbers()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe123", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1."));
    }

    //Tests apellido
    [TestMethod]
    public void UserStoresAndReturnsSurname()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.");
        Assert.AreEqual("Quintana", user.Surname);
    }

    [TestMethod]
    public void SurnameCantBeEmpty()
    {
        Assert.ThrowsException<NullReferenceException>(() =>
            new User("Felipe", "", "mail@mail.com", new DateTime(2000, 1, 1), "Password1."));
    }

    [TestMethod]
    public void SurnameCantHaveNumbers()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana123", "mail@mail.com", new DateTime(2000, 1, 1), "Password1."));
    }


    //Tests email
    [TestMethod]
    public void UserStoresAndReturnsMail()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.");
        Assert.AreEqual("mail@mail.com", user.Mail);
    }

    [TestMethod]
    public void MailIsValidFormat()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail", new DateTime(2000, 1, 1), "Password1."));
    }


    //Tests fecha de nacimiento
    [TestMethod]
    public void UserStoresAndReturnsBirthDate()
    {
        var birthDate = new DateTime(2000, 1, 1);
        var user = new User("Felipe", "Quintana", "felipe@mail.com", birthDate, "Password1.");
        Assert.AreEqual(birthDate, user.BirthDate);
    }

    [TestMethod]
    public void BirthDateCantBeFuture()
    {
        var futureDate = DateTime.Today.AddDays(1);
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail@mail.com", futureDate, "Password1."));
    }

    [TestMethod]
    public void BirthDateCantBeTooOld()
    {
        var oldestDate = new DateTime(1899, 12, 31);
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail@mail.com", oldestDate, "Password1."));
    }
    //Tests para corregir el formato del cumpleanos


    //Tests contrasena
    [TestMethod]
    public void UserStoresAndReturnsPassword()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.");
        Assert.AreEqual("Password1.", user.Password);
    }

    [TestMethod]
    public void PasswordLongerThan8()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Pass1."));
    }
    [TestMethod]
    public void PasswordHasUpper()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "password1."));
    }
    [TestMethod]
    public void PasswordHasLower()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "PASSWORD1."));
    }
    [TestMethod]
    public void PasswordHasNumber()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password."));
    }
    [TestMethod]
    public void PasswordHasSpecial()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1"));
    }
    [TestMethod]
    public void PasswordIsStoredHashed()
    {
        var user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000, 1, 1), "Password1.");
        Assert.AreNotEqual("Password1.", user.Password); 
        Assert.AreEqual(64, user.Password.Length);
    }
    [TestMethod]
    public void SamePasswordGeneratesDifferentHash()
    {
        var user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000, 1, 1), "Password1.");
        var user2 = new User("Antony", "Correa", "antony@mail.com", new DateTime(2000, 1, 1), "Password1.");

        Assert.AreNotEqual(user.Password, user2.Password); 
    }
    [TestMethod]
    public void CanVerifyPassword()
    {
        var user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000,1,1), "Password123@");
        Assert.IsTrue(user.VerifyPassword("Password123@"));
        Assert.IsFalse(user.VerifyPassword("Wrong123@"));
    }
}