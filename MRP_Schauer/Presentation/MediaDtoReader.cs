using System.Text.Json;
using MRP_Schauer.Model.DTOs;

namespace MRP_Schauer.Presentation;

internal static class MediaDtoReader
{
    public static bool TryRead(
        string mediaType,
        string body,
        out MediaDTO? dto,
        out ApiResponseDTO? error)
    {
        dto = null;
        error = null;

        Type? dtoType = mediaType switch
        {
            "movie"  => typeof(MovieDTO),
            "tvshow" => typeof(TvShowDTO),
            "game"   => typeof(GameDTO),
            _        => null
        };

        if (dtoType == null)
        {
            error = new ApiResponseDTO(404, false, "Unknown media type", "");
            return false;
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            error = new ApiResponseDTO(400, false, "Body is empty", "");
            return false;
        }

        try
        {
            dto = JsonSerializer.Deserialize(body, dtoType, ApiJson.Options) as MediaDTO;
        }
        catch (JsonException)
        {
            error = new ApiResponseDTO(400, false, "Invalid JSON", "");
            return false;
        }

        if (dto == null)
        {
            error = new ApiResponseDTO(400, false, "Body is empty", "");
            return false;
        }

        return true;
    }
}