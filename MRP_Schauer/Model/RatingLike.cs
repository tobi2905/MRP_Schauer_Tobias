namespace MRP_Schauer.Model;

internal sealed class RatingLike
{
    public Guid RatingId { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; }
}