using System.Text.Json;
using System.Text.Json.Serialization;
using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model.DTOs;

internal class MediaDTO
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int ReleaseYear { get; set; }
    public List<Genre> Genres { get; set; } = new List<Genre>();
    public int AgeRestriction { get; set; }
    public double? AverageRating { get; set; }
    public int RatingCount { get; set; }
    public Guid MediaId { get; set; }
    public Guid UserId { get; set; }

    public virtual MediaType? MediaType => null;

    public bool Success;
    public string message;
    public int status;

    public MediaDTO(string title, string description, int releaseYear, Guid mediaId, List<Genre> genres, int ageRestriction, Guid userId)
    {
        this.Title = title;
        this.Description = description;
        this.ReleaseYear = releaseYear;
        this.MediaId = mediaId;
        this.Genres = genres;
        this.AgeRestriction = ageRestriction;
        this.UserId = userId;
    }
    public MediaDTO()
    {
        
    }

}