using Microsoft.EntityFrameworkCore;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Data;

internal class MediaRepository : IMediaRepository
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

    public IReadOnlyList<Media> FetchMediaByUser(Guid userId)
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
        Media media;

        if (dto is MovieDTO movieDto)
        {
            media = new Movie { Runtime = ((MediaDTO)movieDto).Runtime };
        }
        else if (dto is TvShowDTO tvShowDto)
        {
            media = new TvShow { EpisodeCount = tvShowDto.EpisodeCount };
        }
        else if (dto is GameDTO gameDto)
        {
            media = new Game { Platform = gameDto.Platform };
        }
        else
        {
            throw new ArgumentException("Unknown media type");
        }

        media.Title = dto.Title;
        media.Description = dto.Description;
        media.ReleaseYear = dto.ReleaseYear;
        media.Genre = dto.Genre;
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

        if (media is Movie movie && dto is MovieDTO movieDto)
        {
            movie.Runtime = ((MediaDTO)movieDto).Runtime;
        }
        else if (media is TvShow tvShow && dto is TvShowDTO tvShowDto)
        {
            tvShow.EpisodeCount = tvShowDto.EpisodeCount;
        }
        else if (media is Game game && dto is GameDTO gameDto)
        {
            game.Platform = gameDto.Platform;
        }
        else
        {
            return Guid.Empty;
        }

        media.Title = dto.Title;
        media.Description = dto.Description;
        media.ReleaseYear = dto.ReleaseYear;
        media.Genre = dto.Genre;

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
}