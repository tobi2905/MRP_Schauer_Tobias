namespace MRP_Schauer.BusinessLogic;

using Model.DTOs;
using Data;
using Model;

internal class MediaLogic
{
    private MediaRepository _dbAccess = new MediaRepository();

    public MediaDTO GetMediaById(Guid mediaId)
    {
        Media? targetMedia = _dbAccess.FetchMediaById(mediaId);
        if (targetMedia == null)
        {
            return new MediaDTO("", "", 0);
        }

        MediaDTO returnMediaDto = new MediaDTO(targetMedia.GetTitle(), targetMedia.GetDescription(),
            targetMedia.GetReleaseYear());
        return returnMediaDto;
    }

    public MediaDTO GetMediaByTitle(string title)
    {
        Media? targetMedia = _dbAccess.FetchMediaByTitle(title);
        if (targetMedia == null)
        {
            return new MediaDTO("", "", 0);
        }

        MediaDTO returnMediaDto = new MediaDTO(targetMedia.GetTitle(), targetMedia.GetDescription(),
            targetMedia.GetReleaseYear());
        return returnMediaDto;
    }

    public List<MediaDTO> GetAllMedia()
    {
        List<Media> fetchedList = _dbAccess.GetAllMedia();
        List<MediaDTO> convertedList = new List<MediaDTO>();
        if (fetchedList.Count != 0)
        {
            foreach (Media m in fetchedList)
            {
                convertedList.Add(new MediaDTO(m.GetTitle(), m.GetDescription(), m.GetReleaseYear()));
            }
        }

        return convertedList;
    }
}