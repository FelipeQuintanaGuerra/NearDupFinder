using DTOs;
using Logging;

namespace LoggingTests;

[TestClass]
public class AuditLoggerTests
{
    [TestMethod]
    public void AuditLoggerTest_GetInitializedCorrectlyWithUserProvider()
    {
        UserProvider userProvider = new UserProvider(new GetUserDTO());
        AuditLogger auditLogger = new AuditLogger(userProvider);
        Assert.IsNotNull(auditLogger);
    }

    [TestMethod]
    public void AuditLoggerTest_GetLogs_EmptyLogReturnsEmptyStringList()
    {
        UserProvider userProvider = new UserProvider(new GetUserDTO());
        AuditLogger auditLogger = new AuditLogger(userProvider);
        List<string> emptyList = new List<string>();
        CollectionAssert.AreEqual(auditLogger.GetLogs(),emptyList);
    }
}