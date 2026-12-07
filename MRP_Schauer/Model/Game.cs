using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model;

internal sealed class Game : Media
{
    public Platform Platform { get; set; }

    public Game(string title, string description, int releaseYear, Guid userId, Genre genre, Platform platform)
        : base(title, description, releaseYear, userId, genre)
    {
        this.Platform = platform;
    }
    public Game(){}
}