namespace MRP_Schauer.Model;

internal sealed class Rating
{
    public Guid MediaId;

    public Guid UserId;
    public Guid RatingId;
    public int Score;
    public string Comment;
    public DateTime CreatedAt;

    public Rating(Guid mediaId, int score, Guid userId, string comment)
    {
        this.MediaId = mediaId;
        this.Score = score;
        this.UserId = userId;
        this.RatingId = Guid.NewGuid();
        this.Comment = comment;
        this.CreatedAt = DateTime.UtcNow;
    }
    
    public Rating()
    {}
}