using MRP_Schauer.Presentation.Controllers.Interfaces;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Presentation.Controllers;

internal class RatingController : Controller, IGet<RatingDTO>, IPut, IDelete, IUpdate
{
    public RatingController() : base("Rating")
    {
        
    }

    public override void run_endpoint()
    {
        Console.WriteLine(this._endpointName+ " is running... ");
    }

    public RatingDTO GetById(Guid id)
    {
        return new RatingDTO();
    }
    
    public RatingDTO GetByName(string name)
    {
        return new RatingDTO();
    }

    public List<RatingDTO> GetAll()
    {
        return new List<RatingDTO>();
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