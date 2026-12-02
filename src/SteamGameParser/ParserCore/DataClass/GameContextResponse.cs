namespace SteamGameParser.ParserCore.DataClass;

using System.Text.Json.Serialization;

public class GameContextResponse
{
    [JsonPropertyName("data")]
    public GameData? Data { get; set; }
    
    [JsonPropertyName("success")]
    public bool Success { get; set; }
}

public class GameData
{
    [JsonPropertyName("steam_appid")]
    public int SteamAppId { get; set; }
    
    [JsonPropertyName("metacritic")]
    public GameMetacritic? Metacritic  { get; set; }
    [JsonPropertyName("price_overview")]
    public PriceOverview? PriceOverview { get; set; }
    [JsonPropertyName("platforms")]
    public Platforms? Platforms { get; set; }
    
    [JsonPropertyName("short_description")]
    public string? ShortDescription { get; set; }
    [JsonPropertyName("header_image")]
    public string? HeaderImage { get; set; }
    
    [JsonPropertyName("categories")]
    public List<Category>? Categories { get; set; }
    
    [JsonPropertyName("genres")]
    public List<Category>? Genres { get; set; }
}

public class GameMetacritic
{
    [JsonPropertyName("score")]
    public int Score { get; set; }
    [JsonPropertyName("url")]
    public string? MetacriticUrl { get; set; }
}

public class PriceOverview
{
    [JsonPropertyName("final_formatted")]
    public string? FinallyPrice { get; set; }
}

public class Platforms
{
    [JsonPropertyName("windows")]
    public bool Windows { get; set; }
    [JsonPropertyName("mac")]
    public bool Mac { get; set; }
    [JsonPropertyName("linux")]
    public bool Linux { get; set; }
}

public class Category
{
    public int Id { get; set; }
    
    [JsonPropertyName("description")]
    public string? Name { get; set; }
}

