using System.Text.Json;
using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Presentation.Controllers;

internal sealed class RatingController : Controller
{
    private readonly RatingLogic _ratingLogic;

    public RatingController(RatingLogic ratingLogic) : base("Rating")
    {
        _ratingLogic = ratingLogic;
    }

    //   GET    /rating/{ratingId}            -> GetById            (token optional)
    //   GET    /rating/media/{mediaId}       -> ratings of a media (token optional)
    //   POST   /rating/media/{mediaId}       -> rate media         body: RatingDTOInbound
    //   PUT    /rating/{ratingId}            -> edit own rating    body: RatingDTOInbound
    //   DELETE /rating/{ratingId}            -> delete own rating
    //   DELETE /rating/{ratingId}/comment    -> delete own comment
    //   POST   /rating/{ratingId}/confirm    -> confirm comment    (media creator)
    //   POST   /rating/{ratingId}/like       -> like rating
    //   DELETE /rating/{ratingId}/like       -> remove like
    //   GET /rating/user/{userId}

    public override ApiResponseDTO HandleRequest(RequestContext context)
    {
        string method = context.Method;
        string[] path = context.PathParts;

        // public, token only decides who can see unconfirmed comments
        if (method == "GET" && path.Length == 1) return GetById(path[0], context.UserId);
        if (method == "GET" && path.Length == 2 && path[0] == "media") return GetByMedia(path[1], context.UserId);
        if (method == "GET" && path.Length == 2 && path[0] == "user") return GetHistory(path[1], context.UserId);

        if (context.UserId is not Guid userId) return Unauthorized();

        if (method == "POST" && path.Length == 2 && path[0] == "media") return Create(path[1], context.Body, userId);
        if (method == "PUT" && path.Length == 1) return Update(path[0], context.Body, userId);
        if (method == "DELETE" && path.Length == 1) return Delete(path[0], userId);
        if (method == "DELETE" && path.Length == 2 && path[1] == "comment") return DeleteComment(path[0], userId);
        if (method == "POST" && path.Length == 2 && path[1] == "confirm") return Confirm(path[0], userId);
        if (method == "POST" && path.Length == 2 && path[1] == "like") return Like(path[0], userId);
        if (method == "DELETE" && path.Length == 2 && path[1] == "like") return Unlike(path[0], userId);

        return NotFound();
    }

    private ApiResponseDTO GetById(string idText, Guid? userId)
    {
        if (!Guid.TryParse(idText, out Guid ratingId))
        {
            return Error(400, "Invalid rating id");
        }

        return ToResponse(_ratingLogic.GetRatingById(ratingId, userId));
    }

    private ApiResponseDTO GetByMedia(string idText, Guid? userId)
    {
        if (!Guid.TryParse(idText, out Guid mediaId))
        {
            return Error(400, "Invalid media id");
        }

        List<RatingDTOOutbound>? ratings = _ratingLogic.GetRatingsForMedia(mediaId, userId);
        if (ratings == null)
        {
            return Error(404, "Media not found");
        }

        return Ok(ratings);
    }

    private ApiResponseDTO Create(string idText, string body, Guid userId)
    {
        if (!Guid.TryParse(idText, out Guid mediaId))
        {
            return Error(400, "Invalid media id");
        }

        RatingDTOInbound? input = ReadBody(body);
        if (input == null)
        {
            return Error(400, "Invalid JSON body");
        }

        return ToResponse(_ratingLogic.CreateRating(mediaId, userId, input), 201, "Rating created");
    }

    private ApiResponseDTO Update(string idText, string body, Guid userId)
    {
        if (!Guid.TryParse(idText, out Guid ratingId))
        {
            return Error(400, "Invalid rating id");
        }

        RatingDTOInbound? input = ReadBody(body);
        if (input == null)
        {
            return Error(400, "Invalid JSON body");
        }

        return ToResponse(_ratingLogic.UpdateRating(ratingId, userId, input), 200, "Rating updated");
    }

    private ApiResponseDTO Delete(string idText, Guid userId)
    {
        if (!Guid.TryParse(idText, out Guid ratingId))
        {
            return Error(400, "Invalid rating id");
        }

        return ToResponse(_ratingLogic.DeleteRating(ratingId, userId), 200, "Rating deleted");
    }

    private ApiResponseDTO DeleteComment(string idText, Guid userId)
    {
        if (!Guid.TryParse(idText, out Guid ratingId))
        {
            return Error(400, "Invalid rating id");
        }

        return ToResponse(_ratingLogic.DeleteComment(ratingId, userId), 200, "Comment deleted");
    }

    private ApiResponseDTO Confirm(string idText, Guid userId)
    {
        if (!Guid.TryParse(idText, out Guid ratingId))
        {
            return Error(400, "Invalid rating id");
        }

        return ToResponse(_ratingLogic.ConfirmComment(ratingId, userId), 200, "Comment confirmed");
    }

    private ApiResponseDTO Like(string idText, Guid userId)
    {
        if (!Guid.TryParse(idText, out Guid ratingId))
        {
            return Error(400, "Invalid rating id");
        }

        return ToResponse(_ratingLogic.LikeRating(ratingId, userId), 200, "Rating liked");
    }

    private ApiResponseDTO Unlike(string idText, Guid userId)
    {
        if (!Guid.TryParse(idText, out Guid ratingId))
        {
            return Error(400, "Invalid rating id");
        }

        return ToResponse(_ratingLogic.UnlikeRating(ratingId, userId), 200, "Like removed");
    }
    
    private ApiResponseDTO GetHistory(string idText, Guid? requestingUserId)
    {
        if (!Guid.TryParse(idText, out Guid userId))
        {
            return Error(400, "Invalid user id");
        }

        return Ok(_ratingLogic.GetRatingHistory(userId, requestingUserId));
    }

    private static RatingDTOInbound? ReadBody(string body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<RatingDTOInbound>(body, ApiJson.Options);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static ApiResponseDTO ToResponse(RatingDTOOutbound result, int successStatus = 200, string successMessage = "OK")
    {
        if (result.Success)
        {
            return new ApiResponseDTO(successStatus, true, successMessage, result);
        }

        return Error(result.Status, result.Message);
    }
}