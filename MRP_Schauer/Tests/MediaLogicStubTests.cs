using NSubstitute;
using NUnit.Framework;
using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Data;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Tests;

[TestFixture]
public class MediaLogicStubTests
{
    private IMediaRepository _stubbedRepository = null!; // stub replaces the real MediaRepository
    private MediaLogic _mediaLogic = null!;              // no stub, this is what we test
    private IRatingRepository _ratingRepository = null!;

    private readonly Guid _movieId = Guid.NewGuid();
    private readonly Guid _gameId = Guid.NewGuid();

    [SetUp]
    public void SetUp()
    {
        // arrange: fake data that the stub will return instead of the database
        Movie movie = new Movie { MediaId = _movieId, UserId = Guid.NewGuid(), Title = "Inception", ReleaseYear = 2010 };
        Game game = new Game { MediaId = _gameId, UserId = Guid.NewGuid(), Title = "Zelda", ReleaseYear = 2017 };

        _stubbedRepository = Substitute.For<IMediaRepository>();

        // Stubbed method 1: FetchMediaById - the return value depends on the parameter
        _stubbedRepository.FetchMediaById(_movieId).Returns(movie);
        _stubbedRepository.FetchMediaById(_gameId).Returns(game);

        // Stubbed method 2: FetchMediaByTitle - the return value depends on the parameter
        _stubbedRepository.FetchMediaByTitle("Inception").Returns(movie);

        // Stubbed method 3: GetAllMedia - always returns the same list
        IReadOnlyList<Media> allMedia = new List<Media> { movie, game };
        _stubbedRepository.GetAllMedia().Returns(allMedia);

        // Any call with other parameters returns null (NSubstitute default)

        _ratingRepository = Substitute.For<IRatingRepository>();
        _ratingRepository.FetchRatingsByMedia(Arg.Any<Guid>()).Returns(new List<Rating>());
        _ratingRepository.GetAllRatings().Returns(new List<Rating>());
        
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
}