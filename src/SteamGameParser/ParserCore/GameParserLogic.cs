using System.Text.Json;
using SteamGameParser.ParserCore.DataClass;

namespace SteamGameParser.ParserCore;

public class GameParserLogic 
{
    private readonly HttpClient _client = new();
    private const int RateLimit = 3;
    private const int IntervalMs = 500;
    
    public async Task StartParsing()
    {
        var appIdList = File.OpenRead(PathManager.GetAppIdJson());

        if (appIdList.Length <= 0)
        {
            Console.Error.WriteLine("Failed to load appIdList");
            return;
        }

        var document = await JsonDocument.ParseAsync(appIdList);
        if (!document.RootElement.TryGetProperty("response", out var response))
        {
            Console.Error.WriteLine("Failed to parse response");
            return;
        }
        if (!response.TryGetProperty("apps", out var apps) || apps.ValueKind != JsonValueKind.Array)
        {
            Console.Error.WriteLine("Failed to parse apps");
            return;
        }

        var appArray = apps.EnumerateArray();
        
        await using var fileStream = File.Create(PathManager.GetAppInfoJson());
        await using var writer = new Utf8JsonWriter(fileStream, new JsonWriterOptions{ Indented = false});

        int startId = StartParserId();
        int lastAppId = 0;
        
        writer.WriteStartArray();
        
        foreach (var app in appArray)
        {
            int rate = 0;
            bool isCompleted = false;
            
            while (rate < RateLimit || !isCompleted)
            {
                var appId = app.GetProperty("appId").GetInt32();
                var appName = app.GetProperty("name").GetString();
                
                Console.WriteLine($"Parsing {appName} ({appId})");
                Console.WriteLine($"Rate: {rate}");
                
                lastAppId = appId;

                var apiUrl = ApiUrlBuilder.GetSteamAppIdUrl(SteamApiType.GameInfo, appId);
                var json = await _client.GetStreamAsync(apiUrl);

                var jsonOptions = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
            
                var gameInfo = await JsonSerializer.DeserializeAsync<GameContextResponse>(json, jsonOptions);

                if (gameInfo is not {IsSuccess: false})
                {
                    rate++;
                    await Task.Delay(IntervalMs);
                    continue;
                }
            
                JsonSerializer.Serialize(writer, gameInfo, jsonOptions);
                
                if (writer.BytesPending > 64 * 1024)
                {
                    await writer.FlushAsync();
                }
                
                isCompleted = true;
                Console.WriteLine($"Parsing {appName}:{appId} completed");
                await Task.Delay(IntervalMs);
            }
        }
        
        writer.WriteEndArray();

        var lastAppIdInfo = new LastAppIdInfo(lastAppId);
        var jsonLastId = JsonSerializer.Serialize(lastAppIdInfo, new JsonSerializerOptions{ PropertyNameCaseInsensitive = true, WriteIndented = true});
        await File.WriteAllTextAsync(PathManager.GetLastAppidJson(), jsonLastId);
    }

    private int StartParserId()
    {
        if (!File.Exists(PathManager.GetLastAppidJson()))
            return 0;
        
        var json = File.ReadAllText(PathManager.GetLastAppidJson());
        var lastAppid = JsonSerializer.Deserialize<LastAppIdInfo>(json, new JsonSerializerOptions{ PropertyNameCaseInsensitive = true });

        if (lastAppid == null)
            return 0;

        return lastAppid.LastAppId;
    }
}