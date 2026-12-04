using System.Text.Encodings.Web;
using System.Text.Json;
using SteamGameParser.ParserCore.DataClass;
using SteamGameParser.ParserCore.PathService;

namespace SteamGameParser.ParserCore;

public class GameParserLogic
{
    private readonly HttpClient _client = new();
    private const int RateLimit = 3;
    private const int IntervalMs = 1000;
    private const int SavedLastAppIdInterval = 100;

    public async Task StartParsing()
    {
        var appIdList = File.OpenRead(PathManager.GetFilePath(FileType.AppIdListFile));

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

        (string path, bool isTemp) = PathManager.GetAppInfoFilePath(FileType.AppsInfoFile);

        int lastAppId = StartParserId();
        int savedLastAppId = 0;
        
        try
        {
            using (var fileStream = File.Create(path))
            using (var writer = new Utf8JsonWriter(fileStream, new JsonWriterOptions { Indented = true }))
            {
                writer.WriteStartArray();

                foreach (var app in appArray)
                {
                    int rate = 0;
                    bool isCompleted = false;
                    savedLastAppId++;

                    var appId = app.GetProperty("appid").GetInt32();
                    var appName = app.GetProperty("name").GetString();
                    Console.WriteLine("-------------------------------------------------------------");
                    Console.WriteLine($"Parsing {appName} ({appId}); Rate {rate}");

                    if (appId < lastAppId)
                    {
                        Console.WriteLine("Game info is already");
                        continue;
                    }

                    lastAppId = appId;

                    while (rate < RateLimit && !isCompleted)
                    {
                        var apiUrl = ApiUrlBuilder.GetSteamAppIdUrl(SteamApiType.GameInfo, appId);
                        var json = await _client.GetStreamAsync(apiUrl);

                        var jsonOptions = new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true,
                            WriteIndented = true,
                            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                        };

                        var gameInfo = await JsonSerializer.DeserializeAsync<GameContextResponse>(json, jsonOptions);

                        if (gameInfo is not { IsSuccess: true })
                        {
                            rate++;
                            Console.WriteLine($"Parsing retreat in {appId}");
                            Console.WriteLine($"Error: {gameInfo?.Error}. Status code: {gameInfo?.StatusCode}");
                            await Task.Delay(IntervalMs);
                            continue;
                        }

                        JsonSerializer.Serialize(writer, gameInfo, jsonOptions);

                        if (writer.BytesPending > 64 * 1024)
                        {
                            await writer.FlushAsync();
                        }

                        isCompleted = true;
                        Console.WriteLine($"Parsing {appName} completed");
                        await Task.Delay(IntervalMs);
                    }

                    if (savedLastAppId % SavedLastAppIdInterval == 0)
                    {
                        SaveLastAppId(lastAppId);
                    }
                }

                writer.WriteEndArray();
                await writer.FlushAsync();
            }

            if (isTemp)
                OverwriteFile(path, PathManager.GetFilePath(FileType.AppsInfoFile));

            SaveLastAppId(lastAppId);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            
            if (isTemp)
                OverwriteFile(path, PathManager.GetFilePath(FileType.AppsInfoFile));

            SaveLastAppId(lastAppId);
            
            throw ;
        }
    }

    private int StartParserId()
    {
        var filePath = PathManager.GetFilePath(FileType.LastAppIdFile);

        if (!File.Exists(filePath))
        {
            Console.WriteLine("File with last appId not found");
            return 0;
        }
        
        var json = File.ReadAllText(filePath);
        
        var lastAppid =
            JsonSerializer.Deserialize<LastAppIdInfo>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        
        if (lastAppid == null)
        {
            Console.WriteLine("Last appId info is null");
            return 0;
        }

        return lastAppid.LastAppId;
    }

    private void OverwriteFile(string tempPath, string targetPath)
    {
        File.Move(tempPath, targetPath, overwrite: true);
    }

    private void SaveLastAppId(int lastAppid)
    {
        var lastAppIdInfo = new LastAppIdInfo(lastAppid);
        var jsonLastId = JsonSerializer.Serialize(lastAppIdInfo,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true, WriteIndented = true });
        File.WriteAllText(PathManager.GetFilePath(FileType.LastAppIdFile), jsonLastId);
    }
}