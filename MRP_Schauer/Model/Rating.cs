namespace MRP_Schauer.Model;

internal class Rating
{
    private Guid _mediaId;

    private Guid _userId;
    private Guid _ratingId;
    private int _score;
    private string _comment;
    private DateTime _createdAt;

    public Rating(Guid mediaId, int score, Guid userId, string comment)
    {
        this._mediaId = mediaId;
        this._score = score;
        this._userId = userId;
        this._ratingId = Guid.NewGuid();
        this._comment = comment;
        this._createdAt = DateTime.UtcNow;
    }
}