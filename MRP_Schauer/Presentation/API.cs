using System.Net;
using System.Text;
using System.Text.Json;
using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Presentation;

using MRP_Schauer.Presentation.Controllers;

internal sealed class API
{
    private List<Controller> _controllers = new List<Controller>();
    private AuthService _authService = new AuthService();

    private HttpListener _listener = new HttpListener();
    private string Url;
    
    public API(string url)
    {
        _listener.Prefixes.Add(url);
        Url = url;
 
        _controllers.Add(new MediaController());
        _controllers.Add(new UserController());
        // _controllers.Add(new RatingController());
        /** Test Artifacts
        foreach (Controller e in _controllers)
        {
            e.run_endpoint();
        }
        **/
    }
    
    public void Start()
    {
        _listener.Start();
        Console.WriteLine("Server running on " + Url);
 
        while (true)
        {
            
            HttpListenerContext context = _listener.GetContext();
 
            Task.Run(() => HandleRequest(context));
        }
    }
    
    private void HandleRequest(HttpListenerContext context)
    {
        ApiResponseDTO response;
        try
        {
            response = Route(context.Request);
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
            response = new ApiResponseDTO(500, false,"Internal server error", "");
        }
 
        SendResponse(context.Response, response);
    }
    
    private ApiResponseDTO Route(HttpListenerRequest request)
    {
        // "/media/123" === ["media", "123"]
        string[] parts = request.Url!.AbsolutePath
            .Trim('/')
            .ToLower()
            .Split('/');
 
        if (parts.Length == 0)
        {
            return new ApiResponseDTO(404, false, "No endpoint given", null);
        }
 
        // find controller
        Controller? controller = null;
        foreach (Controller c in _controllers)
        {
            if (c.EndpointName.ToLower() == parts[0])
            {
                controller = c;
                break;
            }
        }
 
        if (controller == null)
        {
            return new ApiResponseDTO(404, false,"Unknown endpoint","");
        }
        //read body
        string body;
        using (StreamReader reader = new StreamReader(request.InputStream, request.ContentEncoding))
        {
            body = reader.ReadToEnd();
        }
 
        // pass to controller
        string? token = BearerToken.FromRequest(request);
        Guid? userId = _authService.Authenticate(token);

        // pass to controller
        RequestContext context = new RequestContext(
            request.HttpMethod,
            parts.Skip(1).ToArray(),
            body,
            userId,
            token);

        return controller.HandleRequest(context);
    }
 
    private void SendResponse(HttpListenerResponse response, ApiResponseDTO apiResponse)
    {
        string json = JsonSerializer.Serialize(apiResponse);
        byte[] buffer = Encoding.UTF8.GetBytes(json);
 
        response.StatusCode = apiResponse.Status;
        response.ContentType = "application/json";
        response.ContentLength64 = buffer.Length;
        response.OutputStream.Write(buffer, 0, buffer.Length);
        response.OutputStream.Close();
    }
}