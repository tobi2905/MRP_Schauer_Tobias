using Microsoft.EntityFrameworkCore;

namespace MRP_Schauer.Data;

using Model;

internal sealed class RatingRepository : IRatingRepository
{
    public Rating? FetchRatingById(Guid ratingId)
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Ratings.FirstOrDefault(r => r.RatingId == ratingId);
    }

    public Rating? FetchRatingByUserAndMedia(Guid userId, Guid mediaId)
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Ratings.FirstOrDefault(r => r.UserId == userId && r.MediaId == mediaId);
    }

    public IReadOnlyList<Rating> FetchRatingsByMedia(Guid mediaId)
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Ratings.AsNoTracking()
            .Where(r => r.MediaId == mediaId)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();
    }

    public IReadOnlyList<Rating> FetchRatingsByUser(Guid userId)
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Ratings.AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToList();
    }

    public IReadOnlyList<Rating> GetAllRatings()
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Ratings.AsNoTracking().ToList();
    }

    public Guid CreateRating(Rating rating)
    {
        using MrpDbContext db = new MrpDbContext();
        db.Ratings.Add(rating);
        db.SaveChanges();

        return rating.RatingId;
    }

    public bool UpdateRating(Rating rating)
    {
        using MrpDbContext db = new MrpDbContext();

        Rating? existingRating = db.Ratings.FirstOrDefault(r => r.RatingId == rating.RatingId);
        if (existingRating == null)
        {
            return false;
        }

        existingRating.Score = rating.Score;
        existingRating.Comment = rating.Comment;
        existingRating.IsConfirmed = rating.IsConfirmed;

        db.SaveChanges();
        return true;
    }

    public bool DeleteRating(Guid ratingId)
    {
        using MrpDbContext db = new MrpDbContext();

        Rating? rating = db.Ratings.FirstOrDefault(r => r.RatingId == ratingId);
        if (rating == null)
        {
            return false;
        }

        // likes of this rating are removed by ON DELETE CASCADE
        db.Ratings.Remove(rating);
        db.SaveChanges();
        return true;
    }

    public int CountLikes(Guid ratingId)
    {
        using MrpDbContext db = new MrpDbContext();
        return db.RatingLikes.Count(l => l.RatingId == ratingId);
    }

    public bool LikeExists(Guid ratingId, Guid userId)
    {
        using MrpDbContext db = new MrpDbContext();
        return db.RatingLikes.Any(l => l.RatingId == ratingId && l.UserId == userId);
    }

    public void AddLike(Guid ratingId, Guid userId)
    {
        using MrpDbContext db = new MrpDbContext();

        RatingLike like = new RatingLike();
        like.RatingId = ratingId;
        like.UserId = userId;

        db.RatingLikes.Add(like);
        db.SaveChanges();
    }

    public bool RemoveLike(Guid ratingId, Guid userId)
    {
        using MrpDbContext db = new MrpDbContext();

        RatingLike? like = db.RatingLikes.FirstOrDefault(l => l.RatingId == ratingId && l.UserId == userId);
        if (like == null)
        {
            return false;
        }

        db.RatingLikes.Remove(like);
        db.SaveChanges();
        return true;
    }
}