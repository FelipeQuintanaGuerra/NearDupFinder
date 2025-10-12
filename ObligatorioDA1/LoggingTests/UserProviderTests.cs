using Domain;
using DTOs;
using Logging;

namespace LoggingTests;


[TestClass]
public class UserProviderTests
{
    [TestMethod]
    public void UserProvider_WithValidUserDTOGetsInitializedCorrectly()
    {
        GetUserDTO user = new GetUserDTO();
        user.Name = "User name";
        user.IsAdmin = true;
        user.IsReviewer = false;
        UserProvider userProvider = new UserProvider(user);
        Assert.IsNotNull(userProvider);
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void UserProvider_NullUserDTOThrowsException()
    {
        UserProvider userProvider = new UserProvider(null);
    }
    
    [TestMethod]
    public void UserProvider_StoresUserCorrectly()
    {
        GetUserDTO user = new GetUserDTO();
        user.Name = "User name";
        user.IsAdmin = true;
        user.IsReviewer = false;
        UserProvider userProvider = new UserProvider(user);
        Assert.IsNotNull(userProvider);
        Assert.AreEqual(userProvider.GetUser().Name, user.Name);
    }
}