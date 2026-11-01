using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model.DTOs;

internal class TvShowDTO : MediaDTO
{
    public int EpisodeCount { get; private set; }
    public TvShowDTO(string title, string description, int releaseYear, Guid mediaId, Genre genre, Guid userId, int episodeCount)
        : base(title, description, releaseYear, mediaId, genre, userId)
    {
        EpisodeCount = episodeCount;
        
    }
}