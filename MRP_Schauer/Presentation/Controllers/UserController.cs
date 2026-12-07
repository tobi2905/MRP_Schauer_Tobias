using System.Net;
using System.Text.Json;
using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Model.DTOs;
namespace MRP_Schauer.Presentation.Controllers;

internal sealed class UserController : Controller
{
    private readonly UserLogic _userLogic;
    private readonly AuthService _authService;
    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    private readonly ProfileLogic _profileLogic;

    public UserController(UserLogic userLogic, AuthService authService, ProfileLogic profileLogic) : base("User")
    {
        _userLogic = userLogic;
        _authService = authService;
        _profileLogic = profileLogic;
    }

    public void run_endpoint()
    {
    }
    
    /***
     * POST User/login -> Login
     * POST User/logout -> logout                (token required)
     * POST User/register -> Register
     * PUT  User/password -> Change Password     (token required)
     * PUT  User/ -> Update User (username)      (token required)
     * GET  User/ -> Get All Users               (token required)
     * DELETE User/ -> Delete own User           (token required)
     * GET User/Leaderboard -> Get Leaderboard
     * Get User/profile/id -> get profile
     * Get User/profile -> get own profile
     */
    public override ApiResponseDTO HandleRequest(RequestContext context)
    {
        string method = context.Method;
        string[] path = context.PathParts;
        string action = path.Length == 1 ? path[0] : "";   // für " /user"

        if (method == "POST" && action == "login") return Login(context.Body);
        if (method == "POST" && action == "register") return Register(context.Body);
        if (method == "GET" && action == "leaderboard") return Ok(_profileLogic.GetLeaderboard());
        if (method == "GET" && path.Length == 2 && path[0] == "profile") return GetProfile(path[1]);

        if (context.UserId is not Guid userId) return Unauthorized();

        if (method == "POST" && action == "logout") return Logout(context.Token!);
        if (method == "PUT" && action == "password") return ChangePassword(userId, context.Body);
        if (method == "PUT" && path.Length == 0) return UpdateUser(userId, context.Body);
        if (method == "GET" && path.Length == 0) return GetAllUsers();
        if (method == "DELETE" && path.Length == 0) return DeleteUser(userId);
        if (method == "GET" && action == "profile") return ToProfileResponse(_profileLogic.GetProfile(userId));

        return NotFound();
 
    }
    
    
    private ApiResponseDTO Register(string body)
    {
        UserDTOInbound? credentials = ReadBody(body);
        
        if (credentials == null)
        {
            return Error(409, "Invalid JSON Body");
        }
 
        UserDTOOutbound user = _userLogic.Register(credentials);
        if (!user.Success) 
        {
            return Error(user.Status, user.Message);
        }
 
        return Created(user, "User created");
    }
 
    private ApiResponseDTO Login(string body)
    {
        UserDTOInbound? credentials = ReadBody(body);
        if (credentials == null)
        {
            return Error(400, "Invalid JSON body");
        }
 
        string? token = _authService.Login(credentials);
        if (token == null)
        {
            return Error(401, "Invalid username or password");
        }
 
        return Ok(token, "Login successful");
    }
    
    private ApiResponseDTO Logout(string token)
    {
        _authService.Logout(token);
 
        return Ok(null, "Logged out");
    }
    
    //---------------------------------------------------------

    private ApiResponseDTO ChangePassword(Guid userId, string body)
    {
        ChangePasswordDTO? passwords;
        
        if (string.IsNullOrWhiteSpace(body))
        {
            return Error(400, "Invalid JSON Body");
        }
 
        try
        {
            passwords = JsonSerializer.Deserialize<ChangePasswordDTO>(body, _jsonOptions);
        }
        catch (JsonException)
        {
            return Error(400, "Invalid JSON Body");
        }
        if (passwords == null)
        {
            return Error(400, "Invalid JSON body");
        }
 
        bool changed = _authService.ChangePassword(userId, passwords.OldPassword, passwords.NewPassword);
        if (!changed)
        {
            return Error(400, "Old password wrong or new password invalid");
        }
 
       
        return Ok(null, "Password changed, please log in again");
    }
    
    private ApiResponseDTO UpdateUser(Guid userId, string body)
    {
        ChangeUsernameDTO? username;
        
        if (string.IsNullOrWhiteSpace(body))
        {
            return Error(400, "Invalid JSON Body");
        }
 
        try
        {
            username = JsonSerializer.Deserialize<ChangeUsernameDTO>(body, _jsonOptions);
        }
        catch (JsonException)
        {
            return Error(400, "Invalid JSON Body");
        }

        if (username == null)
        {
            return Error(401, "Invalid username");
        }
 
        UserDTOOutbound user = _userLogic.ChangeUsername(userId, username.username);
        if (!user.Success)
        {
            return Error(user.Status, user.Message);
        }
 
        return Ok(null, "User updated");

    }
    
    private ApiResponseDTO GetAllUsers()
    {
        return Ok(_userLogic.GetAllUsers());
    }
 
    private ApiResponseDTO DeleteUser(Guid userId)
    {
        bool deleted = _userLogic.DeleteUser(userId, userId);
        if (!deleted)
        {
            return Error(404, "User not found");
        }
 
        return Ok(null, "User deleted");
    }
    
    private ApiResponseDTO GetProfile(string idText)
    {
        if (!Guid.TryParse(idText, out Guid userId))
        {
            return Error(400, "Invalid user id");
        }

        return ToProfileResponse(_profileLogic.GetProfile(userId));
    }

    private static ApiResponseDTO ToProfileResponse(ProfileDTO profile)
    {
        if (!profile.Success)
        {
            return Error(profile.Status, profile.Message);
        }

        return Ok(profile);
    }
    
    
    //---------------------------------------------------------
    
    
    
    private UserDTOInbound? ReadBody(string body) 
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }
 
        try
        {
            return JsonSerializer.Deserialize<UserDTOInbound>(body, _jsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }
  
}