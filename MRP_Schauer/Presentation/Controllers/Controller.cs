namespace MRP_Schauer.Presentation.Controllers;

internal abstract class Controller
{
    protected static string _uri = "http://localhost:8080/";
    protected string _endpointName;

    protected Controller(string endpointName)
    {
        _endpointName = endpointName;
    }

    public abstract void run_endpoint();
}