using Domain;
using DTOs;
using Logging;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Services;
using Utils;

namespace ServicesTests;

[TestClass]
public class UserServiceTests
{
    private SqlContext _context;
    private UserRepository _userRepository;
    private UserService _userService;
    private SessionRepository _sessionRepository;
    private User _user;
    private AuditLogger _auditLogger;
    private GetUserDTO _userDTO;
    private UserProvider _userProvider;
    private UserRoles _adminReviewer = UserRoles.Admin | UserRoles.Revisor;

    [TestInitialize]
    public void Initialize()
    {
        _userDTO = new GetUserDTO()
        {
            Name="UserName",
            IsAdmin = true,
            IsReviewer = true
        };
        
        var optionBuilder = new DbContextOptionsBuilder<SqlContext>(); 
        optionBuilder.UseInMemoryDatabase("TestDB");
        _context = new SqlContext(optionBuilder.Options);
        _userRepository = new UserRepository(_context);
        _sessionRepository = new SessionRepository();
        _sessionRepository.SetCurrentUser(_userDTO);
        _userProvider = new UserProvider(_sessionRepository);
        _auditLogger = new AuditLogger(_userProvider);
        _userService = new UserService(_userRepository, _sessionRepository,_auditLogger);

        _userRepository.Clear();
        _user = new User(
            "Felipe",
            "Quintana",
            "felipe@test.com",
            new DateTime(2000, 1, 1),
            "Password2.",
            UserRoles.Admin | UserRoles.Revisor | UserRoles.Operario
        );
        _userRepository.Add(_user);
    }

    [TestMethod]
    public void LoginShouldReturnUserDTO()
    {
        var dto = new LoginDTO
        {
            Mail = "felipe@test.com",
            Password = "Password2."
        };
        var result = _userService.Login(dto);
        Assert.IsNotNull(result);
        Assert.AreEqual(dto.Mail, result.Mail);
    }

    [TestMethod]
    public void LoginShouldSetCurrentUserCorrectly()
    {
        var dto = new LoginDTO
        {
            Mail = "felipe@test.com",
            Password = "Password2."
        };

        var result = _userService.Login(dto);
        var currentUser = _sessionRepository.GetCurrentSessionUser();

        Assert.IsNotNull(result);
        Assert.IsNotNull(currentUser);
        Assert.AreEqual(dto.Mail, result.Mail);
        Assert.AreEqual(result.Mail, currentUser.Mail);
        Assert.AreEqual(result.Name, currentUser.Name);
    }

    [TestMethod]
    public void LoginWithIncorrectEmailThrowsException()
    {
        var dto = new LoginDTO
        {
            Mail = "wrong@test.com",
            Password = "123456"
        };

        Assert.ThrowsException<ArgumentException>(() => _userService.Login(dto));
    }

    [TestMethod]
    public void LoginWithIncorrectPasswordThrowsException()
    {
        var dto = new LoginDTO
        {
            Mail = "felipe@test.com",
            Password = "Wrong1."
        };

        Assert.ThrowsException<ArgumentException>(() => _userService.Login(dto));
    }

    [TestMethod]
    public void GetUserByMailShouldReturnUserDTO()
    {

        var dto = _userService.GetUserByMail(_user.Mail);

        Assert.IsNotNull(dto);
        Assert.AreEqual(dto.Name, _user.Name);
        Assert.AreEqual(_user.IsAdmin, dto.IsAdmin);
        Assert.AreEqual(_user.IsReviewer, dto.IsReviewer);
        Assert.AreEqual(_user.IsOperator, dto.IsOperator);
    }

    [TestMethod]
    public void GetUserByMailThrowsExceptionIfNotFound()
    {
        String errorMail = "error@mail.com";
        Assert.ThrowsException<ArgumentNullException>(() => _userService.GetUserByMail(errorMail));
    }


    [TestMethod]
    public void GetAllUsersShouldReturnUserDTOList()
    {
        var userList = new List<GetUserDTO>
        {
            new GetUserDTO
            {
                Name = _user.Name,
                Surname = _user.Surname,
                Mail = _user.Mail,
                BirthDate = _user.BirthDate,
                IsAdmin = _user.IsAdmin,
            }
        };
        var result = _userService.GetAllUsers();

        Assert.IsNotNull(result);
        Assert.AreEqual(userList.Count, result.Count);
    }

    [TestMethod]
    public void UpdateUserWithValidDataUpdatesUser()
    {
        var dto = new UpdateUserDTO
        {
            Name = "FelipeN",
            Surname = "QuintanaN",
            Mail = "felipe@update.com",
            BirthDate = new DateTime(1999, 1, 1)
        };

        var updatedUser = _userService.UpdateUser(dto, _user.Mail);

        Assert.IsNotNull(updatedUser);
        Assert.AreEqual(dto.Name, updatedUser.Name);
        Assert.AreEqual(dto.Surname, updatedUser.Surname);
        Assert.AreEqual(dto.BirthDate, updatedUser.BirthDate);
        Assert.AreEqual(dto.Mail, updatedUser.Mail);
    }

