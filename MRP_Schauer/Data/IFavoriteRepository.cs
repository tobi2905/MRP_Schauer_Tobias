namespace MRP_Schauer.Data;

internal interface IFavoriteRepository
{
    internal bool FavoriteExists(Guid userId, Guid mediaId);
    internal void AddFavorite(Guid userId, Guid mediaId);
    internal bool RemoveFavorite(Guid userId, Guid mediaId);
    internal IReadOnlyList<Guid> FetchFavoriteMediaIds(Guid userId);
}