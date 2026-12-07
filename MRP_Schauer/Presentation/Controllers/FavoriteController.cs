using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Presentation.Controllers;

internal sealed class FavoriteController : Controller
{
    private readonly FavoriteLogic _favoriteLogic;

    public FavoriteController(FavoriteLogic favoriteLogic) : base("Favorite")
    {
        _favoriteLogic = favoriteLogic;
    }

    //   GET    /favorite             -> own favorites list
    //   POST   /favorite/{mediaId}   -> mark media as favorite
    //   DELETE /favorite/{mediaId}   -> unmark favorite
    //   (all need a token)

    public override ApiResponseDTO HandleRequest(RequestContext context)
    {
        string method = context.Method;
        string[] path = context.PathParts;

        if (context.UserId is not Guid userId) return Unauthorized();

        if (method == "GET" && path.Length == 0) return Ok(_favoriteLogic.GetFavorites(userId));
        if (method == "POST" && path.Length == 1) return Mark(path[0], userId);
        if (method == "DELETE" && path.Length == 1) return Unmark(path[0], userId);

        return NotFound();
    }

    private ApiResponseDTO Mark(string idText, Guid userId)
    {
        if (!Guid.TryParse(idText, out Guid mediaId))
        {
            return Error(400, "Invalid media id");
        }

        return ToResponse(_favoriteLogic.MarkFavorite(userId, mediaId), 200, "Added to favorites");
    }

    private ApiResponseDTO Unmark(string idText, Guid userId)
    {
        if (!Guid.TryParse(idText, out Guid mediaId))
        {
            return Error(400, "Invalid media id");
        }

        return ToResponse(_favoriteLogic.UnmarkFavorite(userId, mediaId), 200, "Removed from favorites");
    }
}