    [TestMethod]
    public void UpdateUserWithNonExistentUserThrowsException()
    {
        var dto = new UpdateUserDTO
        {
            Name = "Felipe2",
            Surname = "Quintana2",
            Mail = "felipe@update.com",
            BirthDate = new DateTime(1999, 1, 1)
        };

        string wrongMail = "wrong@mail.com";
        Assert.ThrowsException<ArgumentNullException>(() => _userService.UpdateUser(dto, wrongMail));
    }

    [TestMethod]
    public void CreateUserWithValidDataAddsUserToRepository()
    {
        var dto = new CreateUserDTO
        {
            Name = "Antony",
            Surname = "Correa",
            Mail = "antony@mail.com",
            BirthDate = new DateTime(2000, 1, 1),
            Password = "Password1.",
            Role = _adminReviewer
        };

        _userService.CreateUser(dto);
        var users = _userRepository.GetAll();

        Assert.AreEqual(2, users.Count);
        var newUser = users.FirstOrDefault(u => u.Mail == dto.Mail);
        Assert.IsNotNull(newUser);
        Assert.AreEqual(dto.Name, newUser.Name);
        Assert.AreEqual(dto.Surname, newUser.Surname);
        Assert.AreEqual(dto.Mail, newUser.Mail);
        Assert.AreEqual(dto.BirthDate, newUser.BirthDate);
    }
    [TestMethod]
    public void CreateUserWithDuplicateEmailThrowsException()
    {
        var dto = new CreateUserDTO
        {
            Name = "Felipe",
            Surname = "Quintana",
            Mail = "felipe@test.com",
            BirthDate = new DateTime(2000, 1, 1),
            Password = "Password1.",
            Role = _adminReviewer
        };

        Assert.ThrowsException<ArgumentException>(() => _userService.CreateUser(dto));
    }

    
    [TestMethod]
    public void DeleteUserDeletesUserCorrectly()
    {
        var user2 = new User(
            "Antony",
            "Correa",
            "antony@test.com",
            new DateTime(2000, 1, 1),
            "Password2.",
            _adminReviewer
        );
        _userRepository.Add(user2);
        _userService.DeleteUser(_user.Mail);
        var allUsers = _userService.GetAllUsers();
        Assert.IsFalse(allUsers.Any(u => u.Mail == _user.Mail));
    }
    [TestMethod]
    public void ResetPasswordSetsDefaultPassword()
    {
        Assert.AreNotEqual(_user.Password, SystemConstants.SystemDefaultPassword);
        _userService.ResetPassword(_user.Mail);
        var hashPassword = User.HashPassword(SystemConstants.SystemDefaultPassword, _user.Salt);
        Assert.AreEqual(_user.Password, hashPassword);
    }
    [TestMethod]
    public void ChangePasswordUpdatesPasswordCorrectly()
    {
        var newPassword = "NewPassword1.";
        var oldPassword = "Password2.";
        _userService.ChangePassword(oldPassword, newPassword, _user.Mail);
        Assert.IsTrue(_user.VerifyPassword(newPassword));
    }

    [TestMethod]
    public void ChangePasswordThrowsExceptionWhenNewPasswordIsOldPassword()
    {
        var newPassword = _user.Password;
        Assert.ThrowsException<ArgumentException>(() => _userService.ChangePassword(_user.Password, newPassword, _user.Mail));
    }
    [TestMethod]
    public void ChangePasswordThrowsExceptionWhenPasswordIsWrong()
    {
        var newPassword = "NewPassword1.";
        Assert.ThrowsException<ArgumentException>(() => _userService.ChangePassword("x", newPassword, _user.Mail));
    }
    
    [TestMethod]
    public void ChangePasswordhrowsExceptionWhenPasswordNotValid()
    {
        var newPassword = "newPassword";
        Assert.ThrowsException<ArgumentException>(() => _userService.ChangePassword(_user.Password, newPassword, _user.Mail));
    }
    
    [TestMethod]
    public void ChangePasswordThrowsExceptionWhenMailIsWrong()
    {
        var newPassword = "newPassword";
        Assert.ThrowsException<ArgumentNullException>(() => _userService.ChangePassword(_user.Password, newPassword, "wrong@gmail.com"));
    }
    
