using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model;

internal abstract class Media
{
    public Guid MediaId { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public int ReleaseYear { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public Genre Genre { get; set; }


    protected Media(string title, string description, int releaseYear, Guid userId, Genre genre)
    {
        this.MediaId = Guid.NewGuid();
        this.Title = title;
        this.Description = description;
        this.ReleaseYear = releaseYear;
        this.UserId = userId;
        this.CreatedAt = DateTime.UtcNow;
        this.Genre = genre;
    }

    protected Media()
    {
        
    }
}