using System.Text.Json.Serialization;

namespace SteamGameParser.ParserCore.PathService;

public class PathsInfoRoot
{
    [JsonPropertyName("data")]
    public PathsInfoResponse? PathsInfoResponse { get; set; }
}

public class PathsInfoResponse
{
    [JsonPropertyName("paths")]
    public Paths? Paths { get; set; }
}

public class Paths
{
    [JsonPropertyName("path_game_info")]
    public string? GameInfoPath { get; set; }
    [JsonPropertyName("path_game_info_temp")]
    public string? GameInfoTempPath { get; set; }
    [JsonPropertyName("path_game_app_id_list")]
    public string? GameAppIdArrayPath { get; set; }
    [JsonPropertyName("path_game_app_id_last")]
    public string? GameLastAppIdPath { get; set; }
}