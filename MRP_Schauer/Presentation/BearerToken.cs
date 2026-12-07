using System.Net;

namespace MRP_Schauer.Presentation;

internal static class BearerToken
{
    private const string Prefix = "Bearer ";

    public static string? FromRequest(HttpListenerRequest request)
    {
        string? header = request.Headers["Authorization"];

        if (string.IsNullOrEmpty(header) || !header.StartsWith(Prefix))
        {
            return null;
        }

        return header.Substring(Prefix.Length).Trim();
    }
}