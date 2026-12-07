using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model.DTOs;

internal sealed class TvShowDTO : MediaDTO
{
    public int EpisodeCount { get; private set; }

    public override MediaType? MediaType => Enums.MediaType.TVSHOW;

    public TvShowDTO(string title, string description, int releaseYear, Guid mediaId, List<Genre> genres, int ageRestriction, Guid userId, int episodeCount)
        : base(title, description, releaseYear, mediaId, genres, ageRestriction, userId)
    {
        EpisodeCount = episodeCount;
    }
}