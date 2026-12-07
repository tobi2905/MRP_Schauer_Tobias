namespace MRP_Schauer.Model;

internal sealed class Rating
{
    public Guid RatingId { get; set; }
    public Guid MediaId { get; set; }
    public Guid UserId { get; set; }
    public int Score { get; set; }
    public string? Comment { get; set; }
    public bool IsConfirmed { get; set; }
    public DateTime CreatedAt { get; set; }
}