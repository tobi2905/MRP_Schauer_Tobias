using NSubstitute;
using NUnit.Framework;
using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Data;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Tests;

[TestFixture]
public class UserLogicTests
{
    private IUserRepository _userRepository = null!;
    private UserLogic _userLogic = null!;

    [SetUp]
    public void SetUp()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _userLogic = new UserLogic(_userRepository);
    }

    // Username must be unique
    [Test]
    public void Register_UsernameTaken_Returns409AndNeverCreatesUser()
    {
        // arrange
        _userRepository.UsernameExists("alice").Returns(true);

        // act
        UserDTOOutbound result = _userLogic.Register(new UserDTOInbound { Username = "alice", Password = "password123" });

        // assert
        Assert.That(result.Status, Is.EqualTo(409));
        _userRepository.Received(0).CreateUser(Arg.Any<User>());
    }

    // Password needs at least 8 characters
    [Test]
    public void Register_PasswordTooShort_Returns400AndNeverCreatesUser()
    {
        // act
        UserDTOOutbound result = _userLogic.Register(new UserDTOInbound { Username = "dave", Password = "short" });

        // assert
        Assert.That(result.Status, Is.EqualTo(400));
        _userRepository.Received(0).CreateUser(Arg.Any<User>());
    }

    // The password is stored as a hash, never as plain text
    [Test]
    public void Register_ValidData_StoresHashedPassword()
    {
        // act
        UserDTOOutbound result = _userLogic.Register(new UserDTOInbound { Username = "dave", Password = "password123" });

        // assert
        Assert.That(result.Success, Is.True);
        _userRepository.Received(1).CreateUser(Arg.Is<User>(u =>
            u.Username == "dave" &&
            u.PasswordHash != "password123" &&
            PasswordHasher.Verify("password123", u.PasswordHash)));
    }
}