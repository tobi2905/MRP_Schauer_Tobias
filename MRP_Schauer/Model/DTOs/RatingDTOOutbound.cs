using System.Text.Json.Serialization;

namespace MRP_Schauer.Model.DTOs;

internal sealed class RatingDTOOutbound
{
    public Guid RatingId { get; set; }
    public Guid MediaId { get; set; }
    public Guid UserId { get; set; }
    public int Score { get; set; }
    public string? Comment { get; set; }
    public bool IsConfirmed { get; set; }
    public int LikeCount { get; set; }
    public DateTime CreatedAt { get; set; }

    [JsonIgnore] public bool Success { get; set; }
    [JsonIgnore] public int Status { get; set; }
    [JsonIgnore] public string Message { get; set; } = "";

    public RatingDTOOutbound()
    {
        Success = true;
    }
}