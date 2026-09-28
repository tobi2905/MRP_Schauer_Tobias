using MRP_Schauer.Presentation.Controllers.Interfaces;
using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Presentation.Controllers;

internal class MediaController : Controller, IGet<MediaDTO>, IDelete, IUpdate, IPut
{
    private MediaLogic _mediaLogic = new MediaLogic();

    public MediaController() : base("Media")
    {
    }

    public override void run_endpoint()
    {
        Console.WriteLine(this._endpointName + " is running... ");
        GetById(Guid.Empty);
        GetByName("Matrix");
        GetAll();
    }

    public MediaDTO GetById(Guid id)
    {
        var fetchedMedia = _mediaLogic.GetMediaById(id);
        Console.WriteLine(fetchedMedia.GetTitle());
        return fetchedMedia;
    }

    public MediaDTO GetByName(string name)
    {
        var fetchedMedia = _mediaLogic.GetMediaByTitle(name);
        Console.WriteLine(fetchedMedia.GetTitle());
        return fetchedMedia;
    }

    public List<MediaDTO> GetAll()
    {
        var fetchedMediaList = _mediaLogic.GetAllMedia();
        foreach (var media in fetchedMediaList)
        {
            Console.WriteLine(media.GetTitle());
        }

        return fetchedMediaList;
    }

    public void DeleteById()
    {
    }

    public void Put()
    {
    }

    public void Update()
    {
    }
}