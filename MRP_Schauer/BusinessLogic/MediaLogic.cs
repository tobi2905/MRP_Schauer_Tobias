namespace MRP_Schauer.BusinessLogic;

using Model.DTOs;
using Data;
using Model;
using Model.Enums;

internal sealed class MediaLogic
{
    private readonly IMediaRepository _dbAccess;
    private readonly IRatingRepository _ratingAccess;

    public MediaLogic(IMediaRepository mediaRepository, IRatingRepository ratingRepository)
    {
        _dbAccess = mediaRepository;
        _ratingAccess = ratingRepository;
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
        
        MediaDTO dto = ConvertToDto(fetchedMedia);
        AddRatingInfo(dto, _ratingAccess.FetchRatingsByMedia(mediaId));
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
        return ConvertList(_dbAccess.GetAllMedia());
    }

    public List<MediaDTO> GetUserMediaById(Guid userId)
    {
        return ConvertList(_dbAccess.FetchUserMediaById(userId) ?? new List<Media>());
    }
    
    public MediaDTO CreateMedia(MediaDTO media)
    {
        if (!IsValid(media))
        {
            return Failed("Invalid media data", 400);
        }
 
        Guid newId = _dbAccess.CreateMedia(media);
        
        var dto = GetMediaById(newId);
        dto.Success = true;
        return dto;
    }
    
    public MediaDTO UpdateMedia(MediaDTO media, Guid mediaId, Guid requestingUserId)
    {
        Media? existingMedia = _dbAccess.FetchMediaById(mediaId);

        if (existingMedia == null)
        {
            return Failed("Media not found", 404);
        }

        // only the creator may edit
        if (existingMedia.UserId != requestingUserId)
        {
            return Failed("Only the creator can edit this media", 403);
        }

        if (!IsValid(media))
        {
            return Failed("Invalid media data", 400);
        }

        Guid updatedId = _dbAccess.UpdateMedia(media);

        // dto doesnt match stored media (e.g. game for movie)
        if (updatedId == Guid.Empty)
        {
            return Failed("Media type doesnt match", 400);
        }

        MediaDTO dto = GetMediaById(updatedId);
        dto.Success = true;
        return dto;
    }
    
    public MediaDTO DeleteMedia(Guid mediaId, Guid requestingUserId)
    {
        Media? existingMedia = _dbAccess.FetchMediaById(mediaId);

        if (existingMedia == null)
        {
            return Failed("Media not found", 404);
        }

        // only the creator may delete
        if (existingMedia.UserId != requestingUserId)
        {
            return Failed("Only the creator can delete this media", 403);
        }

        if (!_dbAccess.DeleteMedia(mediaId))
        {
            return Failed("Media not found", 404);
        }

        MediaDTO deleted = ConvertToDto(existingMedia);
        deleted.Success = true;
        return deleted;
    }
    
    public List<MediaDTO> GetMediaByIds(IReadOnlyCollection<Guid> mediaIds)
    {
        return ConvertList(_dbAccess.FetchMediaByIds(mediaIds));
    }
    
    // all filters are optional and combined with AND
    public List<MediaDTO> SearchMedia(MediaFilterDTO filter)
    {
        IEnumerable<MediaDTO> result = GetAllMedia();

        if (filter.Title != null)
        {
            result = result.Where(m => m.Title.Contains(filter.Title, StringComparison.OrdinalIgnoreCase));
        }

        if (filter.Genre != null)
        {
            result = result.Where(m => m.Genres.Contains(filter.Genre.Value));
        }

        if (filter.Type != null)
        {
            result = result.Where(m => m.MediaType == filter.Type);
        }

        if (filter.AgeRestriction != null)
        {
            result = result.Where(m => m.AgeRestriction <= filter.AgeRestriction);
        }

        if (filter.MinRating != null)
        {
            result = result.Where(m => m.AverageRating != null && m.AverageRating >= filter.MinRating);
        }

        result = filter.SortBy switch
        {
            "year"   => result.OrderByDescending(m => m.ReleaseYear),
            "rating" => result.OrderByDescending(m => m.AverageRating ?? 0),
            _        => result.OrderBy(m => m.Title)
        };

        return result.ToList();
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
        if (media.Genres == null || media.Genres.Count == 0)
        {
            return false; // at least one genre
        }
        if (media.Genres.Distinct().Count() != media.Genres.Count)
        {
            return false; // no duplicate genres
        }
        foreach (Genre genre in media.Genres)
        {
            if (!Enum.IsDefined(genre))
            {
                return false; // e.g. genre sent as number 99
            }
        }
        if (media.AgeRestriction < 0 || media.AgeRestriction > 18)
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
        failed.message = message;
        failed.status = code;
        return failed;
    }
    
    private MediaDTO ConvertToDto(Media media)
    {
        return media switch
        {
            Movie movie => new MovieDTO(movie.Title, movie.Description, movie.ReleaseYear,
                movie.MediaId, movie.Genres, movie.AgeRestriction, movie.UserId, movie.Runtime),

            TvShow tvShow => new TvShowDTO(tvShow.Title, tvShow.Description, tvShow.ReleaseYear,
                tvShow.MediaId, tvShow.Genres, tvShow.AgeRestriction, tvShow.UserId, tvShow.EpisodeCount),

            Game game => new GameDTO(game.Title, game.Description, game.ReleaseYear,
                game.MediaId, game.Genres, game.AgeRestriction, game.UserId, game.Platform),

            _ => throw new InvalidOperationException($"Unknown media type {media.GetType().Name}")
        };
    }
    
    private List<MediaDTO> ConvertList(IReadOnlyList<Media> mediaList)
    {
        IReadOnlyList<Rating> allRatings = _ratingAccess.GetAllRatings();
        List<MediaDTO> convertedList = new List<MediaDTO>();

        foreach (Media media in mediaList)
        {
            MediaDTO dto = ConvertToDto(media);
            AddRatingInfo(dto, allRatings.Where(r => r.MediaId == media.MediaId));
            convertedList.Add(dto);
        }

        return convertedList;
    }

    private static void AddRatingInfo(MediaDTO dto, IEnumerable<Rating> ratingsOfMedia)
    {
        List<int> scores = ratingsOfMedia.Select(r => r.Score).ToList();
        dto.AverageRating = RatingCalculator.Average(scores);
        dto.RatingCount = scores.Count;
    }

}