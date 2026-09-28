namespace MRP_Schauer.Model.DTOs;

internal class MediaDTO
{
    private string _title;
    private string _description;
    private int _releaseYear;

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

    public MediaDTO(string title, string description, int releaseYear)
    {
        this._title = title;
        this._description = description;
        this._releaseYear = releaseYear;
    }
}