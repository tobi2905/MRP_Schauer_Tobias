using System.Net;
using System.Text;
using System.Text.Json;
using MRP_Schauer.BusinessLogic;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Presentation;

using MRP_Schauer.Presentation.Controllers;

internal sealed class API
{
    private readonly List<Controller> _controllers;
    private readonly AuthService _authService;
    private readonly HttpListener _listener = new HttpListener();
    private readonly string Url;

    public API(string url, AuthService authService, List<Controller> controllers)
    {
        _listener.Prefixes.Add(url);
        Url = url;
        _authService = authService;
        _controllers = controllers;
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
            .ToLower()
            .Split('/', StringSplitOptions.RemoveEmptyEntries);
 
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
        
        // "?genre=action&type=game" -> { genre: action, type: game }
        Dictionary<string, string> query = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (string? key in request.QueryString.AllKeys)
        {
            if (key != null)
            {
                query[key] = request.QueryString[key] ?? "";
            }
        }
        // pass to controller
        RequestContext context = new RequestContext(
            request.HttpMethod,
            parts.Skip(1).ToArray(),
            body,
            userId,
            token,
            query);

        return controller.HandleRequest(context);
    }
 
    private void SendResponse(HttpListenerResponse response, ApiResponseDTO apiResponse)
    {
        string json = JsonSerializer.Serialize(apiResponse, ApiJson.Options);
        byte[] buffer = Encoding.UTF8.GetBytes(json);
 
        response.StatusCode = apiResponse.Status;
        response.ContentType = "application/json";
        response.ContentLength64 = buffer.Length;
        response.OutputStream.Write(buffer, 0, buffer.Length);
        response.OutputStream.Close();
    }
}