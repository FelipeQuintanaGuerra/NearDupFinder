using Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DomainTests
{
    [TestClass]
    public class NotificationTests
    {
        [TestMethod]
        public void Constructor_AssignsUserAndMessage()
        {
            var user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
            var message = "Tienes un nuevo mensaje";

            var notification = new Notification(user, message);

            Assert.AreEqual(user, notification.User);
            Assert.AreEqual(message, notification.Message);
        }
        [TestMethod]
        public void Notification_IsUnreadByDefault()
        {
            var user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
            var message = "Mensaje de prueba";

            var notification = new Notification(user, message);

            Assert.IsFalse(notification.IsRead);
        }
        
        [TestMethod]
        public void MarkAsRead_SetsIsReadToTrue()
        {
            var user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
            var message = "Mensaje de prueba";
            var notification = new Notification(user, message);

            notification.MarkAsRead();

            Assert.IsTrue(notification.IsRead);
        }

        [TestMethod]
        public void Constructor_ThrowsIfUserIsNull()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new Notification(null!, "Mensaje de prueba"));
        }
        [TestMethod]
        public void Constructor_ThrowsIfMessageIsEmpty()
        {
            var user = new User("Felipe", "Quintana", "felipe@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);

            Assert.ThrowsException<ArgumentNullException>(() => new Notification(user, ""));
        }
    }
}