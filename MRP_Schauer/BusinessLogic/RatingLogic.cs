using MRP_Schauer.Data;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.BusinessLogic;

internal sealed class RatingLogic
{
    private const int MinScore = 1;
    private const int MaxScore = 5;
    private const int MaxCommentLength = 1000;

    private readonly IRatingRepository _ratingAccess;
    private readonly IMediaRepository _mediaAccess;

    public RatingLogic(IRatingRepository ratingRepository, IMediaRepository mediaRepository)
    {
        _ratingAccess = ratingRepository;
        _mediaAccess = mediaRepository;
    }

    public RatingDTOOutbound GetRatingById(Guid ratingId, Guid? requestingUserId)
    {
        Rating? rating = _ratingAccess.FetchRatingById(ratingId);
        if (rating == null)
        {
            return Failed(404, "Rating not found");
        }

        return ToDto(rating, requestingUserId, GetMediaCreatorId(rating.MediaId));
    }

    // returns null when the media does not exist
    public List<RatingDTOOutbound>? GetRatingsForMedia(Guid mediaId, Guid? requestingUserId)
    {
        Media? media = _mediaAccess.FetchMediaById(mediaId);
        if (media == null)
        {
            return null;
        }

        List<RatingDTOOutbound> result = new List<RatingDTOOutbound>();
        foreach (Rating rating in _ratingAccess.FetchRatingsByMedia(mediaId))
        {
            result.Add(ToDto(rating, requestingUserId, media.UserId));
        }

        return result;
    }

    public RatingDTOOutbound CreateRating(Guid mediaId, Guid userId, RatingDTOInbound input)
    {
        Media? media = _mediaAccess.FetchMediaById(mediaId);
        if (media == null)
        {
            return Failed(404, "Media not found");
        }

        string? validationError = Validate(input);
        if (validationError != null)
        {
            return Failed(400, validationError);
        }

        // one rating per user per media
        if (_ratingAccess.FetchRatingByUserAndMedia(userId, mediaId) != null)
        {
            return Failed(409, "You already rated this media, edit your rating instead");
        }

        Rating rating = new Rating();
        rating.MediaId = mediaId;
        rating.UserId = userId;
        rating.Score = input.Score;
        rating.Comment = CleanComment(input.Comment);
        rating.IsConfirmed = media.UserId == userId; // creator doesnt have to confirm own comment

        _ratingAccess.CreateRating(rating);

        return ToDto(rating, userId, media.UserId);
    }

    public RatingDTOOutbound UpdateRating(Guid ratingId, Guid userId, RatingDTOInbound input)
    {
        Rating? rating = _ratingAccess.FetchRatingById(ratingId);
        if (rating == null)
        {
            return Failed(404, "Rating not found");
        }

        if (rating.UserId != userId)
        {
            return Failed(403, "Only the author can edit this rating");
        }

        string? validationError = Validate(input);
        if (validationError != null)
        {
            return Failed(400, validationError);
        }

        Guid creatorId = GetMediaCreatorId(rating.MediaId);
        string? newComment = CleanComment(input.Comment);

        // a changed comment has to be confirmed again
        if (newComment != rating.Comment)
        {
            rating.IsConfirmed = creatorId == userId;
        }

        rating.Score = input.Score;
        rating.Comment = newComment;
        _ratingAccess.UpdateRating(rating);

        return ToDto(rating, userId, creatorId);
    }

    public RatingDTOOutbound DeleteComment(Guid ratingId, Guid userId)
    {
        Rating? rating = _ratingAccess.FetchRatingById(ratingId);
        if (rating == null)
        {
            return Failed(404, "Rating not found");
        }

        if (rating.UserId != userId)
        {
            return Failed(403, "Only the author can delete this comment");
        }

        if (rating.Comment == null)
        {
            return Failed(400, "Rating has no comment");
        }

        rating.Comment = null;
        rating.IsConfirmed = false;
        _ratingAccess.UpdateRating(rating);

        return ToDto(rating, userId, GetMediaCreatorId(rating.MediaId));
    }

    public RatingDTOOutbound DeleteRating(Guid ratingId, Guid userId)
    {
        Rating? rating = _ratingAccess.FetchRatingById(ratingId);
        if (rating == null)
        {
            return Failed(404, "Rating not found");
        }

        if (rating.UserId != userId)
        {
            return Failed(403, "Only the author can delete this rating");
        }

        // build the dto before deleting, so the like count is still there
        RatingDTOOutbound deleted = ToDto(rating, userId, GetMediaCreatorId(rating.MediaId));
        _ratingAccess.DeleteRating(ratingId);

        return deleted;
    }

