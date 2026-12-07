using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Presentation.Controllers;

internal sealed class MediaController : Controller
{
    private MediaLogic _mediaLogic = new MediaLogic();

    public MediaController() : base("Media")
    {
    }

    public override void run_endpoint()
    {
   
        var one = GetAll();
        var two = GetById("aaaaaaaa-0000-0000-0000-000000000002");
        var three = GetByName("Inception");
        var four = GetUserMedia("22222222-2222-2222-2222-222222222222");
    }
    
    //   GET /media                  -> GetAll
    //   GET /media/{id}             -> GetById
    //   GET /media/user/{id}        -> Get Media Created By User
    //   GET    /media/name/{title}  -> GetByName
    //   POST   /media/movie         -> Create body: MovieDTO
    //   POST   /media/tvshow        -> Create body: TvShowDTO
    //   POST   /media/game          -> Create body: GameDTO
    //   DELETE /media/{id}          -> DeleteMedia
    //   PUT /media/movie/{id}       -> update: id=update this media, body:movieDTO
    //   PUT /media/tvshow/{id}      -> update: id=update this media, body:tvshowDTO
    //   PUT /media/game/{id}        -> update: id=update this media, body:GameDTO

    
    public override ApiResponseDTO HandleRequest(RequestContext context)
    {
        string method = context.Method;
        string[] path = context.PathParts;

        if (method == "GET" && path.Length == 0) return GetAll();
        if (method == "GET" && path.Length == 1) return GetById(path[0]);
        if (method == "GET" && path.Length == 2 && path[0] == "name") return GetByName(Uri.UnescapeDataString(path[1]));
        if (method == "GET" && path.Length == 2 && path[0] == "user") return GetUserMedia(path[1]);

        if (context.UserId is not Guid userId) return Unauthorized();

        if (method == "POST" && path.Length == 1) return Create(path[0], context.Body, userId);
        if (method == "PUT" && path.Length == 2) return Update(path[0], path[1], context.Body, userId);
        if (method == "DELETE" && path.Length == 1) return DeleteById(path[0], userId);

        return NotFound();
    }

    private ApiResponseDTO GetById(string idText)
    {
        if (!Guid.TryParse(idText, out Guid mediaId))
        {
            return Error(400, "Invalid media id");
        }

        return ToResponse(_mediaLogic.GetMediaById(mediaId));
        
    }

    private ApiResponseDTO GetByName(string name)
    {
        return ToResponse(_mediaLogic.GetMediaByTitle(name));
    }

    private ApiResponseDTO GetAll()
    {        
        return Ok(_mediaLogic.GetAllMedia());
    }
    
    private ApiResponseDTO GetUserMedia(string userIdText)
    {
        if (!Guid.TryParse(userIdText, out Guid userId))
        {
            return Error(400, "Invalid user id");
        }

        return Ok(_mediaLogic.GetUserMediaById(userId));
    }

    private ApiResponseDTO Create(string mediaType, string body, Guid userId)
    {
        if (!MediaDtoReader.TryRead(mediaType, body, out MediaDTO? media, out ApiResponseDTO? error))
        {
            return error;
        }

        media.UserId = userId;
        return ToResponse(_mediaLogic.CreateMedia(media), 201, "Created");
        
    }

    
    private ApiResponseDTO DeleteById(string id, Guid referencedUserId)
    {
        if (!Guid.TryParse(id, out Guid mediaId))
        {
            return Error(400,"Invalid media id");
        }
        
 
        bool deleted = _mediaLogic.DeleteMedia(mediaId, referencedUserId);
        if (!deleted)
        {
            return Error(404,"Media not found or not allowed");
        }
 
        return new ApiResponseDTO(200, true,"Deleted","");
    }

    private ApiResponseDTO Update(string mediaType, string idText, string body, Guid userId)
    {
        if (!Guid.TryParse(idText, out Guid mediaId))
        {
            return Error(400, "Invalid media id");
        }

        if (!MediaDtoReader.TryRead(mediaType, body, out MediaDTO? media, out ApiResponseDTO? error))
        {
            return error;
        }

        media.MediaId = mediaId;
        return ToResponse(_mediaLogic.UpdateMedia(media, mediaId, userId), 200, "Updated");
    }
    
    private static ApiResponseDTO ToResponse(MediaDTO result, int successStatus = 200, string successMessage = "OK")
    {
        if (result.Success)
        {
            return new ApiResponseDTO(successStatus, true, successMessage, result);
        }

        int status = result.status == 0 ? 400 : result.status;
        return Error(status, result.message ?? "Request failed");
    }
    
}