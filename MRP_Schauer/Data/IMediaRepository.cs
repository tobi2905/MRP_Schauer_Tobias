using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Data;

public interface IMediaRepository
{
    internal Media? FetchMediaById(Guid mediaId);
    internal IReadOnlyList<Media>? FetchUserMediaById(Guid userId);
    internal Media? FetchMediaByTitle(string title);
    internal IReadOnlyList<Media> GetAllMedia();
    internal Guid CreateMedia(MediaDTO media);
    internal Guid UpdateMedia(MediaDTO media);
    internal bool DeleteMedia(Guid mediaId);
    internal IReadOnlyList<Media> FetchMediaByIds(IReadOnlyCollection<Guid> mediaIds);


}