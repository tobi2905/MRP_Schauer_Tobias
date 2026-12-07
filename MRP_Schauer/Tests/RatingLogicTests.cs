using NSubstitute;
using NUnit.Framework;
using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Data;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Tests;

[TestFixture]
public class RatingLogicTests
{
    private IRatingRepository _ratingRepository = null!;
    private IMediaRepository _mediaRepository = null!;
    private RatingLogic _ratingLogic = null!;

    private readonly Guid _creatorId = Guid.NewGuid();    // created the media
    private readonly Guid _authorId = Guid.NewGuid();     // wrote the rating
    private readonly Guid _otherUserId = Guid.NewGuid();  // anyone else
    private readonly Guid _mediaId = Guid.NewGuid();
    private readonly Guid _ratingId = Guid.NewGuid();

    [SetUp]
    public void SetUp()
    {
        _ratingRepository = Substitute.For<IRatingRepository>();
        _mediaRepository = Substitute.For<IMediaRepository>();

        Movie movie = new Movie { MediaId = _mediaId, UserId = _creatorId, Title = "Inception" };
        _mediaRepository.FetchMediaById(_mediaId).Returns(movie);

        _ratingLogic = new RatingLogic(_ratingRepository, _mediaRepository);
    }

    // helper: the repository returns an existing rating written by _authorId
    private void StubExistingRating(string? comment, bool isConfirmed)
    {
        Rating rating = new Rating
        {
            RatingId = _ratingId, MediaId = _mediaId, UserId = _authorId,
            Score = 4, Comment = comment, IsConfirmed = isConfirmed
        };
        _ratingRepository.FetchRatingById(_ratingId).Returns(rating);
    }

    // Score has to be between 1 and 5
    [Test]
    public void CreateRating_ScoreAboveFive_Returns400AndNeverSaves()
    {
        // act
        RatingDTOOutbound result = _ratingLogic.CreateRating(_mediaId, _authorId, new RatingDTOInbound { Score = 6 });

        // assert
        Assert.That(result.Status, Is.EqualTo(400));
        _ratingRepository.Received(0).CreateRating(Arg.Any<Rating>());
    }

    // Only one rating per user per media
    [Test]
    public void CreateRating_UserAlreadyRated_Returns409AndNeverSaves()
    {
        // arrange
        _ratingRepository.FetchRatingByUserAndMedia(_authorId, _mediaId).Returns(new Rating());

        // act
        RatingDTOOutbound result = _ratingLogic.CreateRating(_mediaId, _authorId, new RatingDTOInbound { Score = 5 });

        // assert
        Assert.That(result.Status, Is.EqualTo(409));
        _ratingRepository.Received(0).CreateRating(Arg.Any<Rating>());
    }

    // A comment from someone else than the creator is saved as not confirmed
    [Test]
    public void CreateRating_CommentByOtherUser_IsSavedUnconfirmed()
    {
        // act
        _ratingLogic.CreateRating(_mediaId, _authorId, new RatingDTOInbound { Score = 5, Comment = "Great" });

        // assert
        _ratingRepository.Received(1).CreateRating(Arg.Is<Rating>(r => r.Comment == "Great" && r.IsConfirmed == false));
    }

    // Only the author can edit a rating
    [Test]
    public void UpdateRating_NotAuthor_Returns403AndNeverUpdates()
    {
        // arrange
        StubExistingRating("Nice", true);

        // act
        RatingDTOOutbound result = _ratingLogic.UpdateRating(_ratingId, _otherUserId, new RatingDTOInbound { Score = 1 });

        // assert
        Assert.That(result.Status, Is.EqualTo(403));
        _ratingRepository.Received(0).UpdateRating(Arg.Any<Rating>());
    }

    // A changed comment has to be confirmed again
    [Test]
    public void UpdateRating_CommentChanged_MustBeConfirmedAgain()
    {
        // arrange
        StubExistingRating("Old comment", true);

        // act
        RatingDTOOutbound result = _ratingLogic.UpdateRating(_ratingId, _authorId, new RatingDTOInbound { Score = 3, Comment = "New comment" });

        // assert
        Assert.That(result.IsConfirmed, Is.False);
        _ratingRepository.Received(1).UpdateRating(Arg.Is<Rating>(r => r.Comment == "New comment" && r.IsConfirmed == false));
    }

    // Only the creator of the media can confirm comments
    [Test]
    public void ConfirmComment_NotMediaCreator_Returns403AndNeverUpdates()
    {
        // arrange
        StubExistingRating("Please confirm", false);

        // act
        RatingDTOOutbound result = _ratingLogic.ConfirmComment(_ratingId, _otherUserId);

        // assert
        Assert.That(result.Status, Is.EqualTo(403));
        _ratingRepository.Received(0).UpdateRating(Arg.Any<Rating>());
    }

    // Unconfirmed comment: author and creator see it, others and anonymous users don't
    [Test]
    public void GetRatingById_UnconfirmedComment_OnlyVisibleForAuthorAndCreator()
    {
        // arrange
        StubExistingRating("Secret comment", false);

        // act
        RatingDTOOutbound authorView = _ratingLogic.GetRatingById(_ratingId, _authorId);
        RatingDTOOutbound creatorView = _ratingLogic.GetRatingById(_ratingId, _creatorId);
        RatingDTOOutbound otherView = _ratingLogic.GetRatingById(_ratingId, _otherUserId);
        RatingDTOOutbound anonymousView = _ratingLogic.GetRatingById(_ratingId, null);

        // assert
        Assert.That(authorView.Comment, Is.EqualTo("Secret comment"));
        Assert.That(creatorView.Comment, Is.EqualTo("Secret comment"));
        Assert.That(otherView.Comment, Is.Null);
        Assert.That(anonymousView.Comment, Is.Null);
    }

    // Users cannot like their own rating
    [Test]
    public void LikeRating_OwnRating_Returns400AndNeverAddsLike()
    {
        // arrange
        StubExistingRating(null, false);

        // act
        RatingDTOOutbound result = _ratingLogic.LikeRating(_ratingId, _authorId);

        // assert
        Assert.That(result.Status, Is.EqualTo(400));
        _ratingRepository.Received(0).AddLike(Arg.Any<Guid>(), Arg.Any<Guid>());
    }
}