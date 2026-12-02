using System.Text.Json.Serialization;

namespace SteamGameParser.ParserCore.DataClass;

public class AppShort
{
    [JsonPropertyName("appid")]
    public int AppId { get; set; }

    [JsonPropertyName("name")]
    public string? AppName { get; set; }
}

public class ResponseShort
{
    [JsonPropertyName("apps")]
    public List<AppShort> Apps { get; set; } = new();

    [JsonPropertyName("have_more_results")]
    public bool HaveMoreResults { get; set; }

    [JsonPropertyName("last_appid")]
    public int LastAppId { get; set; }
}

public class RootShort
{
    [JsonPropertyName("response")]
    public ResponseShort? Response { get; set; }
}