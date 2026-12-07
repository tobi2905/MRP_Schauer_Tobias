using System.Text.Json.Serialization;

namespace MRP_Schauer.Model.DTOs;

internal sealed class UserDTOOutbound
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = "";

    [JsonIgnore] public bool Success { get; set; }
    [JsonIgnore] public int Status { get; set; }
    [JsonIgnore] public string Message { get; set; } = "";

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