using Domain;
using DTOs;
using Logging;
using Repositories;

namespace LoggingTests;

[TestClass]
public class UserProviderTests
{
    SessionRepository _sessionRepository;
    GetUserDTO _user;
    UserProvider _userProvider;
    
    [TestInitialize]
    public void OnInitialize()
    {
        _user = new GetUserDTO();
        _user.Name = "User name";
        _user.IsReviewer = true;
        _user.IsAdmin = true;
        _sessionRepository = new SessionRepository();
        _sessionRepository.SetCurrentUser(_user);
        _userProvider = new UserProvider(_sessionRepository);
    }

    [TestMethod]
    public void UserProvider_GetsInitializedCorrectly()
    {
        Assert.IsNotNull(_userProvider);
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void UserProvider_NullSessionRepositoryThrowsException()
    {
        UserProvider userProvider = new UserProvider(null);
    }
    
    /*[TestMethod]
    public void UserProvider_StoresUserCorrectly()
    {
        Assert.IsNotNull(_userProvider);
        Assert.AreEqual(_userProvider.GetUser().Name, _user.Name);
    }*/
}