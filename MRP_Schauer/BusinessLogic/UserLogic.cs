using System.Security.Cryptography;
using MRP_Schauer.Data;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.BusinessLogic;

internal class UserLogic
{
    private UserRepository _userAccess = new UserRepository();
    private TokenRepository _tokenAccess = new TokenRepository();
    
    private const int TokenHours = 24 * 7;
    
    //----------------------------------------------------------------------
    public UserDTOOutbound Register(UserDTOInbound credentials)
    {
        if (!IsValid(credentials))
        {
            return Failed();
        }

        if (_userAccess.UsernameExists(credentials.Username))
        {
            return Failed();
        }

        User user = new User();
        user.Username = credentials.Username;
        user.PasswordHash = PasswordHasher.Hash(credentials.Password);

        Guid newId = _userAccess.CreateUser(user);

        return new UserDTOOutbound(newId, user.Username);
    }
    
    //----------------------------------------------------------------------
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
 
        Token token = new Token();
        token.Value = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        token.UserId = user.UserId;
        token.CreatedAt = DateTime.Now;
        token.ExpiresAt = DateTime.Now.AddHours(TokenHours);
 
        _tokenAccess.CreateToken(token);
 
        return token.Value;
    }

    public Guid? Authenticate(string? authorizationHeader)
    {
        if (string.IsNullOrEmpty(authorizationHeader) || !authorizationHeader.StartsWith("Bearer "))
        {
            return null;
        }
 
        string tokenValue = authorizationHeader.Substring("Bearer ".Length).Trim();
        return _tokenAccess.FetchUserIdByToken(tokenValue);
    }
    
    public bool Logout(string tokenValue)
    {
        return _tokenAccess.DeleteToken(tokenValue);
    }
    
    //--------------------------------------------------------------
    public UserDTOOutbound GetUserById(Guid userId)
    {
        User? user = _userAccess.FetchUserById(userId);
 
        if (user == null)
        {
            return Failed();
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
 
    //----------------------------------------------------
    public bool ChangePassword(Guid userId, string oldPassword, string newPassword)
    {
        User? user = _userAccess.FetchUserById(userId);
 
        if (user == null || !PasswordHasher.Verify(oldPassword, user.PasswordHash))
        {
            return false; //user doesnt exist or pw wrong
        }
 
        if (newPassword.Length < 8)
        {
            return false; //new pw too short
        }
 
        user.PasswordHash = PasswordHasher.Hash(newPassword);
        bool updated = _userAccess.UpdateUser(user);
 
        if (updated)
        {
            
            _tokenAccess.DeleteTokensOfUser(userId); //log out user everywhere
        }
 
        return updated;
    }
    
    public UserDTOOutbound ChangeUsername(Guid requestingUserId, string newUsername)
    {
        if (newUsername.Length < 3 || newUsername.Length > 50)
        {
            return Failed();
        }
 
        User? user = _userAccess.FetchUserById(requestingUserId);
        if (user == null)
        {
            return Failed(); //user does not exist
        }
        
        if (_userAccess.UsernameExists(newUsername))
        {
            return Failed();
        }
 
        user.Username = newUsername;
        _userAccess.UpdateUser(user);
 
        return new UserDTOOutbound(user.UserId, user.Username);
    }
 
    // --------------------------------------------------------------
    public bool DeleteUser(Guid userId, Guid requestingUserId)
    {
        if (userId != requestingUserId)
        {
            return false;
        }
 
       
        return _userAccess.DeleteUser(userId);
    }
    
    //--------------------------------------------------------------
    private bool IsValid(UserDTOInbound credentials)
    {
        if (string.IsNullOrWhiteSpace(credentials.Username))
        {
            return false;
        }
        if (credentials.Username.Length < 3 || credentials.Username.Length > 50)
        {
            return false;
        }
 
        return credentials.Password.Length >= 8;
    }
 
    
    
    private UserDTOOutbound Failed()
    {
        UserDTOOutbound failed = new UserDTOOutbound();
        failed.Success = false;
        return failed;
    }
}