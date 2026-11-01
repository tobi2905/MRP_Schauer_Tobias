using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Model;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Presentation.Controllers;

internal class MediaController : Controller
{
    private MediaLogic _mediaLogic = new MediaLogic();
    private UserLogic _userLogic = new UserLogic();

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

    
    public override ApiResponseDTO HandleRequest(string method, string[] pathParts, string body, HttpListenerRequest request)
    {
        if (method == "GET" && pathParts.Length == 0)
        {
            return GetAll();
        }
        if (method == "GET" && pathParts.Length == 1)
        {
            return GetById(pathParts[0]);
        }
        if (method == "GET" && pathParts.Length == 2 && pathParts[0] == "name")
        {
            return GetByName(Uri.UnescapeDataString(pathParts[1]));
        }

        if (method == "GET" && pathParts.Length == 2 && pathParts[0] == "user")
        {
            return GetUserMedia(pathParts[1]);
        }
        
        string? authHeader = request.Headers["Authorization"];
        Guid? userId = _userLogic.Authenticate(authHeader);
        if (userId == null)
        {
            return new ApiResponseDTO(401, false, "Not logged in or token expired", "");
        }
        
        
        if (method == "POST" && pathParts.Length == 1)
        {
            return Create(pathParts[0], body, userId.Value);
        }
        if (method == "DELETE" && pathParts.Length == 1)
        {
            return DeleteById(pathParts[0], userId.Value);
        }

        if (method == "PUT" && pathParts.Length == 2)
        {
            return Update(pathParts[0], pathParts[1], body, userId.Value);
        }
 
        return NotFound();
    }

    private ApiResponseDTO GetById(string idText)
    {
        if (!Guid.TryParse(idText, out Guid mediaId))
        {
            return new ApiResponseDTO(400, false,"Invalid media id", "");
        }
 
        MediaDTO media = _mediaLogic.GetMediaById(mediaId);
        if (!media.Success)
        {
            return new ApiResponseDTO(404, false,"Media not found", "");
        }
        return new ApiResponseDTO(200, true,"OK", media);
    }

    private ApiResponseDTO GetByName(string name)
    {
        MediaDTO media = _mediaLogic.GetMediaByTitle(name);
        if (!media.Success)
        {
            return new ApiResponseDTO(404, false,"Media not found","");
        }
        return new ApiResponseDTO(200, true,"OK", media);
    }

    private ApiResponseDTO GetAll()
    {
        List<MediaDTO> media = _mediaLogic.GetAllMedia();
        return new ApiResponseDTO(200,true, "OK", media);
    }
    private ApiResponseDTO GetUserMedia(string userId)
    {
        if (!Guid.TryParse(userId, out Guid id))
        {
            return new ApiResponseDTO(400, false,"Invalid User id", "");
        }
        List<MediaDTO> media = _mediaLogic.GetUserMediaById(id);
        return new ApiResponseDTO(200,true, "OK", media);
    }

    private ApiResponseDTO Create(string type, string body, Guid referencedUserId)
    {
        JsonSerializerOptions options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        options.Converters.Add(new JsonStringEnumConverter());
        MediaDTO? media;
 
        try
        {
            if (type == "movie")
            {
                media = JsonSerializer.Deserialize<MovieDTO>(body, options);
            }
            else if (type == "tvshow")
            {
                media = JsonSerializer.Deserialize<TvShowDTO>(body, options);
            }
            else if (type == "game")
            {
                media = JsonSerializer.Deserialize<GameDTO>(body, options);
            }
            else
            {
                return NotFound();
            }
        }
        catch (JsonException)
        {
            return new ApiResponseDTO(400, false,"Invalid JSON","");
        }
 
        if (media == null)
        {
            return new ApiResponseDTO(400, false,"Body is empty","");
        }

        media.UserId = referencedUserId;
 
        MediaDTO created = _mediaLogic.CreateMedia(media);
        if (!created.Success)
        {
            return new ApiResponseDTO(400,false, "Invalid media data","");
        }
        return new ApiResponseDTO(201, true,"Created", created);
    }

    
    private ApiResponseDTO DeleteById(string id, Guid referencedUserId)
    {
        if (!Guid.TryParse(id, out Guid mediaId))
        {
            return new ApiResponseDTO(400, false,"Invalid media id","");
        }
        
 
        bool deleted = _mediaLogic.DeleteMedia(mediaId, referencedUserId);
        if (!deleted)
        {
            return new ApiResponseDTO(404, false,"Media not found or not allowed","");
        }
 
        return new ApiResponseDTO(200, true,"Deleted","");
    }

    private ApiResponseDTO Update(string type, string mediaId, string body, Guid referencedUserId)
    {
        JsonSerializerOptions options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        options.Converters.Add(new JsonStringEnumConverter());
        MediaDTO? updatedMedia;
 
        try
        {
            if (type == "movie")
            {
                updatedMedia = JsonSerializer.Deserialize<MovieDTO>(body, options);
            }
            else if (type == "tvshow")
            {
                updatedMedia = JsonSerializer.Deserialize<TvShowDTO>(body, options);
            }
            else if (type == "game")
            {
                updatedMedia = JsonSerializer.Deserialize<GameDTO>(body, options);
            }
            else
            {
                return NotFound();
            }
        }
        catch (JsonException)
        {
            return new ApiResponseDTO(400, false,"Invalid JSON","");
        }
 
        if (updatedMedia == null)
        {
            return new ApiResponseDTO(400, false,"Body is empty","");
        }

        if (!Guid.TryParse(mediaId, out Guid mId))
        {
            return new ApiResponseDTO(400, false,"Invalid media id", "");
        }
        updatedMedia.MediaId = mId;    
        MediaDTO updated = _mediaLogic.UpdateMedia(updatedMedia, mId, referencedUserId);
        if (!updated.Success)
        {
            return new ApiResponseDTO(400,false, "Invalid media data","");
        }
        return new ApiResponseDTO(201, true,"Updated", updated);

    }
    
}