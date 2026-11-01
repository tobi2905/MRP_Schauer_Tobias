using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model.DTOs;

internal class MovieDTO : MediaDTO
{
    public int Runtime { get; private set; }
    public MovieDTO(string title, string description, int releaseYear, Guid mediaId, Genre genre, Guid userId, int runtime)
    : base(title, description, releaseYear, mediaId, genre, userId)
    {
        base.Runtime = runtime;
        
    }
}