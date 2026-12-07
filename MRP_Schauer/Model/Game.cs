using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model;

internal sealed class Game : Media
{
    public Platform Platform { get; set; }

    public Game(string title, string description, int releaseYear, Guid userId, List<Genre> genres, int ageRestriction,  Platform platform)
        : base(title, description, releaseYear, userId, genres, ageRestriction)
    {
        this.Platform = platform;
    }
    public Game(){}
}