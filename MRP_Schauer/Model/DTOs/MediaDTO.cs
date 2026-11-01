using System.Text.Json;
using System.Text.Json.Serialization;
using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model.DTOs;

internal class MediaDTO
{
    public string Title { get; set; }
    public string Description { get; set; }
    public int ReleaseYear { get; set; }
    public Genre Genre { get; set; }
    public Guid MediaId { get; set; }
    public Guid UserId { get; set; }
    
    public MediaType MediaType { get; set; }
    
    public int Runtime { get; set; }
    public Platform Platform { get; set; }
    public int EpisodeCount { get; set; }
    
    public bool Success;
    public string message;
    public int status;

    public MediaDTO(string title, string description, int releaseYear, Guid mediaId, Genre genre, Guid userId)
    {
        this.Title = title;
        this.Description = description;
        this.ReleaseYear = releaseYear;
        this.MediaId = mediaId;
        this.Genre = genre;
        this.UserId = userId;
    }

    public MediaDTO()
    {
        
    }

}