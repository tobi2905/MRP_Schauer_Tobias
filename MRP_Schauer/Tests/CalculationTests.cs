using NUnit.Framework;
using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;
using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Tests;

[TestFixture]
public class CalculationTests
{
    // Media without ratings has no average (null instead of 0)
    [Test]
    public void Average_NoScores_ReturnsNull()
    {
        Assert.That(RatingCalculator.Average(new List<int>()), Is.Null);
    }

    // (5 + 4 + 5) / 3 = 4.666... is rounded to 4.67
    [Test]
    public void Average_ThreeScores_RoundsToTwoDecimals()
    {
        Assert.That(RatingCalculator.Average(new List<int> { 5, 4, 5 }), Is.EqualTo(4.67));
    }

    // ACTION appears in two media, the others only once
    [Test]
    public void MostFrequent_GenreInMostMedia_IsReturned()
    {
        // arrange
        List<Media> media = new List<Media>
        {
            new Movie  { Genres = new List<Genre> { Genre.HORROR, Genre.ACTION } },
            new Game   { Genres = new List<Genre> { Genre.ACTION } },
            new TvShow { Genres = new List<Genre> { Genre.DRAMA } }
        };

        // act + assert
        Assert.That(GenreCounter.MostFrequent(media), Is.EqualTo(Genre.ACTION));
    }

    // On a tie the genre that comes first in the enum wins (so the result is always the same)
    [Test]
    public void MostFrequent_Tie_FirstGenreInEnumWins()
    {
        // arrange
        List<Media> media = new List<Media>
        {
            new Movie { Genres = new List<Genre> { Genre.SCIFI } },
            new Game  { Genres = new List<Genre> { Genre.ACTION } }
        };

        // act + assert
        Assert.That(GenreCounter.MostFrequent(media), Is.EqualTo(Genre.ACTION));
    }

    // Genre match counts double (3 x 2 = 6), same media type once (+1) = 7
    [Test]
    public void CalculateScore_GenreAndTypeMatch_ReturnsWeightedScore()
    {
        // arrange
        GameDTO candidate = new GameDTO("Halo", "", 2021, Guid.NewGuid(),
            new List<Genre> { Genre.SCIFI, Genre.ACTION }, 16, Guid.NewGuid(), Platform.XBOX);

        Dictionary<Genre, int> likedGenres = new Dictionary<Genre, int> { [Genre.ACTION] = 3, [Genre.FANTASY] = 2 };
        Dictionary<MediaType, int> likedTypes = new Dictionary<MediaType, int> { [MediaType.GAME] = 1 };

        // act
        int score = RecommendationLogic.CalculateScore(candidate, likedGenres, likedTypes);

        // assert
        Assert.That(score, Is.EqualTo(7));
    }
}