    public RatingDTOOutbound ConfirmComment(Guid ratingId, Guid userId)
    {
        Rating? rating = _ratingAccess.FetchRatingById(ratingId);
        if (rating == null)
        {
            return Failed(404, "Rating not found");
        }

        Guid creatorId = GetMediaCreatorId(rating.MediaId);
        if (creatorId != userId)
        {
            return Failed(403, "Only the creator of the media can confirm comments");
        }

        if (rating.Comment == null)
        {
            return Failed(400, "Rating has no comment to confirm");
        }

        rating.IsConfirmed = true;
        _ratingAccess.UpdateRating(rating);

        return ToDto(rating, userId, creatorId);
    }

    public RatingDTOOutbound LikeRating(Guid ratingId, Guid userId)
    {
        Rating? rating = _ratingAccess.FetchRatingById(ratingId);
        if (rating == null)
        {
            return Failed(404, "Rating not found");
        }

        if (rating.UserId == userId)
        {
            return Failed(400, "You cannot like your own rating");
        }

        if (_ratingAccess.LikeExists(ratingId, userId))
        {
            return Failed(409, "You already liked this rating");
        }

        _ratingAccess.AddLike(ratingId, userId);

        return ToDto(rating, userId, GetMediaCreatorId(rating.MediaId));
    }

    public RatingDTOOutbound UnlikeRating(Guid ratingId, Guid userId)
    {
        Rating? rating = _ratingAccess.FetchRatingById(ratingId);
        if (rating == null)
        {
            return Failed(404, "Rating not found");
        }

        if (!_ratingAccess.RemoveLike(ratingId, userId))
        {
            return Failed(404, "You have not liked this rating");
        }

        return ToDto(rating, userId, GetMediaCreatorId(rating.MediaId));
    }

    // comment is public once confirmed, author and media creator always see it
    private static bool CanSeeComment(Rating rating, Guid? requestingUserId, Guid mediaCreatorId)
    {
        if (rating.IsConfirmed)
        {
            return true;
        }

        return requestingUserId == rating.UserId || requestingUserId == mediaCreatorId;
    }

    private Guid GetMediaCreatorId(Guid mediaId)
    {
        Media? media = _mediaAccess.FetchMediaById(mediaId);
        return media?.UserId ?? Guid.Empty;
    }

    private static string? Validate(RatingDTOInbound input)
    {
        if (input.Score < MinScore || input.Score > MaxScore)
        {
            return "Score must be between 1 and 5";
        }

        if (input.Comment != null && input.Comment.Length > MaxCommentLength)
        {
            return "Comment can have at most 1000 characters";
        }

        return null;
    }

    private static string? CleanComment(string? comment)
    {
        if (string.IsNullOrWhiteSpace(comment))
        {
            return null;
        }

        return comment.Trim();
    }
    
    public List<RatingDTOOutbound> GetRatingHistory(Guid userId, Guid? requestingUserId)
    {
        List<RatingDTOOutbound> history = new List<RatingDTOOutbound>();

        foreach (Rating rating in _ratingAccess.FetchRatingsByUser(userId))
        {
            history.Add(ToDto(rating, requestingUserId, GetMediaCreatorId(rating.MediaId)));
        }

        return history;
    }

    private RatingDTOOutbound ToDto(Rating rating, Guid? requestingUserId, Guid mediaCreatorId)
    {
        RatingDTOOutbound dto = new RatingDTOOutbound();
        dto.RatingId = rating.RatingId;
        dto.MediaId = rating.MediaId;
        dto.UserId = rating.UserId;
        dto.Score = rating.Score;
        dto.Comment = CanSeeComment(rating, requestingUserId, mediaCreatorId) ? rating.Comment : null;
        dto.IsConfirmed = rating.IsConfirmed;
        dto.LikeCount = _ratingAccess.CountLikes(rating.RatingId);
        dto.CreatedAt = rating.CreatedAt;
        return dto;
    }

    private RatingDTOOutbound Failed(int status, string message)
    {
        RatingDTOOutbound failed = new RatingDTOOutbound();
        failed.Success = false;
        failed.Status = status;
        failed.Message = message;
        return failed;
    }
}