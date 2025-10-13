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
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void AuditLoggerTest_NullUserProviderThrowsException()
    {
        AuditLogger auditLogger = new AuditLogger(null);
    }
    
    [TestMethod]
    public void AuditLoggerTest_Log_GenerateLogCorrectly()
    {
        GetUserDTO userDTO = new GetUserDTO(){Name = "User Name",IsReviewer = true};
        UserProvider userProvider = new UserProvider(userDTO);
        AuditLogger auditLogger = new AuditLogger(userProvider);
        auditLogger.Log("OperationExample","EntityExample");
        List<string> logs = auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("OperationExample") && logs[0].Contains("EntityExample"));
    }
}