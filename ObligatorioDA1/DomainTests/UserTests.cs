using Domain;

namespace DomainTests;

[TestClass]
public class UserTests
{
    //Tests nombre
    [TestMethod]
    public void UserStoresAndReturnsName()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
        Assert.AreEqual("Felipe", user._name);
    }

    [TestMethod]
    public void NameCantBeEmpty()
    {
        Assert.ThrowsException<NullReferenceException>(() =>
            new User("", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0));
    }

    [TestMethod]
    public void NameWithoutNumbers()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe123", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0));
    }

    //Tests apellido
    [TestMethod]
    public void UserStoresAndReturnsSurname()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
        Assert.AreEqual("Quintana", user._surname);
    }

    [TestMethod]
    public void SurnameCantBeEmpty()
    {
        Assert.ThrowsException<NullReferenceException>(() =>
            new User("Felipe", "", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0));
    }

    [TestMethod]
    public void SurnameCantHaveNumbers()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana123", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0));
    }


    //Tests email
    [TestMethod]
    public void UserStoresAndReturnsMail()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
        Assert.AreEqual("mail@mail.com", user._mail);
    }

    [TestMethod]
    public void MailIsValidFormat()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail", new DateTime(2000, 1, 1), "Password1.", 0));
    }


    //Tests fecha de nacimiento
    [TestMethod]
    public void UserStoresAndReturnsBirthDate()
    {
        var birthDate = new DateTime(2000, 1, 1);
        var user = new User("Felipe", "Quintana", "felipe@mail.com", birthDate, "Password1.", 0);
        Assert.AreEqual(birthDate, user._birthDate);
    }

    [TestMethod]
    public void BirthDateCantBeFuture()
    {
        var futureDate = DateTime.Today.AddDays(1);
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail@mail.com", futureDate, "Password1.", 0));
    }
    [TestMethod]
    public void BirthDateShowsCorrectFormat()
    {
        var birthDate = new DateTime(2000, 1, 21);
        var user = new User("Felipe", "Quintana", "felipe@mail.com", birthDate, "Password1.", 0);
        Assert.AreEqual("1-21-2000", user.BirthDateToString(birthDate));    }

    [TestMethod]
    public void BirthDateCantBeTooOld()
    {
        var oldestDate = new DateTime(1899, 12, 31);
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail@mail.com", oldestDate, "Password1.", 0));
    }
   

    //Tests contrasena
    [TestMethod]
    public void PasswordLongerThan8()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Pass1.", 0));
    }
    [TestMethod]
    public void PasswordHasUpper()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "password1.", 0));
    }
    [TestMethod]
    public void PasswordHasLower()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "PASSWORD1.", 0));
    }
    [TestMethod]
    public void PasswordHasNumber()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password.", 0));
    }
    [TestMethod]
    public void PasswordHasSpecial()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1", 0));
    }
    [TestMethod]
    public void SamePasswordGeneratesDifferentHash()
    {
        var user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
        var user2 = new User("Antony", "Correa", "antony@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);

        Assert.AreNotEqual(user._password, user2._password); 
    }
    [TestMethod]
    public void CanVerifyPassword()
    {
        var user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000,1,1), "Password123@", 0);
        Assert.IsTrue(user.VerifyPassword("Password123@"));
        Assert.IsFalse(user.VerifyPassword("Wrong123@"));
    }
    
    //Tests rol
    [TestMethod]
    public void UserMustStoreAndReturnARole()
    {
        var user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000,1,1), "Password123@", 2);
        Assert.AreEqual(UserRoles.Both, user._role);
    }
    
    [TestMethod]
    public void RoleMustBeValid()
    {
        Assert.ThrowsException<ArgumentException>(() => new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000, 1, 1), "Password123@", 99));
    }

    [TestMethod]
    public void IsAdminWorksCorrectly()
    {
        var userAdmin = 
            new User("Felipe",
            "Quintana",
            "felipe@mail.com",
            new DateTime(2000, 1, 1),
            "Password123@",
            0
            );
        var userNotAdmin = 
            new User("Antony",
                "Correa",
                "antony@mail.com",
                new DateTime(2000, 1, 1),
                "Password123@",
                1
            );
        var userAdmin2 = 
            new User("Juan",
                "Vieites",
                "juan@mail.com",
                new DateTime(2000, 1, 1),
                "Password123@",
                2
            );
        Assert.IsTrue(userAdmin._isAdmin);
        Assert.IsFalse(userNotAdmin._isAdmin);
        Assert.IsTrue(userAdmin2._isAdmin);
    }

}