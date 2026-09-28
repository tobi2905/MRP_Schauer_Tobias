namespace MRP_Schauer.Presentation;

using MRP_Schauer.Presentation.Controllers;

internal class API
{
    private List<Controller> _controllers = new List<Controller>();

    public API()
    {
        _controllers.Add(new MediaController());

        foreach (Controller e in _controllers)
        {
            e.run_endpoint();
        }
    }
}