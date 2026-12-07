using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model.DTOs;

internal sealed class GameDTO : MediaDTO
{
    public Platform Platform { get; private set; }

    public override MediaType? MediaType => Enums.MediaType.GAME;

    public GameDTO(string title, string description, int releaseYear, Guid mediaId, List<Genre> genres, int ageRestriction, Guid userId, Platform platform)
        : base(title, description, releaseYear, mediaId, genres, ageRestriction, userId)
    {
        Platform = platform;
    }
}