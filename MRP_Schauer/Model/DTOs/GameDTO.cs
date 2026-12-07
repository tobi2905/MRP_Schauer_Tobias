using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model.DTOs;

internal sealed class GameDTO : MediaDTO
{
    public Platform Platform { get; private set; }

    public override MediaType? MediaType => Enums.MediaType.GAME;

    public GameDTO(string title, string description, int releaseYear, Guid mediaId, Genre genre, Guid userId, Platform platform)
        : base(title, description, releaseYear, mediaId, genre, userId)
    {
        Platform = platform;
    }
}