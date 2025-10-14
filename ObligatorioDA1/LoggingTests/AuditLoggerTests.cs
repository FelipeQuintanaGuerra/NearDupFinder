using Domain;
using DTOs;
using Logging;

namespace LoggingTests;

[TestClass]
public class AuditLoggerTests
{
    private UserProvider _userProvider;
    private AuditLogger _auditLogger;
    private LogUserDTO _userDTO;
    
    [TestInitialize]
    public void OnInitialize()
    {
        
        _userDTO = new LogUserDTO(){Name = "User Name",Role=UserRoles.Revisor};
        _userProvider = new UserProvider(_userDTO);
        _auditLogger = new AuditLogger(_userProvider);
    }

    [TestMethod]
    public void AuditLoggerTest_GetInitializedCorrectlyWithUserProvider()
    {
        Assert.IsNotNull(_auditLogger);
    }

    [TestMethod]
    public void AuditLoggerTest_GetLogs_EmptyLogReturnsEmptyStringList()
    {
        List<string> emptyList = new List<string>();
        CollectionAssert.AreEqual(_auditLogger.GetLogs(),emptyList);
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
        _auditLogger.Log("OperationExample","EntityExample");
        List<string> logs = _auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("OperationExample") && logs[0].Contains("EntityExample"));
    }
    
    [TestMethod]
    public void AuditLoggerTest_Log_GenerateLogInCorrectFormat()
    {
        _userDTO.Role = UserRoles.Both;
        _auditLogger.Log("OperationExample","EntityExample");
        List<string> logs = _auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("Usuario: User Name") && logs[0].Contains("Roles: Administrador del Sistema y Revisor de Catálogo"));
        Assert.IsTrue(logs[0].Contains("Operacion: OperationExample") && logs[0].Contains("EntityExample"));
        DateTime actualDate = DateTime.UtcNow;
        Assert.IsTrue(logs[0].Contains(actualDate.Day.ToString()) && logs[0].Contains(actualDate.Month.ToString()) && logs[0].Contains(actualDate.Year.ToString()));
    }
    
    [TestMethod]
    public void AuditLoggerTest_Log_IsReviewerLogsCorrectRole()
    {
        _userDTO.Role = UserRoles.Revisor;
        _auditLogger.Log("OperationExample","EntityExample");
        List<string> logs = _auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("Roles: Revisor de Catálogo"));
    }
    
    [TestMethod]
    public void AuditLoggerTest_Log_IsAdminLogsCorrectRole()
    {
        _userDTO.Role = UserRoles.Admin;
        _auditLogger.Log("OperationExample","EntityExample");
        List<string> logs = _auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("Roles: Administrador del Sistema"));
    }
}