using System.Net;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Presentation.Controllers;

internal abstract class Controller
{
    public string EndpointName;

    protected Controller(string endpointName)
    {
        EndpointName = endpointName;
    }
    
    protected static ApiResponseDTO Ok(object? content, string message = "OK")
    {
        return new ApiResponseDTO(200, true, message, content ?? "");
    }

    protected static ApiResponseDTO Created(object content, string message = "Created")
    {
        return new ApiResponseDTO(201, true, message, content);
    }

    protected static ApiResponseDTO Error(int status, string message)
    {
        return new ApiResponseDTO(status, false, message, "");
    }

    protected static ApiResponseDTO NotFound()
    {
        return Error(404, "Endpoint not found");
    }

    protected static ApiResponseDTO Unauthorized()
    {
        return Error(401, "Not logged in or token expired");
    }
    
    
    public abstract ApiResponseDTO HandleRequest(RequestContext context);

    
    protected static ApiResponseDTO ToResponse(MediaDTO result, int successStatus = 200, string successMessage = "OK")
    {
        if (result.Success)
        {
            return new ApiResponseDTO(successStatus, true, successMessage, result);
        }

        int status = result.status == 0 ? 400 : result.status;
        return Error(status, result.message ?? "Request failed");
    }
  
}