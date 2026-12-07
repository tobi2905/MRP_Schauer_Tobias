namespace MRP_Schauer.Presentation;

internal sealed class RequestContext
{
    public string Method { get; set; }
    public string[] PathParts{ get; set; }
    public string Body{ get; set; }
    public Guid? UserId{ get; set; }
    public string? Token{ get; set; }
    public Dictionary<string, string> Query { get; set; }

    public RequestContext(string method, string[] pathParts, string body, Guid? userId, string? token, Dictionary<string, string> query)
    {
        Method = method;
        PathParts = pathParts;
        Body = body;
        UserId = userId;
        Token = token;
        Query = query;
    }
}