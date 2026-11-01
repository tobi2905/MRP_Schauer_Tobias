using System.Net;
using System.Text.Json;
using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Model.DTOs;
namespace MRP_Schauer.Presentation.Controllers;

internal class UserController : Controller
{
    private UserLogic _userLogic = new UserLogic();
    private JsonSerializerOptions _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    
    public UserController() : base("User")
    {
        
    }

    public override void run_endpoint()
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
     */
    public override ApiResponseDTO HandleRequest(string method, string[] pathParts, string body, HttpListenerRequest request)
    {
        // no token required
        if (method == "POST" && pathParts[0] == "login")
        {
            return Login(body);
        }

        if (method == "POST" && pathParts[0] == "register")
        {
            return Register(body);
        }
        
        string? authHeader = request.Headers["Authorization"];
        Guid? userId = _userLogic.Authenticate(authHeader);
        
        if (userId == null)
        {
            return new ApiResponseDTO(401, false, "Not logged in or token expired", "");
        }
        
        if (method == "POST" && pathParts[0] == "logout")
        {
            return Logout(authHeader!);
        }
        if (method == "PUT" && pathParts.Length == 1 && pathParts[0] == "password")
        {
            return ChangePassword(userId.Value, body);
        }
        if (method == "PUT"  && pathParts.Length == 0 )
        {
            return UpdateUser(userId.Value, body);
        }
        if (method == "GET" && pathParts.Length == 0)
        {
            return GetAllUsers();
        }
        if (method == "DELETE" && pathParts.Length == 0)
        {
            return DeleteUser(userId.Value);
        }
        
 
        return NotFound();
 
    }
    
    
    private ApiResponseDTO Register(string body)
    {
        UserDTOInbound? credentials = ReadBody(body);
        
        if (credentials == null)
        {
            return new ApiResponseDTO(400, false, "Invalid JSON","");
        }
 
        UserDTOOutbound user = _userLogic.Register(credentials);
        if (!user.Success)
        {
            return new ApiResponseDTO(409, false, "Username already taken or invalid data", "");
        }
 
        return new ApiResponseDTO(201, true, "User created", user);
    }
 
    private ApiResponseDTO Login(string body)
    {
        UserDTOInbound? credentials = ReadBody(body);
        if (credentials == null)
        {
            return new ApiResponseDTO(400, false, "Invalid JSON body", null);
        }
 
        string? token = _userLogic.Login(credentials);
        if (token == null)
        {
            return new ApiResponseDTO(401, false, "Invalid username or password", null);
        }
 
        return new ApiResponseDTO(200, true, "Login successful", token);
    }
    
    private ApiResponseDTO Logout(string auth)
    {
        string token = auth.Substring("Bearer ".Length).Trim();
        _userLogic.Logout(token);
 
        return new ApiResponseDTO(200, true, "Logged out", null);
    }
    
    //---------------------------------------------------------

    private ApiResponseDTO ChangePassword(Guid userId, string body)
    {
        ChangePasswordDTO? passwords;
        
        if (string.IsNullOrWhiteSpace(body))
        {
            return new ApiResponseDTO(400, false, "Invalid JSON body","");
        }
 
        try
        {
            passwords = JsonSerializer.Deserialize<ChangePasswordDTO>(body, _jsonOptions);
        }
        catch (JsonException)
        {
            return new ApiResponseDTO(400, false, "Invalid JSON body", "");
        }
        if (passwords == null)
        {
            return new ApiResponseDTO(400, false, "Invalid passwords", "");
        }
 
        bool changed = _userLogic.ChangePassword(userId, passwords.OldPassword, passwords.NewPassword);
        if (!changed)
        {
            return new ApiResponseDTO(400, false, "Old password wrong or new password invalid", "");
        }
 
       
        return new ApiResponseDTO(200, true, "Password changed, please log in again", "");
    }
    
    private ApiResponseDTO UpdateUser(Guid userId, string body)
    {
        ChangeUsernameDTO? username;
        
        if (string.IsNullOrWhiteSpace(body))
        {
            return new ApiResponseDTO(400, false, "Invalid JSON body","");
        }
 
        try
        {
            username = JsonSerializer.Deserialize<ChangeUsernameDTO>(body, _jsonOptions);
        }
        catch (JsonException)
        {
            return new ApiResponseDTO(400, false, "Invalid JSON body", "");
        }

        if (username == null)
        {
            return new ApiResponseDTO(400, false, "Invalid username", "");
        }
 
        UserDTOOutbound user = _userLogic.ChangeUsername(userId, username.username);
        if (!user.Success)
        {
            return new ApiResponseDTO(409, false, "Username already taken or invalid","");
        }
 
        return new ApiResponseDTO(200, true, "User updated", user);
    }
    
    private ApiResponseDTO GetAllUsers()
    {
        List<UserDTOOutbound> users = _userLogic.GetAllUsers();
        return new ApiResponseDTO(200, true, "OK", users);
    }
 
    private ApiResponseDTO DeleteUser(Guid userId)
    {
        bool deleted = _userLogic.DeleteUser(userId, userId);
        if (!deleted)
        {
            return new ApiResponseDTO(404, false, "User not found", "");
        }
 
        return new ApiResponseDTO(200, true, "User deleted", "");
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