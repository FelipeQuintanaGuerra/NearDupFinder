using Domain;
using Microsoft.EntityFrameworkCore;
using Repositories;

namespace RepositoriesTests;


[TestClass]
public class UserRepositoryTests
{
    private UserRepository _userRepository;
    private SqlContext _context;
    private User user1;
    private User user2;

    [TestInitialize]
    public void Initializer()
    {
        var optionBuilder = new DbContextOptionsBuilder<SqlContext>();
        optionBuilder.UseInMemoryDatabase("TestDB");
        _context = new SqlContext(optionBuilder.Options);
        _userRepository = new UserRepository(_context);
        _userRepository.Clear();
        user1 = new User("Felipe", "Quintana", "felipe@gmail.com", new DateTime(2000, 1, 1), "Password1!", 0);
        user2 = new User("Antony",  "Correa", "antony@gmail.com",new DateTime(2000, 1, 1), "Password1.", 0);
    }

    [TestMethod]
    public void UserRepositoryInitializesWithDefaultAdminUser()
    {
        _userRepository = new UserRepository(_context);
        var allUsers = _userRepository.GetAll();
        Assert.AreEqual(1, allUsers.Count);
        Assert.AreEqual("Admin", allUsers[0].Name);
        Assert.IsTrue(allUsers[0].IsAdmin);
        Assert.IsTrue(allUsers[0].IsReviewer);
        Assert.IsTrue(allUsers[0].IsOperator);
    }
    [TestMethod]
    public void GetAllShouldReturnAllUsers()
    {
        _userRepository = new UserRepository(_context);
        _userRepository.Add(user1);
        _userRepository.Add(user2);
        var allUsers = _userRepository.GetAll();
        Assert.AreEqual(3, allUsers.Count);
    }
    
    [TestMethod]
    public void ClearShouldClearAllUsers()
    {
        _userRepository = new UserRepository(_context);
        _userRepository.Add(user1);
        _userRepository.Clear();
        Assert.AreEqual(_userRepository.GetAll().Count, 0);
    }
    
    [TestMethod]
    public void AddShouldStoreTheUser()
    {
        _userRepository = new UserRepository(_context);
        _userRepository.Add(user1);
        var allUsers = _userRepository.GetAll();
        Assert.IsTrue(allUsers.Contains(user1));
    }
    
    [TestMethod]
    public void GetUserByEmailShouldReturnUserWhenUserExists()
    {
        _userRepository = new UserRepository(_context);
        _userRepository.Add(user1);
        var result = _userRepository.GetUserByMail(user1.Mail);
        Assert.AreEqual(result?.Mail, user1.Mail);
    }
    
    [TestMethod]
    public void GetUserByEmailShouldReturnNullWhenUserDoesNotExist()
    {
        _userRepository = new UserRepository(_context);
        var result = _userRepository.GetUserByMail("nope@email.com");

        Assert.IsNull(result);
    }
    
    [TestMethod] 
    public void AddShouldThrowArgumentExceptionWhenUserAlreadyExists()
    {
        _userRepository = new UserRepository(_context);
        _userRepository.Add(user2);
        Assert.ThrowsException<ArgumentException>(() => _userRepository.Add(user2));
    }
    
    [TestMethod]
    public void DeleteUserByMailDeletesUserCorrectly()
    {
        _userRepository = new UserRepository(_context);
        _userRepository.Add(user1);
        _userRepository.DeleteUserByMail("felipe@gmail.com");
        Assert.IsFalse(_userRepository.GetAll().Contains(user1));
    }

    [TestMethod]
    public void DeletUserThrowsExceptionIfUserIsTheOnlyAdmin()
    {
        _userRepository = new UserRepository(_context);
        Assert.ThrowsException<InvalidOperationException>(() => _userRepository.DeleteUserByMail("admin@mail.com"));
    }
    [TestMethod]
    public void DeleteUserByMail_ThrowsKeyNotFound_WhenUserDoesNotExist()
    {
        _userRepository = new UserRepository(_context);

        Assert.ThrowsException<KeyNotFoundException>(() => 
            _userRepository.DeleteUserByMail("no_existe@mail.com")
        );
    }
}