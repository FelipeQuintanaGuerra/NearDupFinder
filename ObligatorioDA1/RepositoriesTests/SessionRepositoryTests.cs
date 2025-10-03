using Domain;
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
}