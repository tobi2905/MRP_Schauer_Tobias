namespace MRP_Schauer.Model.DTOs;

internal sealed class LeaderboardEntryDTO
{
    public int Rank { get; set; }
    public Guid UserId { get; set; }
    public string Username { get; set; } = "";
    public int RatingCount { get; set; }
}