    [TestMethod]
    public void LogoutShouldClearUserSession()
    {
        var loginDto = new LoginDTO
        {
            Mail = "felipe@test.com",
            Password = "Password2."
        };
        _userService.Login(loginDto);

        var currentUser = _sessionRepository.GetCurrentSessionUser();
        Assert.AreEqual(currentUser.Mail, "felipe@test.com");
        _userService.Logout();
        Assert.IsNull(_sessionRepository.GetCurrentSessionUser());
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void UserService_NullUserRepositoryThrowsException()
    {
        _userService = new UserService(null,_sessionRepository,_auditLogger);
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void UserService_NullSessionRepositoryThrowsException()
    {
        _userService = new UserService(_userRepository,null,_auditLogger);
    }
    
    [ExpectedException(typeof(ArgumentNullException))]
    [TestMethod]
    public void UserService_NullAuditLoggerThrowsException()
    {
        _userService = new UserService(_userRepository,_sessionRepository,null);
    }
    
    [TestMethod]
    public void UserService_CreateUser_LogsCorrectly()
    {
        CreateUserDTO _createUserDTO = new CreateUserDTO()
        {
            Name = "UserName",
            Mail = "UserMail@a.com",
            Surname = "UserSurName",
            Role = _adminReviewer,
            BirthDate = new DateTime(2005,4,9),
            Password = "Password2.",
        };
        _userService.CreateUser(_createUserDTO);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(1,logs.Count);
        Assert.IsTrue(logs[0].Contains("Alta de usuario"));
        Assert.IsTrue(logs[0].Contains(_createUserDTO.Name));
        Assert.IsTrue(logs[0].Contains(_createUserDTO.Surname));
        Assert.IsTrue(logs[0].Contains(_createUserDTO.Mail));
        Assert.IsTrue(logs[0].Contains("Administrador del Sistema, Revisor de Catálogo"));
    }
    
    [TestMethod]
    public void UserService_UpdateUser_LogsCorrectly()
    {
        UpdateUserDTO _userUpdate = new UpdateUserDTO()
        {
            Name = "UserName",
            Mail = "UserMail@a.com",
            Surname = "UserSurName",
            BirthDate = new DateTime(2005,4,9),
        };
        _userService.UpdateUser(_userUpdate,_user.Mail);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(1,logs.Count);
        Assert.IsTrue(logs[0].Contains("Actualizacion de usuario"));
        Assert.IsTrue(logs[0].Contains(_userUpdate.Name));
        Assert.IsTrue(logs[0].Contains(_userUpdate.Surname));
        Assert.IsTrue(logs[0].Contains(_userUpdate.Mail));
        Assert.IsTrue(logs[0].Contains("09/04/2005"));
    }
    
    [TestMethod]
    public void UserService_DeleteUser_LogsCorrectly()
    {
        User _newUser = new User("Name","Surname","mail@m.com",DateTime.Now,"Password1.",_adminReviewer);
        _userRepository.Add(_newUser);
        _userService.DeleteUser(_newUser.Mail);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(1,logs.Count);
        Assert.IsTrue(logs[0].Contains("Eliminacion de usuario"));
        Assert.IsTrue(logs[0].Contains(_newUser.Mail));
    }
    
    [TestMethod]
    public void UserService_ResetPassword_LogsCorrectly()
    {
        _userService.ResetPassword(_user.Mail);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(1,logs.Count);
        Assert.IsTrue(logs[0].Contains("Reinicio de contraseña de usuario"));
        Assert.IsTrue(logs[0].Contains(_user.Mail));
    }
    
    [TestMethod]
    public void UserService_ChangePassword_LogsCorrectly()
    {
        _userService.ChangePassword("Password2.","Password3.",_user.Mail);

        var logs = _auditLogger.GetLogs();
        Assert.AreEqual(1,logs.Count);
        Assert.IsTrue(logs[0].Contains("Cambio de contraseña de usuario"));
        Assert.IsTrue(logs[0].Contains(_user.Mail));
    }
    
    [TestMethod]
    public void LoginShouldSetCurrentUserRolesCorrectly()
    {
        var dto = new LoginDTO
        {
            Mail = "felipe@test.com",
            Password = "Password2.",
        };

        _userService.Login(dto);
        var currentUser = _sessionRepository.GetCurrentSessionUser();

        Assert.IsNotNull(currentUser);
        Assert.AreEqual(_user.IsAdmin,currentUser.IsAdmin);
        Assert.AreEqual(_user.IsReviewer,currentUser.IsReviewer);
        Assert.AreEqual(_user.IsOperator,currentUser.IsOperator);
    }
    
    [TestMethod]
    public void GetAllUsersShouldReturnUserRolesCorrectly()
    {
        var userList = new List<GetUserDTO>
        {
            new GetUserDTO
            {
                Name = _user.Name,
                Surname = _user.Surname,
                Mail = _user.Mail,
                BirthDate = _user.BirthDate,
                IsAdmin = _user.IsAdmin,
                IsReviewer = _user.IsReviewer,
                IsOperator = _user.IsOperator
            }
        };
        var result = _userService.GetAllUsers();

        Assert.IsNotNull(result);
        Assert.AreEqual(userList.Count, result.Count);
        Assert.AreEqual(result[0].IsAdmin,_user.IsAdmin);
        Assert.AreEqual(result[0].IsReviewer,_user.IsReviewer);
        Assert.AreEqual(result[0].IsOperator,_user.IsOperator);
    }
}