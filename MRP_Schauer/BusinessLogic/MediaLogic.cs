namespace MRP_Schauer.BusinessLogic;

using Model.DTOs;
using Data;
using Model;

internal sealed class MediaLogic
{
    private readonly IMediaRepository _dbAccess;


    public MediaLogic() : this(new MediaRepository())
    {
    }


    public MediaLogic(IMediaRepository repository)
    {
        _dbAccess = repository;
    }

    public MediaDTO GetMediaById(Guid mediaId)
    {
        Media? fetchedMedia = _dbAccess.FetchMediaById(mediaId);

        if (fetchedMedia == null)
        {
            return Failed("Media not found", 404);
        }
        
        var dto = ConvertToDto(fetchedMedia);
        dto.Success = true;
        return dto;
    }

    public MediaDTO GetMediaByTitle(string title)
    {
        Media? fetchedMedia = _dbAccess.FetchMediaByTitle(title);

        if (fetchedMedia == null)
        {
            return Failed("Media not found", 404);
        }

        var dto = ConvertToDto(fetchedMedia);
        dto.Success = true;
        return dto;
    }

    public List<MediaDTO> GetAllMedia()
    {
        IReadOnlyList<Media> fetchedList = _dbAccess.GetAllMedia();
        List<MediaDTO> convertedList = new List<MediaDTO>();

        foreach (Media media in fetchedList)
        {
            convertedList.Add(ConvertToDto(media));
        }

        return convertedList;
    }
    
    public List<MediaDTO>  GetUserMediaById(Guid userId)
    {
        IReadOnlyList<Media> fetchedList = _dbAccess.FetchUserMediaById(userId);
        List<MediaDTO> convertedList = new List<MediaDTO>();

        foreach (Media media in fetchedList)
        {
            convertedList.Add(ConvertToDto(media));
        }

        return convertedList;
    }
    
    public MediaDTO CreateMedia(MediaDTO media)
    {
        if (!IsValid(media))
        {
            return Failed("Media type not correct", 400);
        }
 
        Guid newId = _dbAccess.CreateMedia(media);
        
        var dto = GetMediaById(newId);
        dto.Success = true;
        return dto;
    }
    
    public MediaDTO UpdateMedia(MediaDTO media, Guid mediaId, Guid requestingUserId)
    {
        if (!IsValid(media))
        {
            return Failed("Media type not correct", 400);
        }
 
        Media? existingMedia = _dbAccess.FetchMediaById(mediaId);
 
        if (existingMedia == null)
        {
            return Failed("Media not found", 404);
        }
 
        // only creator
        if (existingMedia.UserId != requestingUserId)
        {
            return Failed("Forbidden", 403);
        }
 
        Guid updatedId = _dbAccess.UpdateMedia(media);
 
        // Dto doesnt match stored media (fe game for movie)
        if (updatedId == Guid.Empty)
        {
            return Failed("Bad Request, Media type doesnt match", 400);
        }
 
        var dto = GetMediaById(updatedId);
        dto.Success = true;
        return dto;
    }
    
    public bool DeleteMedia(Guid mediaId, Guid requestingUserId)
    {
        Media? existingMedia = _dbAccess.FetchMediaById(mediaId);
 
        if (existingMedia == null)
        {
            return false;
        }
 
        // only creator
        if (existingMedia.UserId != requestingUserId)
        {
            return false;
        }
 
        return _dbAccess.DeleteMedia(mediaId);
    }
    
    private bool IsValid(MediaDTO media)
    {
        if (string.IsNullOrWhiteSpace(media.Title))
        {
            return false;
        }
        if (media.ReleaseYear < 1800 || media.ReleaseYear > DateTime.Now.Year + 10)
        {
            return false;
        }
        return media switch
        {
            MovieDTO movie   => movie.Runtime > 0,
            TvShowDTO tvShow => tvShow.EpisodeCount >= 0,
            GameDTO          => true,
            _                => false   // normal mediaDto (invalid)
        };
    }
 
    private MediaDTO Failed(string message, int code)
    {
        MediaDTO failed = new MediaDTO();
        failed.Success = false;
        return failed;
    }
    
    private MediaDTO ConvertToDto(Media media)
    {
        return media switch
        {
            Movie movie => new MovieDTO(movie.Title, movie.Description, movie.ReleaseYear,
                movie.MediaId, movie.Genre, movie.UserId, movie.Runtime),

            TvShow tvShow => new TvShowDTO(tvShow.Title, tvShow.Description, tvShow.ReleaseYear,
                tvShow.MediaId, tvShow.Genre, tvShow.UserId, tvShow.EpisodeCount),

            Game game => new GameDTO(game.Title, game.Description, game.ReleaseYear,
                game.MediaId, game.Genre, game.UserId, game.Platform),

            _ => throw new InvalidOperationException($"Unknown media type {media.GetType().Name}")
        };
    }
    

}