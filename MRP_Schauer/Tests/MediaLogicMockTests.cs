using NSubstitute;
using NUnit.Framework;
using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Data;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;
using MRP_Schauer.Model.Enums;

namespace MRP_Schauer.Tests;

[TestFixture]
public class MediaLogicMockTests
{
    private IMediaRepository _mockedRepository = null!; 
    private MediaLogic _mediaLogic = null!;           
    private IRatingRepository _ratingRepository = null!;

    [SetUp]
    public void SetUp()
    {
        //replace real repository with mock repository
        _mockedRepository = Substitute.For<IMediaRepository>();
        _ratingRepository = Substitute.For<IRatingRepository>();
        _ratingRepository.FetchRatingsByMedia(Arg.Any<Guid>()).Returns(new List<Rating>());
        _ratingRepository.GetAllRatings().Returns(new List<Rating>());
        _mediaLogic = new MediaLogic(_mockedRepository, _ratingRepository);
    }

    // User who is not creator must not be able to delete property
    // check that delete was never called
    [Test]
    public void DeleteMedia_UserIsNotCreator_ReturnsFalseAndNeverDeletes()
    {
        Guid mediaId = Guid.NewGuid();
        Guid creatorId = Guid.NewGuid();
        Guid otherUserId = Guid.NewGuid();

        Movie movie = new Movie { MediaId = mediaId, UserId = creatorId, Title = "Inception" };
        _mockedRepository.FetchMediaById(mediaId).Returns(movie);

        // act
        MediaDTO result = _mediaLogic.DeleteMedia(mediaId, otherUserId);

        // assert
        Assert.That(result.Success, Is.False);
        Assert.That(result.status, Is.EqualTo(403));
        _mockedRepository.Received(0).DeleteMedia(Arg.Any<Guid>());
    }
    
    //When repository finds media, getmediabyId returns successful MovieDTO with right Data
    // Check for correct id
    [Test]
    public void GetMediaById_MediaExists_ReturnsSuccessfulMovieDto()
    {
        // arrange
        Guid mediaId = Guid.NewGuid();
        Movie movie = new Movie { MediaId = mediaId, UserId = Guid.NewGuid(), Title = "Inception", ReleaseYear = 2010 };
        _mockedRepository.FetchMediaById(mediaId).Returns(movie);

        // act
        MediaDTO result = _mediaLogic.GetMediaById(mediaId);

        // assert
        Assert.That(result.Success, Is.True);
        Assert.That(result, Is.TypeOf<MovieDTO>());
        Assert.That(result.Title, Is.EqualTo("Inception"));
        _mockedRepository.Received(1).FetchMediaById(mediaId);
    }
    
    // User who is not the creator must not be able to update, update is never called
    [Test]
    public void UpdateMedia_UserIsNotCreator_Returns403AndNeverUpdates()
    {
        // arrange
        Guid mediaId = Guid.NewGuid();
        Movie movie = new Movie { MediaId = mediaId, UserId = Guid.NewGuid(), Title = "Inception" };
        _mockedRepository.FetchMediaById(mediaId).Returns(movie);

        // act
        MediaDTO result = _mediaLogic.UpdateMedia(CreateMovieDto(new List<Genre> { Genre.SCIFI }, 12), mediaId, Guid.NewGuid());

        // assert
        Assert.That(result.Success, Is.False);
        Assert.That(result.status, Is.EqualTo(403));
        _mockedRepository.Received(0).UpdateMedia(Arg.Any<MediaDTO>());
    }

    // Invalid age restriction is rejected before anything is saved
    [Test]
    public void CreateMedia_AgeRestrictionTooHigh_Returns400AndNeverSaves()
    {
        // act
        MediaDTO result = _mediaLogic.CreateMedia(CreateMovieDto(new List<Genre> { Genre.SCIFI }, 21));

        // assert
        Assert.That(result.status, Is.EqualTo(400));
        _mockedRepository.Received(0).CreateMedia(Arg.Any<MediaDTO>());
    }

    // Media needs at least one genre
    [Test]
    public void CreateMedia_WithoutGenres_Returns400AndNeverSaves()
    {
        // act
        MediaDTO result = _mediaLogic.CreateMedia(CreateMovieDto(new List<Genre>(), 12));

        // assert
        Assert.That(result.status, Is.EqualTo(400));
        _mockedRepository.Received(0).CreateMedia(Arg.Any<MediaDTO>());
    }

    // Creator can delete, delete is called exactly once with the right id
    [Test]
    public void DeleteMedia_UserIsCreator_DeletesExactlyOnce()
    {
        // arrange
        Guid mediaId = Guid.NewGuid();
        Guid creatorId = Guid.NewGuid();
        Movie movie = new Movie { MediaId = mediaId, UserId = creatorId, Title = "Inception" };
        _mockedRepository.FetchMediaById(mediaId).Returns(movie);
        _mockedRepository.DeleteMedia(mediaId).Returns(true);

        // act
        MediaDTO result = _mediaLogic.DeleteMedia(mediaId, creatorId);

        // assert
        Assert.That(result.Success, Is.True);
        _mockedRepository.Received(1).DeleteMedia(mediaId);
    }

    private static MovieDTO CreateMovieDto(List<Genre> genres, int ageRestriction)
    {
        return new MovieDTO("Inception", "Dreams", 2010, Guid.Empty, genres, ageRestriction, Guid.NewGuid(), 148);
    }
}