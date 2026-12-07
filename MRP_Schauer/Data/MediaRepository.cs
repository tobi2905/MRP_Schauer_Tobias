using Microsoft.EntityFrameworkCore;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Data;

internal sealed class MediaRepository : IMediaRepository
{
    public Media? FetchMediaById(Guid mediaId)
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Media.FirstOrDefault(m => m.MediaId == mediaId);
    }

    public Media? FetchMediaByTitle(string title)
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Media.FirstOrDefault(m => EF.Functions.ILike(m.Title, title));
    }

    public IReadOnlyList<Media>? FetchUserMediaById(Guid userId)
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Media.Where(m => m.UserId == userId).ToList();
    }
    

    public IReadOnlyList<Media> GetAllMedia()
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Media.AsNoTracking().ToList();
    }

    public Guid CreateMedia(MediaDTO dto)
    {

        Media media = dto switch
        {
            MovieDTO movieDto   => new Movie { Runtime = movieDto.Runtime },
            TvShowDTO tvShowDto => new TvShow { EpisodeCount = tvShowDto.EpisodeCount },
            GameDTO gameDto     => new Game { Platform = gameDto.Platform },
            _                   => throw new ArgumentException("Unknown media type")
        };

        media.Title = dto.Title;
        media.Description = dto.Description;
        media.ReleaseYear = dto.ReleaseYear;
        media.Genres = dto.Genres;
        media.AgeRestriction = dto.AgeRestriction;
        media.UserId = dto.UserId;

        using MrpDbContext db = new MrpDbContext();
        db.Media.Add(media);  
        db.SaveChanges();    

        return media.MediaId;
    }

    public Guid UpdateMedia(MediaDTO dto)
    {
        using MrpDbContext db = new MrpDbContext();

        Media? media = db.Media.FirstOrDefault(m => m.MediaId == dto.MediaId);
        if (media == null)
        {
            return Guid.Empty; // media does not exist
        }

        switch (media, dto)
        {
            case (Movie movie, MovieDTO movieDto):
                movie.Runtime = movieDto.Runtime;
                break;
            case (TvShow tvShow, TvShowDTO tvShowDto):
                tvShow.EpisodeCount = tvShowDto.EpisodeCount;
                break;
            case (Game game, GameDTO gameDto):
                game.Platform = gameDto.Platform;
                break;
            default:
                return Guid.Empty;
        }

        media.Title = dto.Title;
        media.Description = dto.Description;
        media.ReleaseYear = dto.ReleaseYear;
        media.Genres = dto.Genres;
        media.AgeRestriction = dto.AgeRestriction;

        db.SaveChanges();     
        return media.MediaId;
    }

    public bool DeleteMedia(Guid mediaId)
    {
        using MrpDbContext db = new MrpDbContext();

        Media? media = db.Media.FirstOrDefault(m => m.MediaId == mediaId);
        if (media == null)
        {
            return false;
        }

        db.Media.Remove(media);   
        db.SaveChanges();
        return true;
    }
    
    public IReadOnlyList<Media> FetchMediaByIds(IReadOnlyCollection<Guid> mediaIds)
    {
        List<Guid> idList = mediaIds.ToList();  

        using MrpDbContext db = new MrpDbContext();
        return db.Media.AsNoTracking()
            .Where(m => idList.Contains(m.MediaId))
            .ToList();
    }
}