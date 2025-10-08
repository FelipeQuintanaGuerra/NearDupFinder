using Domain;
using DTOs;
using Repositories;

namespace RepositoriesTests;

[TestClass]
public class SessionRepositoryTests
{
    private SessionRepository _sessionRepository;
    private User user1;
    private GetUserDTO userDto;

    [TestInitialize]
    public void Initializer()
    {
        _sessionRepository = new SessionRepository();
    }

    [TestMethod]
    public void CurrentUserIsInitializedAsNull()
    {
        Assert.IsNull(_sessionRepository.GetCurrentSessionUser());
    }
    
    [TestMethod]
    public void SetCurrentUserSetsUserCorrectly()
    {
        var user = new GetUserDTO
        {
            Mail = "test@test.com",
        };

        _sessionRepository.SetCurrentUser(user);

        var result = _sessionRepository.GetCurrentSessionUser();
        Assert.IsNotNull(result);
        Assert.AreEqual(user.Mail, result!.Mail);
    }

    
    [TestMethod]
    public void GetCurrentSessionUserReturnsSetUser()
    {
        var user = new User("Nombre", "Apellido", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
        var userDto = new GetUserDTO
        {
            Name = user._name,
            Surname = user._surname,
            Mail = user._mail,
            BirthDate = user._birthDate,
            Password = user._password,
            IsAdmin = user._isAdmin
        };
        _sessionRepository.SetCurrentUser(userDto);
        var result = _sessionRepository.GetCurrentSessionUser();

        Assert.IsNotNull(result);
        Assert.AreEqual("mail@mail.com", result!.Mail);
        Assert.AreEqual("Nombre", result.Name);
    }
    
    [TestMethod]
    public void ClearCurrentUserSetsUserToNull()
    {
        var user1 = new User("Nombre", "Apellido", "mail@mail.com", new DateTime(2000, 1, 1), "Password1.", 0);
        var userDto = new GetUserDTO
        {
            Name = user1._name,
            Surname = user1._surname,
            Mail = user1._mail,
            BirthDate = user1._birthDate,
            Password = user1._password,
            IsAdmin = user1._isAdmin
        };
        _sessionRepository.SetCurrentUser(userDto);

        _sessionRepository.ClearCurrentUser();

        Assert.IsNull(_sessionRepository.GetCurrentSessionUser());
    }
}