using System.Text.Json.Serialization;

namespace SteamGameParser.ParserCore.DataClass;

public abstract class BaseRootElement
{
    [JsonPropertyName("isSuccess")]
    public bool IsSuccess { get; set; } = true;
    [JsonPropertyName("error")]
    public string? Error { get; set; } = "No errors";
    [JsonPropertyName("statusCode")]
    public int StatusCode { get; set; } = 200;
}