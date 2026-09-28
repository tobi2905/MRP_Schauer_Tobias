using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model;

internal class Movie : Media
{
    private int _runtime;

    public Movie(string title, string description, int releaseYear, Guid userId, Genre genre, int runtime)
        : base(title, description, releaseYear, userId, genre)
    {
        this._runtime = runtime;
    }
}