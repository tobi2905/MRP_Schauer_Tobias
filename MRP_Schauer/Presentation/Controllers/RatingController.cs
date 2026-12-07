using System.Net;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Presentation.Controllers;

internal sealed class RatingController : Controller
{
    public RatingController() : base("Rating")
    {
        
    }

    
    public override void run_endpoint()
    {
    }
    
    
    public override ApiResponseDTO HandleRequest(RequestContext context)
    {
        
 
        return NotFound();
    }

    public ApiResponseDTO GetById(Guid id)
    {
        return new ApiResponseDTO(0, false, "Not implemented", "");
    }
    
    public ApiResponseDTO GetByName(string name)
    {
        return new ApiResponseDTO(0, false, "Not implemented", "");
    }

    public ApiResponseDTO GetAll()
    {
        return new ApiResponseDTO(0, false, "Not implemented", "");
    }

    public ApiResponseDTO DeleteById(Guid id)
    {
        return new ApiResponseDTO(0, false, "Not implemented", "");

    }

    public ApiResponseDTO Put()
    {
        return new ApiResponseDTO(0, false, "Not implemented", "");

    }

    public ApiResponseDTO Update()
    {
        return new ApiResponseDTO(0, false, "Not implemented", "");

    }
}