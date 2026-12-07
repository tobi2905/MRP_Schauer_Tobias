using System.Text.Json.Serialization;
using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model.DTOs;

internal sealed class ProfileDTO
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = "";
    public int RatingCount { get; set; }
    public double? AverageScoreGiven { get; set; }
    public int FavoriteCount { get; set; }
    public int MediaCreatedCount { get; set; }
    public Genre? FavoriteGenre { get; set; }

    [JsonIgnore] public bool Success { get; set; }
    [JsonIgnore] public int Status { get; set; }
    [JsonIgnore] public string Message { get; set; } = "";

    public ProfileDTO()
    {
        Success = true;
    }
}