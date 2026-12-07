namespace MRP_Schauer.Data;

using Model;

internal interface IRatingRepository
{
    internal Rating? FetchRatingById(Guid ratingId);
    internal Rating? FetchRatingByUserAndMedia(Guid userId, Guid mediaId);
    internal IReadOnlyList<Rating> FetchRatingsByMedia(Guid mediaId);
    internal IReadOnlyList<Rating> FetchRatingsByUser(Guid userId);
    internal IReadOnlyList<Rating> GetAllRatings();
    internal Guid CreateRating(Rating rating);
    internal bool UpdateRating(Rating rating);
    internal bool DeleteRating(Guid ratingId);

    internal int CountLikes(Guid ratingId);
    internal bool LikeExists(Guid ratingId, Guid userId);
    internal void AddLike(Guid ratingId, Guid userId);
    internal bool RemoveLike(Guid ratingId, Guid userId);
}