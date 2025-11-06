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
    
    [TestMethod]
    public void UserProvider_StoresUserCorrectly()
    {
        Assert.IsNotNull(_userProvider);
        Assert.AreEqual(_userProvider.GetUser().Name, _user.Name);
    }
    
    [TestMethod]
    public void UserProvider_GetUser_SetCurrentUserChangesUserCorrectly()
    {
        GetUserDTO _newUser = new GetUserDTO();
        _newUser.Name = "New user name";
        _newUser.IsReviewer = false;
        _newUser.IsAdmin = true;
        _sessionRepository.SetCurrentUser(_newUser);
        Assert.AreEqual(_userProvider.GetUser().Name, _newUser.Name);
    }
    
    [TestMethod]
    public void UserProvider_GetUser_SessionServiceWithoutUserReturnsEmptyUser()
    {
        _sessionRepository = new SessionRepository();
        _userProvider = new UserProvider(_sessionRepository);
        Assert.AreEqual(_userProvider.GetUser().Name, "Usuario no logueado");
    }
    
    [TestMethod]
    public void UserProvider_GetUser_OperatorOnlyReturnsOperatorRole()
    {
        _user.IsAdmin = false;
        _user.IsReviewer = false;
        _user.IsOperator = true;
        _sessionRepository.SetCurrentUser(_user);
        _userProvider = new UserProvider(_sessionRepository);

        LogUserDTO result = _userProvider.GetUser();

        Assert.AreEqual(UserRoles.Operario, result.Role);
    }

}