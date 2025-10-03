using Domain;
using DTOs;
using Repositories;

namespace RepositoriesTests;

[TestClass]
public class SessionRepositoryTests
{
    private SessionRepository _sessionRepository;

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

}