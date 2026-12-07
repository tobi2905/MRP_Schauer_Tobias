using System.Runtime.CompilerServices;
using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model;

internal sealed class Movie : Media
{
    public int Runtime { get; set; }

    public Movie(string title, string description, int releaseYear, Guid userId, List<Genre> genres, int ageRestriction, int runtime)
        : base(title, description, releaseYear, userId, genres, ageRestriction)
    {
        this.Runtime = runtime;
    }
    public Movie(){}
}