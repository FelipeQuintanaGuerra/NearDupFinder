using Domain;

namespace DomainTests;

[TestClass]
public class UserTests
{
    [TestMethod]
    public void CreateUser_WithValidName_ShouldStoreName()
    {
        var user = new User("Felipe");
        Assert.AreEqual("Felipe", user.Name);
    }

    
    [TestMethod]
    public void NotAnEmptyName()
    {
        Assert.ThrowsException<ArgumentException>(() => new User(""));
    }
    
    [TestMethod]
    public void CreateUser_WithNumbersInName_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new User("Felipe123"));
    }

    
}