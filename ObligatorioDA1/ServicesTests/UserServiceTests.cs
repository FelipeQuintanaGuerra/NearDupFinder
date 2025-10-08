using Domain;
using DTOs;
using Repositories;
using Services;
using Utils;

namespace ServicesTests;

[TestClass]
public class UserServiceTests
{
    private UserRepository _userRepository;
    private UserService _userService;
    private User _user;

    [TestInitialize]
    public void Initialize()
    {
        _userRepository = new UserRepository();
        _userService = new UserService(_userRepository);

        _userRepository.Clear();
        _user = new User(
            "Felipe",
            "Quintana",
            "felipe@test.com",
            new DateTime(2000, 1, 1),
            "Password2.",
            0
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

        var dto = _userService.GetUserByMail(_user._mail);

        Assert.IsNotNull(dto);
        Assert.AreEqual(dto.Name, _user._name);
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
                Name = _user._name,
                Surname = _user._surname,
                Mail = _user._mail,
                BirthDate = _user._birthDate,
                IsAdmin = _user._isAdmin,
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
            Name = "Felipe2",
            Surname = "Quintana2",
            Mail = "felipe@update.com",
            BirthDate = new DateTime(1999, 1, 1)
        };

        var updatedUser = _userService.UpdateUser(dto, _user._mail);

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
            Role = 2
        };

        _userService.CreateUser(dto);
        var users = _userRepository.GetAll();

        Assert.AreEqual(2, users.Count);
        var newUser = users.FirstOrDefault(u => u._mail == dto.Mail);
        Assert.IsNotNull(newUser);
        Assert.AreEqual(dto.Name, newUser._name);
        Assert.AreEqual(dto.Surname, newUser._surname);
        Assert.AreEqual(dto.Mail, newUser._mail);
        Assert.AreEqual(dto.BirthDate, newUser._birthDate);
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
            Role = 2
        };

        Assert.ThrowsException<ArgumentException>(() => _userService.CreateUser(dto));
    }

    
    [TestMethod]
    public void DeleteUserDeletesUserCorrectly()
    {
        _userService.DeleteUser(_user._mail);
        var allUsers = _userService.GetAllUsers();
        Assert.IsFalse(allUsers.Any(u => u.Mail == _user._mail));
    }
    [TestMethod]
    public void ResetPasswordSetsDefaultPassword()
    {
        Assert.AreNotEqual(_user._password, SystemConstants.SystemDefaultPassword);
        _userService.ResetPassword(_user._mail);
        Assert.AreEqual(_user._password, SystemConstants.SystemDefaultPassword);
    }
    [TestMethod]
    public void ChangePasswordUpdatesPasswordCorrectly()
    {
        var newPassword = "NewPassword1.";
        _userService.ChangePassword(_user._password, newPassword, _user._mail);
        Assert.AreEqual(_user._password, newPassword);
    }
    [TestMethod]
    public void ChangePasswordThrowsExceptionWhenNewPasswordIsOldPassword()
    {
        var newPassword = _user._password;
        Assert.ThrowsException<ArgumentException>(() => _userService.ChangePassword(_user._password, newPassword, _user._mail));
    }
    [TestMethod]
    public void ChangePasswordThrowsExceptionWhenPasswordIsWrong()
    {
        var newPassword = "NewPassword1.";
        Assert.ThrowsException<ArgumentException>(() => _userService.ChangePassword("x", newPassword, _user._mail));
    }
    
    [TestMethod]
    public void ChangePasswordhrowsExceptionWhenPasswordNotValid()
    {
        var newPassword = "newPassword";
        Assert.ThrowsException<ArgumentException>(() => _userService.ChangePassword(_user._password, newPassword, _user._mail));
    }
    
    [TestMethod]
    public void ChangePasswordThrowsExceptionWhenMailIsWrong()
    {
        var newPassword = "newPassword";
        Assert.ThrowsException<ArgumentNullException>(() => _userService.ChangePassword(_user._password, newPassword, "wrong@gmail.com"));
    }
}