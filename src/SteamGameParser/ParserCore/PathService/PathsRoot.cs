using System.Text.Json.Serialization;

namespace SteamGameParser.ParserCore.PathService;

public class PathsRoot
{
    [JsonPropertyName("data")]
    public PathsData? PathsInfoResponse { get; set; }
}

public class PathsData
{
    [JsonPropertyName("paths")]
    public List<Path> Paths { get; set; } = new List<Path>();
}

public class Path
{
    [JsonPropertyName("path_type")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public FileType FileType { get; set; }
    
    [JsonPropertyName("path")]
    public string FilePath { get; set; } = string.Empty;
}
