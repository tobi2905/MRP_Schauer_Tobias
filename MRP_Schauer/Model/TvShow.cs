using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model;

internal class TvShow : Media
{
    private int _episodeCount;

    public TvShow(string title, string description, int releaseYear, Guid userId, Genre genre, int episodeCount)
        : base(title, description, releaseYear, userId, genre)
    {
        this._episodeCount = episodeCount;
    }
}