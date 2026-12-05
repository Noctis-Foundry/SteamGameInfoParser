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
    private const int SavedLastIdInterval = 100;
    private const int FlashStreamInterval = 15;

    private int _lastAppId = 0;
    private int _processed = 0;

    public async Task StartParsing()
    {
        var appIdList = File.OpenRead(PathManager.GetFilePath(FileType.GameAppidList));

        var appArray = await GetAppInfoEnumerator(appIdList);

        string path = PathManager.GetFilePath(FileType.GameInfo);

        _lastAppId = StartParserId();

        var dataStream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Read);
        var indexStream = new FileStream(PathManager.GetFilePath(FileType.ByteIndexBinary),
            FileMode.Create, FileAccess.Write, FileShare.Read);

        using (var indexWriter = new BinaryWriter(indexStream))
        {
            foreach (var app in appArray)
            {
                int rate = 0;
                bool isCompleted = false;
                _processed++;

                (int appId, string? appName) = GetAppIdData(app, rate);

                if (DataIsParsed(appId))
                    continue;

                while (rate < RateLimit && !isCompleted)
                {
                    try
                    {
                        var apiUrl = ApiUrlBuilder.GetSteamAppIdUrl(SteamApiType.GameInfo, appId);
                        var json = await _client.GetStreamAsync(apiUrl);

                        var gameInfo =
                            await JsonSerializer.DeserializeAsync<GameContextResponse>(json, CreateSerializerOptions());

                        if (!await CheckCorrectData(gameInfo, appId))
                        {
                            rate++;
                            continue;
                        }

                        indexWriter.Write(dataStream.Position);
                        await JsonSerializer.SerializeAsync(dataStream, gameInfo);
                        await dataStream.WriteAsync("\n"u8.ToArray());

                        if (_processed % FlashStreamInterval == 0)
                        {
                            indexWriter.Flush();
                            await dataStream.FlushAsync();
                        }

                        isCompleted = true;
                        Console.WriteLine($"Parsing {appName} completed");
                        await Task.Delay(IntervalMs);
                    }
                    catch (HttpRequestException e)
                    {
                        Console.WriteLine($"Http request exception {e.Message}");
                        await FlushStreams(indexWriter, dataStream);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Exception: {e.Message}");
                        await FlushStreams(indexWriter, dataStream);
                    }
                }

                if (_processed % SavedLastIdInterval == 0)
                {
                    SaveLastAppId();
                }
            }
        }

        SaveLastAppId();
    }

    private async Task FlushStreams(BinaryWriter idxWriter, FileStream dataStream)
    {
        idxWriter.Flush();
        await dataStream.FlushAsync();
    }
    
    private async Task<bool> CheckCorrectData(GameContextResponse? gameInfo, int appId)
    {
        if (gameInfo is { IsSuccess: true })
            return true;
        
        Console.WriteLine($"Parsing retreat in {appId}");
        Console.WriteLine($"Error: {gameInfo?.Error}. Status code: {gameInfo?.StatusCode}");
        await Task.Delay(IntervalMs);
        return false;
    }

    private (int appId, string? appName) GetAppIdData(JsonElement app, int rate)
    {
        var appId = app.GetProperty("appid").GetInt32();
        var appName = app.GetProperty("name").GetString();
        Console.WriteLine("-------------------------------------------------------------");
        Console.WriteLine($"Parsing {appName} ({appId}); Rate {rate}");
        
        return (appId, appName);
    }

    private bool DataIsParsed(int appId)
    {
        if (appId < _lastAppId)
            return true;

        _lastAppId = appId;
        return false;
    }

    private async Task<JsonElement.ArrayEnumerator?> GetAppInfoEnumerator(FileStream appIdList)
    {
        var document = await JsonDocument.ParseAsync(appIdList);
        if (!document.RootElement.TryGetProperty("response", out var response))
        {
            Console.Error.WriteLine("Failed to parse response");
            return null;
        }

        if (!response.TryGetProperty("apps", out var apps) || apps.ValueKind != JsonValueKind.Array)
        {
            Console.Error.WriteLine("Failed to parse apps");
            return null;
        }

        return apps.EnumerateArray();
    }

    private JsonSerializerOptions CreateSerializerOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }

    private int StartParserId()
    {
        var filePath = PathManager.GetFilePath(FileType.LastAppId);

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

    private void SaveLastAppId()
    {
        var lastAppIdInfo = new LastAppIdInfo(_lastAppId);
        
        var jsonLastId = JsonSerializer.Serialize(lastAppIdInfo,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true, WriteIndented = true });
        
        File.WriteAllText(PathManager.GetFilePath(FileType.LastAppId), jsonLastId);
    }
}