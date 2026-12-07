using MRP_Schauer.Data;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;
using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.BusinessLogic;

internal sealed class RecommendationLogic
{
    private const int MinLikedScore = 4;       // rated 4 or 5 = liked
    private const int MaxRecommendations = 5;
    private const int GenreWeight = 2;         // genre matches count more than type
    private const int TypeWeight = 1;

    private readonly IRatingRepository _ratingAccess;
    private readonly IMediaRepository _mediaAccess;
    private readonly MediaLogic _mediaLogic;

    public RecommendationLogic(IRatingRepository ratingRepository, IMediaRepository mediaRepository, MediaLogic mediaLogic)
    {
        _ratingAccess = ratingRepository;
        _mediaAccess = mediaRepository;
        _mediaLogic = mediaLogic;
    }

    public List<MediaDTO> GetRecommendations(Guid userId)
    {
        IReadOnlyList<Rating> userRatings = _ratingAccess.FetchRatingsByUser(userId);
        HashSet<Guid> ratedMediaIds = userRatings.Select(r => r.MediaId).ToHashSet();

        // candidates: everything the user has not rated and not created
        List<MediaDTO> candidates = _mediaLogic.GetAllMedia()
            .Where(m => !ratedMediaIds.Contains(m.MediaId) && m.UserId != userId)
            .ToList();

        List<Guid> likedMediaIds = userRatings
            .Where(r => r.Score >= MinLikedScore)
            .Select(r => r.MediaId)
            .ToList();

        if (likedMediaIds.Count == 0)
        {
            return MostPopular(candidates); // no preferences known yet
        }

        IReadOnlyList<Media> likedMedia = _mediaAccess.FetchMediaByIds(likedMediaIds);
        Dictionary<Genre, int> genreCounts = GenreCounter.Count(likedMedia);
        Dictionary<MediaType, int> typeCounts = CountTypes(likedMedia);

        List<(MediaDTO Media, int Score)> scored = new List<(MediaDTO Media, int Score)>();
        foreach (MediaDTO candidate in candidates)
        {
            int score = CalculateScore(candidate, genreCounts, typeCounts);
            if (score > 0)
            {
                scored.Add((candidate, score));
            }
        }

        if (scored.Count == 0)
        {
            return MostPopular(candidates); // nothing similar found
        }

        return scored
            .OrderByDescending(s => s.Score)
            .ThenByDescending(s => s.Media.AverageRating ?? 0)
            .ThenBy(s => s.Media.Title)
            .Take(MaxRecommendations)
            .Select(s => s.Media)
            .ToList();
    }

    // similarity of one candidate to the media the user liked
    internal static int CalculateScore(MediaDTO candidate, Dictionary<Genre, int> genreCounts, Dictionary<MediaType, int> typeCounts)
    {
        int score = 0;

        foreach (Genre genre in candidate.Genres)
        {
            score += genreCounts.GetValueOrDefault(genre) * GenreWeight;
        }

        if (candidate.MediaType is MediaType type)
        {
            score += typeCounts.GetValueOrDefault(type) * TypeWeight;
        }

        return score;
    }

    private static List<MediaDTO> MostPopular(List<MediaDTO> candidates)
    {
        return candidates
            .Where(m => m.AverageRating != null)
            .OrderByDescending(m => m.AverageRating)
            .ThenByDescending(m => m.RatingCount)
            .Take(MaxRecommendations)
            .ToList();
    }

    private static Dictionary<MediaType, int> CountTypes(IEnumerable<Media> mediaList)
    {
        Dictionary<MediaType, int> counts = new Dictionary<MediaType, int>();

        foreach (Media media in mediaList)
        {
            MediaType type = media switch
            {
                Movie  => MediaType.MOVIE,
                TvShow => MediaType.TVSHOW,
                _      => MediaType.GAME
            };
            counts[type] = counts.GetValueOrDefault(type) + 1;
        }

        return counts;
    }
}