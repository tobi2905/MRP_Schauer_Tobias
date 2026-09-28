using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model;

internal class Media
{
    private Guid _mediaId;
    private string _title;
    private string _description;
    private int _releaseYear;
    private Guid _userId;
    private DateTime _createdAt;
    private Genre _genre;

    public Guid GetId()
    {
        return _mediaId;
    }

    public string GetTitle()
    {
        return _title;
    }

    public string GetDescription()
    {
        return _description;
    }

    public int GetReleaseYear()
    {
        return _releaseYear;
    }

    public Media(string title, string description, int releaseYear, Guid userId, Genre genre)
    {
        this._mediaId = Guid.NewGuid();
        this._title = title;
        this._description = description;
        this._releaseYear = releaseYear;
        this._userId = userId;
        this._createdAt = DateTime.UtcNow;
        this._genre = genre;
    }
}