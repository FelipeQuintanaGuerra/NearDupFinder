using Domain;
using DTOs;
using Logging;

namespace LoggingTests;

[TestClass]
public class AuditLoggerTests
{
    [TestMethod]
    public void AuditLoggerTest_GetInitializedCorrectlyWithUserProvider()
    {
        UserProvider userProvider = new UserProvider(new LogUserDTO());
        AuditLogger auditLogger = new AuditLogger(userProvider);
        Assert.IsNotNull(auditLogger);
    }

    [TestMethod]
    public void AuditLoggerTest_GetLogs_EmptyLogReturnsEmptyStringList()
    {
        UserProvider userProvider = new UserProvider(new LogUserDTO());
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
        LogUserDTO userDTO = new LogUserDTO(){Name = "User Name",Role=UserRoles.Revisor};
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
        LogUserDTO userDTO = new LogUserDTO(){Name = "User Name",Role=UserRoles.Both};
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
        LogUserDTO userDTO = new LogUserDTO(){Name = "User Name",Role=UserRoles.Revisor};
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
        LogUserDTO userDTO = new LogUserDTO(){Name = "User Name",Role=UserRoles.Admin};
        UserProvider userProvider = new UserProvider(userDTO);
        AuditLogger auditLogger = new AuditLogger(userProvider);
        auditLogger.Log("OperationExample","EntityExample");
        List<string> logs = auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("Roles: Administrador del Sistema"));
    }
}