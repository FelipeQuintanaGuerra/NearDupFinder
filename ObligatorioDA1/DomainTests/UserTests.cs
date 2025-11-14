using Domain;

namespace DomainTests;

[TestClass]
public class UserTests
{
    UserRoles _adminReviewer = UserRoles.Admin | UserRoles.Revisor;   
    [TestMethod]
    public void UserStoresAndReturnsName()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
        Assert.AreEqual("Felipe", user.Name);
    }

    [TestMethod]
    public void NameCantBeEmpty()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0));
    }

    [TestMethod]
    public void NameWithoutNumbers()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe123", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0));
    }

    [TestMethod]
    public void UserStoresAndReturnsSurname()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
        Assert.AreEqual("Quintana", user.Surname);
    }

    [TestMethod]
    public void SurnameCantBeEmpty()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0));
    }

    [TestMethod]
    public void SurnameCantHaveNumbers()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana123", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0));
    }


    [TestMethod]
    public void UserStoresAndReturnsMail()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
        Assert.AreEqual("mail@mail.com", user.Mail);
    }

    [TestMethod]
    public void MailIsValidFormat()
    {
        Assert.ThrowsException<ArgumentException>(() =>
            new User("Felipe", "Quintana", "mail", new DateTime(2000, 1, 1), "Password1.", 0));
    }


    [TestMethod]
    public void UserStoresAndReturnsBirthDate()
    {
        var birthDate = new DateTime(2000, 1, 1);
        var user = new User("Felipe", "Quintana", "felipe@mail.com", birthDate, "Password1.", 0);
        Assert.AreEqual(birthDate, user.BirthDate);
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

        Assert.AreNotEqual(user.Password, user2.Password); 
    }
    [TestMethod]
    public void CanVerifyPassword()
    {
        var user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000,1,1), "Password123@", 0);
        Assert.IsTrue(user.VerifyPassword("Password123@"));
        Assert.IsFalse(user.VerifyPassword("Wrong123@"));
    }
    
    [TestMethod]
    public void UserMustStoreAndReturnARole()
    {
        var user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000,1,1), "Password123@", _adminReviewer);
        Assert.AreEqual(_adminReviewer, user.Role);
    }

    [TestMethod]
    public void IsAReviewerWorksCorrectly()
    {
        var userNotReviewer = 
            new User("Felipe",
            "Quintana",
            "felipe@mail.com",
            new DateTime(2000, 1, 1),
            "Password123@",
            0
            );
        var userReviewer = 
            new User("Antony",
                "Correa",
                "antony@mail.com",
                new DateTime(2000, 1, 1),
                "Password123@",
                UserRoles.Revisor
            );
        var userReviewer2 = 
            new User("Juan",
                "Vieites",
                "juan@mail.com",
                new DateTime(2000, 1, 1),
                "Password123@",
                _adminReviewer
            );
        Assert.IsFalse(userNotReviewer.IsReviewer);
        Assert.IsTrue(userReviewer.IsReviewer);
        Assert.IsTrue(userReviewer2.IsReviewer);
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
                UserRoles.Revisor
            );
        var userAdmin2 = 
            new User("Juan",
                "Vieites",
                "juan@mail.com",
                new DateTime(2000, 1, 1),
                "Password123@",
                _adminReviewer
            );
        Assert.IsTrue(userAdmin.IsAdmin);
        Assert.IsFalse(userNotAdmin.IsAdmin);
        Assert.IsTrue(userAdmin2.IsAdmin);
    }
    
    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void SurnameCantBeWhiteSpace()
    {
        User user = new User("Felipe", "  ", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
    }
    
    [ExpectedException(typeof(ArgumentException))]
    [TestMethod]
    public void NameCantBeWhiteSpace()
    {
        User user = new User(" ", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
    }

    [TestMethod]
    public void UserRoleOperatorIsAValidRole()
    {
        User user = new User("UserName", "Surname","mail@mail.com",new DateTime(2000,04,09),"Password1.",UserRoles.Operario);
        Assert.AreEqual(user.Role,UserRoles.Operario);
        Assert.IsTrue(user.IsOperator);
        Assert.IsFalse(user.IsAdmin);
        Assert.IsFalse(user.IsReviewer);
    }
    
    [TestMethod]
    public void UserCanHaveMultipleRoles()
    {
        var roles = UserRoles.Admin | UserRoles.Operario | UserRoles.Revisor;
        var user = new User("Juan", "Perez", "juan@mail.com", new DateTime(1990, 5, 1), "Password1.", roles);

        Assert.AreEqual(roles, user.Role);
        Assert.IsTrue(user.IsAdmin);
        Assert.IsTrue(user.IsReviewer);
        Assert.IsTrue(user.IsOperator);
    }
    
    [TestMethod]
    public void AddNotification_ShouldStoreNotificationInUser()
    {
        var user = new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
        var notification = new Notification(user, "Mensaje");

        user.AddNotification(notification);

        Assert.AreEqual(1, user.Notifications.Count);
    }
    [TestMethod]
    public void GetUserNotifications_ShouldReturnOnlyUnreadNotificationsOfUser()
    {
        var user1 = new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
        var user2 = new User("Juan", "Perez", "juan@mail.com", new DateTime(1990, 5, 1), "Password1.", 0);

        var n1 = new Notification(user1, "Msg1");
        var n2 = new Notification(user1, "Msg2");
        var n3 = new Notification(user1, "Msg3");
        var n4 = new Notification(user2, "Otro usuario");

        n2.MarkAsRead();

        user1.AddNotification(n1);
        user1.AddNotification(n2);
        user1.AddNotification(n3);
        user2.AddNotification(n4);

        var result1 = user1.GetUserNotifications();
        var result2 = user2.GetUserNotifications();

        Assert.AreEqual(2, result1.Count);
        CollectionAssert.Contains(result1, n1);
        CollectionAssert.Contains(result1, n3);
        CollectionAssert.DoesNotContain(result1, n2);
        CollectionAssert.DoesNotContain(result1, n4);
        Assert.AreEqual(1, result2.Count);
        CollectionAssert.Contains(result2, n4);
    }
    
    [TestMethod]
    public void GetUserNotifications_IfNoNotifications_ShouldReturnEmptyList()
    {

        var user = new User("Felipe", "Quintana", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
        var result = user.GetUserNotifications();
        Assert.AreEqual(0, result.Count);
    }
}