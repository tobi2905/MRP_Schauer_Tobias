using NSubstitute;
using NUnit.Framework;
using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Data;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;
using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Tests;

[TestFixture]
public class MediaLogicStubTests
{
   private IMediaRepository _stubbedRepository = null!; // stub replaces the real MediaRepository
private IRatingRepository _ratingRepository = null!; // stub replaces the real RatingRepository
private MediaLogic _mediaLogic = null!;              // no stub, this is what we test

private readonly Guid _movieId = Guid.NewGuid();
private readonly Guid _gameId = Guid.NewGuid();

[SetUp]
public void SetUp()
{
    // arrange: fake data that the stubs will return instead of the database
    Movie movie = new Movie
    {
        MediaId = _movieId, UserId = Guid.NewGuid(), Title = "Inception", ReleaseYear = 2010,
        Genres = new List<Genre> { Genre.SCIFI, Genre.ACTION }, AgeRestriction = 12
    };
    Game game = new Game
    {
        MediaId = _gameId, UserId = Guid.NewGuid(), Title = "Zelda", ReleaseYear = 2017,
        Genres = new List<Genre> { Genre.FANTASY, Genre.ADVENTURE }, AgeRestriction = 6
    };

    _stubbedRepository = Substitute.For<IMediaRepository>();

    // Stubbed method 1: FetchMediaById - the return value depends on the parameter
    _stubbedRepository.FetchMediaById(_movieId).Returns(movie);
    _stubbedRepository.FetchMediaById(_gameId).Returns(game);

    // Stubbed method 2: FetchMediaByTitle - the return value depends on the parameter
    _stubbedRepository.FetchMediaByTitle("Inception").Returns(movie);

    // Stubbed method 3: GetAllMedia - always returns the same list
    IReadOnlyList<Media> allMedia = new List<Media> { movie, game };
    _stubbedRepository.GetAllMedia().Returns(allMedia);

    // ratings: Inception 5 + 4 (average 4.5), Zelda 2
    List<Rating> movieRatings = new List<Rating>
    {
        new Rating { MediaId = _movieId, Score = 5 },
        new Rating { MediaId = _movieId, Score = 4 }
    };
    List<Rating> allRatings = new List<Rating>
    {
        movieRatings[0],
        movieRatings[1],
        new Rating { MediaId = _gameId, Score = 2 }
    };

    _ratingRepository = Substitute.For<IRatingRepository>();
    _ratingRepository.FetchRatingsByMedia(Arg.Any<Guid>()).Returns(new List<Rating>()); // default: no ratings
    _ratingRepository.FetchRatingsByMedia(_movieId).Returns(movieRatings);             // more specific, wins
    _ratingRepository.GetAllRatings().Returns(allRatings);

    _mediaLogic = new MediaLogic(_stubbedRepository, _ratingRepository);
}

    // Different ids give different results: a movie id gives a MovieDTO, a game id gives a GameDTO
    [Test]
    public void GetMediaById_DifferentIds_ReturnsMatchingMediaType()
    {
        // act
        MediaDTO movieResult = _mediaLogic.GetMediaById(_movieId);
        MediaDTO gameResult = _mediaLogic.GetMediaById(_gameId);

        // assert
        Assert.That(movieResult, Is.TypeOf<MovieDTO>());
        Assert.That(movieResult.Title, Is.EqualTo("Inception"));
        Assert.That(gameResult, Is.TypeOf<GameDTO>());
        Assert.That(gameResult.Title, Is.EqualTo("Zelda"));
    }

    // An id the stub doesn't know returns null, so the logic must report a failure
    [Test]
    public void GetMediaById_UnknownId_ReturnsFailed()
    {
        // act
        MediaDTO result = _mediaLogic.GetMediaById(Guid.NewGuid());

        // assert
        Assert.That(result.Success, Is.False);
    }

    // A known title is found, an unknown title is not
    [Test]
    public void GetMediaByTitle_KnownAndUnknownTitle_ReturnsCorrectResult()
    {
        // act
        MediaDTO found = _mediaLogic.GetMediaByTitle("Inception");
        MediaDTO notFound = _mediaLogic.GetMediaByTitle("Titanic");

        // assert
        Assert.That(found.Success, Is.True);
        Assert.That(found.Title, Is.EqualTo("Inception"));
        Assert.That(notFound.Success, Is.False);
    }

    // All media from the stub are converted to DTOs
    [Test]
    public void GetAllMedia_ReturnsAllMediaAsDtos()
    {
        // act
        List<MediaDTO> result = _mediaLogic.GetAllMedia();

        // assert
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result[0], Is.TypeOf<MovieDTO>());
        Assert.That(result[1], Is.TypeOf<GameDTO>());
    }
    
    // Average and count are calculated from the stubbed ratings: (5 + 4) / 2 = 4.5
[Test]
public void GetMediaById_MediaWithRatings_ReturnsAverageAndCount()
{
    // act
    MediaDTO result = _mediaLogic.GetMediaById(_movieId);

    // assert
    Assert.That(result.AverageRating, Is.EqualTo(4.5));
    Assert.That(result.RatingCount, Is.EqualTo(2));
}

// Only media that contain the genre are returned
[Test]
public void SearchMedia_GenreFilter_ReturnsOnlyMediaWithThatGenre()
{
    // arrange
    MediaFilterDTO filter = new MediaFilterDTO { Genre = Genre.FANTASY };

    // act
    List<MediaDTO> result = _mediaLogic.SearchMedia(filter);

    // assert
    Assert.That(result.Count, Is.EqualTo(1));
    Assert.That(result[0].Title, Is.EqualTo("Zelda"));
}

// Title search finds parts of the title and ignores upper/lower case
[Test]
public void SearchMedia_TitleFilter_IgnoresCase()
{
    // arrange
    MediaFilterDTO filter = new MediaFilterDTO { Title = "INCEP" };

    // act
    List<MediaDTO> result = _mediaLogic.SearchMedia(filter);

    // assert
    Assert.That(result.Count, Is.EqualTo(1));
    Assert.That(result[0].Title, Is.EqualTo("Inception"));
}

// Age 10: Inception (12) is excluded, Zelda (6) is allowed
[Test]
public void SearchMedia_AgeRestriction_ExcludesMediaForOlderAudience()
{
    // arrange
    MediaFilterDTO filter = new MediaFilterDTO { AgeRestriction = 10 };

    // act
    List<MediaDTO> result = _mediaLogic.SearchMedia(filter);

    // assert
    Assert.That(result.Count, Is.EqualTo(1));
    Assert.That(result[0].Title, Is.EqualTo("Zelda"));
}

// Min rating 4: Inception (4.5) stays, Zelda (2.0) is removed
[Test]
public void SearchMedia_MinRating_ExcludesLowerRatedMedia()
{
    // arrange
    MediaFilterDTO filter = new MediaFilterDTO { MinRating = 4 };

    // act
    List<MediaDTO> result = _mediaLogic.SearchMedia(filter);

    // assert
    Assert.That(result.Count, Is.EqualTo(1));
    Assert.That(result[0].Title, Is.EqualTo("Inception"));
}

// Sorting by year puts the newest first (default would be by title = Inception first)
[Test]
public void SearchMedia_SortByYear_ReturnsNewestFirst()
{
    // arrange
    MediaFilterDTO filter = new MediaFilterDTO { SortBy = "year" };

    // act
    List<MediaDTO> result = _mediaLogic.SearchMedia(filter);

    // assert
    Assert.That(result[0].Title, Is.EqualTo("Zelda"));     // 2017
    Assert.That(result[1].Title, Is.EqualTo("Inception")); // 2010
}
}