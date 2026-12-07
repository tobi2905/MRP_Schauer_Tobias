using MRP_Schauer.Model;
using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.BusinessLogic;

internal static class GenreCounter
{
    // how often each genre appears in the given media
    public static Dictionary<Genre, int> Count(IEnumerable<Media> mediaList)
    {
        Dictionary<Genre, int> counts = new Dictionary<Genre, int>();

        foreach (Media media in mediaList)
        {
            foreach (Genre genre in media.Genres)
            {
                counts[genre] = counts.GetValueOrDefault(genre) + 1;
            }
        }

        return counts;
    }

    // most frequent genre, on tie first in enum wins
    public static Genre? MostFrequent(IEnumerable<Media> mediaList)
    {
        Dictionary<Genre, int> counts = Count(mediaList);

        if (counts.Count == 0)
        {
            return null;
        }

        return counts
            .OrderByDescending(entry => entry.Value)
            .ThenBy(entry => entry.Key)
            .First()
            .Key;
    }
}