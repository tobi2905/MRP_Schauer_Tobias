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
    
    
    public abstract ApiResponseDTO HandleRequest(string method, string[] pathParts, string body, HttpListenerRequest request);
    
    protected ApiResponseDTO NotFound()
    {
        return new ApiResponseDTO(404, false, "Endpoint not found", "");
    }

    public abstract void run_endpoint();
}