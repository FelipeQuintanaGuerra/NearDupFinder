using Domain;
using DTOs;
using Logging;
using Repositories;

namespace LoggingTests;

[TestClass]
public class AuditLoggerTests
{
    private AuditLogger _auditLogger;
    SessionRepository _sessionRepository;
    GetUserDTO _userDTO;
    UserProvider _userProvider;
    
    [TestInitialize]
    public void OnInitialize()
    {
        _userDTO = new GetUserDTO(){Name = "User Name",IsReviewer = true,IsAdmin = true};
        _sessionRepository = new SessionRepository();
        _sessionRepository.SetCurrentUser(_userDTO);
        _userProvider = new UserProvider(_sessionRepository);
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
        _auditLogger.Log("OperationExample","DetailExample");
        List<string> logs = _auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("OperationExample") && logs[0].Contains("DetailExample"));
    }
    
    [TestMethod]
    public void AuditLoggerTest_Log_GenerateLogInCorrectFormat()
    {
        _userDTO.IsAdmin = true;
        _userDTO.IsReviewer = true;
        _auditLogger.Log("OperationExample","DetailExample");
        List<string> logs = _auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("Usuario: User Name") && logs[0].Contains("Roles: Administrador del Sistema y Revisor de Catálogo"));
        Assert.IsTrue(logs[0].Contains("Operacion: OperationExample") && logs[0].Contains("DetailExample"));
        DateTime actualDate = DateTime.UtcNow;
        Assert.IsTrue(logs[0].Contains(actualDate.Day.ToString()) && logs[0].Contains(actualDate.Month.ToString()) && logs[0].Contains(actualDate.Year.ToString()));
    }
    
    [TestMethod]
    public void AuditLoggerTest_Log_IsReviewerLogsCorrectRole()
    {
        _userDTO.IsAdmin = false;
        _userDTO.IsReviewer = true;
        _userDTO.IsOperator = false;
        _auditLogger.Log("OperationExample","DetailExample");
        List<string> logs = _auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("Roles: Revisor de Catálogo"));
    }
    
    [TestMethod]
    public void AuditLoggerTest_Log_IsAdminLogsCorrectRole()
    {
        _userDTO.IsAdmin = true;
        _userDTO.IsReviewer = false;
        _userDTO.IsOperator = false;
        _auditLogger.Log("OperationExample","DetailExample");
        List<string> logs = _auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("Roles: Administrador del Sistema"));
    }
    
    [TestMethod]
    public void AuditLoggerTest_Log_IsOperatorLogsCorrectRole()
    {
        _userDTO.IsAdmin = false;
        _userDTO.IsReviewer = false;
        _userDTO.IsOperator = true;
        _auditLogger.Log("OperationExample","DetailExample");
        List<string> logs = _auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("Roles: Operario"));
    }
    
    [TestMethod]
    public void AuditLoggerTest_Log_AllRolesLogsCorrectly()
    {
        _userDTO.IsAdmin = true;
        _userDTO.IsReviewer = true;
        _userDTO.IsOperator = true;
        _auditLogger.Log("OperationExample","DetailExample");
        List<string> logs = _auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("Roles: Administrador del Sistema, Revisor de Catálogo y Operario"));
    }
    
    [TestMethod]
    public void AuditLoggerTest_Log_AdminAndOperatorLogsRolesCorrectly()
    {
        _userDTO.IsAdmin = true;
        _userDTO.IsReviewer = false;
        _userDTO.IsOperator = true;
        _auditLogger.Log("OperationExample","DetailExample");
        List<string> logs = _auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("Roles: Administrador del Sistema y Operario"));
    }
    
    [TestMethod]
    public void AuditLoggerTest_Log_ReviewerAndOperatorLogsRolesCorrectly()
    {
        _userDTO.IsAdmin = false;
        _userDTO.IsReviewer = true;
        _userDTO.IsOperator = true;
        _auditLogger.Log("OperationExample","DetailExample");
        List<string> logs = _auditLogger.GetLogs();
        Assert.AreEqual(logs.Count, 1);
        Assert.IsTrue(logs[0].Contains("Roles: Revisor de Catálogo y Operario"));
    }
}