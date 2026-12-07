using MRP_Schauer.Data;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.BusinessLogic;

internal sealed class UserLogic
{
    private readonly IUserRepository _userAccess;

    public UserLogic(IUserRepository userRepository)
    {
        _userAccess = userRepository;
    }

    public UserDTOOutbound Register(UserDTOInbound credentials)
    {
        if (!CredentialRules.IsValidUsername(credentials.Username) ||
            !CredentialRules.IsValidPassword(credentials.Password))
        {
            return Failed(400, "Username must be 3-50 characters, password at least 8 characters");
        }

        if (_userAccess.UsernameExists(credentials.Username))
        {
            return Failed(409, "Username already taken");
        }

        User user = new User();
        user.Username = credentials.Username;
        user.PasswordHash = PasswordHasher.Hash(credentials.Password);

        Guid newId = _userAccess.CreateUser(user);

        return new UserDTOOutbound(newId, user.Username);
    }

    public UserDTOOutbound GetUserById(Guid userId)
    {
        User? user = _userAccess.FetchUserById(userId);

        if (user == null)
        {
            return Failed(404, "User not found");
        }

        return new UserDTOOutbound(user.UserId, user.Username);
    }

    public List<UserDTOOutbound> GetAllUsers()
    {
        IReadOnlyList<User> fetchedList = _userAccess.GetAllUsers();
        List<UserDTOOutbound> convertedList = new List<UserDTOOutbound>();

        foreach (User user in fetchedList)
        {
            convertedList.Add(new UserDTOOutbound(user.UserId, user.Username));
        }

        return convertedList;
    }

    public UserDTOOutbound ChangeUsername(Guid requestingUserId, string newUsername)
    {
        if (!CredentialRules.IsValidUsername(newUsername))
        {
            return Failed(400, "Username must be 3-50 characters");
        }

        User? user = _userAccess.FetchUserById(requestingUserId);
        if (user == null)
        {
            return Failed(404, "User not found");
        }

        if (_userAccess.UsernameExists(newUsername))
        {
            return Failed(409, "Username already taken");
        }

        user.Username = newUsername;
        _userAccess.UpdateUser(user);

        return new UserDTOOutbound(user.UserId, user.Username);
    }

    public bool DeleteUser(Guid userId, Guid requestingUserId)
    {
        if (userId != requestingUserId)
        {
            return false;
        }

        return _userAccess.DeleteUser(userId);
    }

    private UserDTOOutbound Failed(int status, string message)
    {
        UserDTOOutbound failed = new UserDTOOutbound();
        failed.Success = false;
        failed.Status = status;
        failed.Message = message;
        return failed;
    }
}