using System.Text.Json;
using SteamGameParser.ParserCore.DataClass;

namespace SteamGameParser.ParserCore;

public class SteamGameParser 
{
    private readonly HttpClient _client = new();
    private const int ResultSaveInterval = 1000;
    private const int IntervalMs = 500;

    private List<GameContextResponse> _gamesInfo = new();
    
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

        for (int i = 0; i < appArray.Count(); i++)
        {
            if (i % ResultSaveInterval == 0)
            {
                SaveResult();
            }

            var arrayElement = appArray.ElementAt(i);
            var appId = arrayElement.GetProperty("appId").GetInt32();
            var appName = arrayElement.GetProperty("name").GetString();

            var apiUrl = ApiUrlBuilder.GetSteamAppIdUrl(SteamApiType.GameInfo, appId);
            var json = await _client.GetStringAsync(apiUrl);
            
            
            
            await Task.Delay(IntervalMs);
        }
    }

    private void SaveResult()
    {
        
    }
}