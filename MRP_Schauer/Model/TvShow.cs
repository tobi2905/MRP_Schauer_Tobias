using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model;

internal sealed class TvShow : Media
{
    public int EpisodeCount { get; set; }

    public TvShow(string title, string description, int releaseYear, Guid userId, List<Genre> genres, int ageRestriction, int episodeCount)
        : base(title, description, releaseYear, userId, genres, ageRestriction)
    {
        this.EpisodeCount = episodeCount;
    }
    public TvShow(){}
}