using MRP_Schauer.Data;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.BusinessLogic;

internal sealed class AuthService
{
    private readonly IUserRepository _userAccess;
    private readonly TokenService _tokenService;

    public AuthService(IUserRepository userRepository, TokenService tokenService)
    {
        _userAccess = userRepository;
        _tokenService = tokenService;
    }

    public string? Login(UserDTOInbound credentials)
    {
        if (string.IsNullOrWhiteSpace(credentials.Username) || string.IsNullOrEmpty(credentials.Password))
        {
            return null;
        }

        User? user = _userAccess.FetchUserByUsername(credentials.Username);

        if (user == null || !PasswordHasher.Verify(credentials.Password, user.PasswordHash))
        {
            return null;
        }

        return _tokenService.IssueToken(user.UserId);
    }

    public Guid? Authenticate(string? tokenValue)
    {
        if (string.IsNullOrEmpty(tokenValue))
        {
            return null;
        }

        return _tokenService.ResolveUserId(tokenValue);
    }

    public bool Logout(string tokenValue)
    {
        return _tokenService.Revoke(tokenValue);
    }

    public bool ChangePassword(Guid userId, string oldPassword, string newPassword)
    {
        if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
        {
            return false;
        }
        
        User? user = _userAccess.FetchUserById(userId);

        if (user == null || !PasswordHasher.Verify(oldPassword, user.PasswordHash))
        {
            return false; // user doesn't exist or old password wrong
        }

        if (!CredentialRules.IsValidPassword(newPassword))
        {
            return false;
        }

        user.PasswordHash = PasswordHasher.Hash(newPassword);
        bool updated = _userAccess.UpdateUser(user);

        if (updated)
        {
            _tokenService.RevokeAllOfUser(userId); // log out user everywhere
        }

        return updated;
    }
}
