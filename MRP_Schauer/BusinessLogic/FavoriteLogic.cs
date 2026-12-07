using MRP_Schauer.Data;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.BusinessLogic;

internal sealed class FavoriteLogic
{
    private readonly IFavoriteRepository _favoriteAccess;
    private readonly MediaLogic _mediaLogic;

    public FavoriteLogic(IFavoriteRepository favoriteRepository, MediaLogic mediaLogic)
    {
        _favoriteAccess = favoriteRepository;
        _mediaLogic = mediaLogic;
    }

    public MediaDTO MarkFavorite(Guid userId, Guid mediaId)
    {
        MediaDTO media = _mediaLogic.GetMediaById(mediaId);
        if (!media.Success)
        {
            return media; // 404 from MediaLogic
        }

        if (_favoriteAccess.FavoriteExists(userId, mediaId))
        {
            return Failed("Media is already in your favorites", 409);
        }

        _favoriteAccess.AddFavorite(userId, mediaId);
        return media;
    }

    public MediaDTO UnmarkFavorite(Guid userId, Guid mediaId)
    {
        MediaDTO media = _mediaLogic.GetMediaById(mediaId);
        if (!media.Success)
        {
            return media;
        }

        if (!_favoriteAccess.RemoveFavorite(userId, mediaId))
        {
            return Failed("Media is not in your favorites", 404);
        }

        return media;
    }

    public List<MediaDTO> GetFavorites(Guid userId)
    {
        IReadOnlyList<Guid> mediaIds = _favoriteAccess.FetchFavoriteMediaIds(userId);
        return _mediaLogic.GetMediaByIds(mediaIds);
    }

    private MediaDTO Failed(string message, int code)
    {
        MediaDTO failed = new MediaDTO();
        failed.Success = false;
        failed.message = message;
        failed.status = code;
        return failed;
    }
}