using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Model.DTOs;

internal sealed class MediaFilterDTO
{
    public string? Title { get; set; }
    public Genre? Genre { get; set; }
    public MediaType? Type { get; set; }
    public int? AgeRestriction { get; set; }
    public double? MinRating { get; set; }
    public string SortBy { get; set; } = "title";
}