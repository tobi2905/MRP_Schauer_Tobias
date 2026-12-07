namespace MRP_Schauer.Model.DTOs;

internal sealed class UserDTOOutbound
{
    public Guid UserId { get; set; }
    public string Username { get; set; } 
    public bool Success { get; set; } 
 
    public UserDTOOutbound()
    {
        Success = true;
    }
 
    public UserDTOOutbound(Guid userId, string username)
    {
        UserId = userId;
        Username = username;
        Success = true;
    }
}