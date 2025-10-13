using Domain;
using DTOs;
using Logging;

namespace LoggingTests;

[TestClass]
public class UserProviderTests
{
    LogUserDTO user;
    UserProvider userProvider;
    
    [TestInitialize]
    public void OnInitialize()
    {
        user = new LogUserDTO();
        user.Name = "User name";
        user.Role = UserRoles.Admin;
        userProvider = new UserProvider(user);
    }

    [TestMethod]
    public void UserProvider_WithValidUserDTOGetsInitializedCorrectly()
    {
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
        Assert.IsNotNull(userProvider);
        Assert.AreEqual(userProvider.GetUser().Name, user.Name);
    }
}