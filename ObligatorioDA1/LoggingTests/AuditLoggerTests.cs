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
    
    [TestMethod]
    public void AuditLoggerTest_Log_GenerateLogInCorrectFormat()
    {
        GetUserDTO userDTO = new GetUserDTO(){Name = "User Name",IsReviewer = true,IsAdmin = true};
        UserProvider userProvider = new UserProvider(userDTO);
        AuditLogger auditLogger = new AuditLogger(userProvider);
        auditLogger.Log("OperationExample","EntityExample");
        List<string> logs = auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("Usuario: User Name") && logs[0].Contains("Roles: Administrador del Sistema y Revisor de Catálogo"));
        Assert.IsTrue(logs[0].Contains("Operacion: OperationExample") && logs[0].Contains("EntityExample"));
        DateTime actualDate = DateTime.UtcNow;
        Assert.IsTrue(logs[0].Contains(actualDate.Day.ToString()) && logs[0].Contains(actualDate.Month.ToString()) && logs[0].Contains(actualDate.Year.ToString()));
    }
    
    [TestMethod]
    public void AuditLoggerTest_Log_IsReviewerLogsCorrectRole()
    {
        GetUserDTO userDTO = new GetUserDTO(){Name = "User Name",IsReviewer = true};
        UserProvider userProvider = new UserProvider(userDTO);
        AuditLogger auditLogger = new AuditLogger(userProvider);
        auditLogger.Log("OperationExample","EntityExample");
        List<string> logs = auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("Roles: Revisor de Catálogo"));
    }
    
    [TestMethod]
    public void AuditLoggerTest_Log_IsAdminLogsCorrectRole()
    {
        GetUserDTO userDTO = new GetUserDTO(){Name = "User Name",IsAdmin = true};
        UserProvider userProvider = new UserProvider(userDTO);
        AuditLogger auditLogger = new AuditLogger(userProvider);
        auditLogger.Log("OperationExample","EntityExample");
        List<string> logs = auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("Roles: Administrador del Sistema"));
    }
}