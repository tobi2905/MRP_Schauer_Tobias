namespace MRP_Schauer.Data;

using Model;

internal class MediaRepository
{
    private TestData _testData;

    public MediaRepository()
    {
        _testData = new TestData();
    }

    public Media? FetchMediaById(Guid mediaId)
    {
        Media? value = _testData.MediaList.FirstOrDefault(item => item.GetId() == mediaId);
        return value;
    }

    public Media? FetchMediaByTitle(string title)
    {
        Media? value = _testData.MediaList.FirstOrDefault(item => item.GetTitle() == title);
        return value;
    }

    public List<Media> GetAllMedia()
    {
        return _testData.MediaList;
    }
}