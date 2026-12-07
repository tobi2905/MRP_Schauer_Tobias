using Microsoft.EntityFrameworkCore;

namespace MRP_Schauer.Data;

using Model;

internal sealed class FavoriteRepository : IFavoriteRepository
{
    public bool FavoriteExists(Guid userId, Guid mediaId)
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Favorites.Any(f => f.UserId == userId && f.MediaId == mediaId);
    }

    public void AddFavorite(Guid userId, Guid mediaId)
    {
        using MrpDbContext db = new MrpDbContext();

        Favorite favorite = new Favorite();
        favorite.UserId = userId;
        favorite.MediaId = mediaId;

        db.Favorites.Add(favorite);
        db.SaveChanges();
    }

    public bool RemoveFavorite(Guid userId, Guid mediaId)
    {
        using MrpDbContext db = new MrpDbContext();

        Favorite? favorite = db.Favorites.FirstOrDefault(f => f.UserId == userId && f.MediaId == mediaId);
        if (favorite == null)
        {
            return false;
        }

        db.Favorites.Remove(favorite);
        db.SaveChanges();
        return true;
    }

    public IReadOnlyList<Guid> FetchFavoriteMediaIds(Guid userId)
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Favorites.AsNoTracking()
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Select(f => f.MediaId)
            .ToList();
    }
}