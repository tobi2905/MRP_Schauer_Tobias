using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model;

internal class Game : Media
{
    private Platform _platform;

    public Game(string title, string description, int releaseYear, Guid userId, Genre genre, Platform platform)
        : base(title, description, releaseYear, userId, genre)
    {
        this._platform = platform;
    }
}