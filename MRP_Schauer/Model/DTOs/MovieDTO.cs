using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model.DTOs;

internal sealed class MovieDTO : MediaDTO
{
    public int Runtime { get; private set; }

    public override MediaType? MediaType => Enums.MediaType.MOVIE;

    public MovieDTO(string title, string description, int releaseYear, Guid mediaId, List<Genre> genres, int ageRestriction, Guid userId, int runtime)
        : base(title, description, releaseYear, mediaId, genres, ageRestriction, userId)
    {
        Runtime = runtime;
    }
}