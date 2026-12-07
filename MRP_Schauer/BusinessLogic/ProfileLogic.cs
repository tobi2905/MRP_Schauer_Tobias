using MRP_Schauer.Data;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;
using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.BusinessLogic;

internal sealed class ProfileLogic
{
    private const int LeaderboardSize = 10;

    private readonly IUserRepository _userAccess;
    private readonly IRatingRepository _ratingAccess;
    private readonly IFavoriteRepository _favoriteAccess;
    private readonly IMediaRepository _mediaAccess;

    public ProfileLogic(IUserRepository userRepository, IRatingRepository ratingRepository,
                        IFavoriteRepository favoriteRepository, IMediaRepository mediaRepository)
    {
        _userAccess = userRepository;
        _ratingAccess = ratingRepository;
        _favoriteAccess = favoriteRepository;
        _mediaAccess = mediaRepository;
    }

    public ProfileDTO GetProfile(Guid userId)
    {
        User? user = _userAccess.FetchUserById(userId);
        if (user == null)
        {
            return Failed(404, "User not found");
        }

        IReadOnlyList<Rating> ratings = _ratingAccess.FetchRatingsByUser(userId);
        List<int> scores = ratings.Select(r => r.Score).ToList();

        ProfileDTO profile = new ProfileDTO();
        profile.UserId = user.UserId;
        profile.Username = user.Username;
        profile.RatingCount = scores.Count;
        profile.AverageScoreGiven = RatingCalculator.Average(scores);
        profile.FavoriteCount = _favoriteAccess.FetchFavoriteMediaIds(userId).Count;
        profile.MediaCreatedCount = (_mediaAccess.FetchUserMediaById(userId) ?? new List<Media>()).Count;
        profile.FavoriteGenre = FindFavoriteGenre(ratings);

        return profile;
    }

    // most active users = most ratings, on a tie sorted by username
    public List<LeaderboardEntryDTO> GetLeaderboard()
    {
        IReadOnlyList<User> users = _userAccess.GetAllUsers();
        IReadOnlyList<Rating> ratings = _ratingAccess.GetAllRatings();

        List<LeaderboardEntryDTO> entries = new List<LeaderboardEntryDTO>();

        foreach (User user in users)
        {
            int ratingCount = ratings.Count(r => r.UserId == user.UserId);
            if (ratingCount == 0)
            {
                continue; // users without ratings are not on the leaderboard
            }

            LeaderboardEntryDTO entry = new LeaderboardEntryDTO();
            entry.UserId = user.UserId;
            entry.Username = user.Username;
            entry.RatingCount = ratingCount;
            entries.Add(entry);
        }

        List<LeaderboardEntryDTO> sorted = entries
            .OrderByDescending(e => e.RatingCount)
            .ThenBy(e => e.Username)
            .Take(LeaderboardSize)
            .ToList();

        for (int i = 0; i < sorted.Count; i++)
        {
            sorted[i].Rank = i + 1;
        }

        return sorted;
    }

    private Genre? FindFavoriteGenre(IReadOnlyList<Rating> ratings)
    {
        if (ratings.Count == 0)
        {
            return null;
        }

        List<Guid> ratedMediaIds = ratings.Select(r => r.MediaId).ToList();
        IReadOnlyList<Media> ratedMedia = _mediaAccess.FetchMediaByIds(ratedMediaIds);

        return GenreCounter.MostFrequent(ratedMedia);
    }

    private ProfileDTO Failed(int status, string message)
    {
        ProfileDTO failed = new ProfileDTO();
        failed.Success = false;
        failed.Status = status;
        failed.Message = message;
        return failed;
    }
}