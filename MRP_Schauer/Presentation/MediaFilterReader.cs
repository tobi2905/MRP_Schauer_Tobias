using System.Globalization;
using MRP_Schauer.Model.DTOs;
using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Presentation;

internal static class MediaFilterReader
{
    private static readonly string[] SortOptions = { "title", "year", "rating" };

    public static bool TryRead(Dictionary<string, string> query, out MediaFilterDTO filter, out ApiResponseDTO? error)
    {
        filter = new MediaFilterDTO();
        error = null;

        if (query.TryGetValue("title", out string? title) && !string.IsNullOrWhiteSpace(title))
        {
            filter.Title = title.Trim();
        }

        if (query.TryGetValue("genre", out string? genreText))
        {
            if (!Enum.TryParse(genreText, true, out Genre genre) || !Enum.IsDefined(genre))
            {
                return Invalid("Unknown genre", out error);
            }
            filter.Genre = genre;
        }

        if (query.TryGetValue("type", out string? typeText))
        {
            if (!Enum.TryParse(typeText, true, out MediaType type) || !Enum.IsDefined(type))
            {
                return Invalid("Unknown type, use movie, tvshow or game", out error);
            }
            filter.Type = type;
        }

        if (query.TryGetValue("ageRestriction", out string? ageText))
        {
            if (!int.TryParse(ageText, out int age) || age < 0 || age > 18)
            {
                return Invalid("ageRestriction must be a number between 0 and 18", out error);
            }
            filter.AgeRestriction = age;
        }

        if (query.TryGetValue("minRating", out string? ratingText))
        {
            // InvariantCulture so "4.5" works on a German system too
            if (!double.TryParse(ratingText, NumberStyles.Float, CultureInfo.InvariantCulture, out double minRating)
                || minRating < 1 || minRating > 5)
            {
                return Invalid("minRating must be a number between 1 and 5", out error);
            }
            filter.MinRating = minRating;
        }

        if (query.TryGetValue("sortBy", out string? sortBy))
        {
            sortBy = sortBy.ToLower();
            if (!SortOptions.Contains(sortBy))
            {
                return Invalid("sortBy must be title, year or rating", out error);
            }
            filter.SortBy = sortBy;
        }

        return true;
    }

    private static bool Invalid(string message, out ApiResponseDTO error)
    {
        error = new ApiResponseDTO(400, false, message, "");
        return false;
    }
}