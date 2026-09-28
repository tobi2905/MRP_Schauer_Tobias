using MRP_Schauer.Presentation.Controllers.Interfaces;

namespace MRP_Schauer.Presentation.Controllers;

internal class UserController : Controller, IPut, IVerifiable
{
    public UserController() : base("User")
    {
        
    }

    public override void run_endpoint()
    {
        Console.WriteLine(this._endpointName+ " is running... ");
    }

    public void Put()
    {
        
    }

    public void Verify()
    {
        
    }
    
}