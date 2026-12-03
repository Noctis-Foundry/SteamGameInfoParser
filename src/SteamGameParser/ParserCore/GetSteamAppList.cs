using System.Runtime.InteropServices.JavaScript;
using System.Runtime.InteropServices.Marshalling;
using System.Text.Json;
using SteamGameParser.ParserCore.DataClass;
using SteamGameParser.ParserCore.PathService;

namespace SteamGameParser.ParserCore;

public class GetSteamAppList : IDisposable
{
    private HttpClient _httpClient;
    private List<RootShort> _parsedRoots = new();
    private const int MaximumIterationCount = 15;
    
    public async Task GetAppList()
    {
        var filePath = PathManager.GetFilePath(FileType.AppIdListFile);

        var fileRoot = await CreateMainRootShort(filePath);
        
        int lastId = fileRoot == null || fileRoot?.Response == null ? 0 : fileRoot.Response.LastAppId;
        bool haveMoreApps = true;
        
        _httpClient = new HttpClient();
        int iter = 0;

        while (haveMoreApps && iter < MaximumIterationCount) //TODO Fix replaced file
        {
            try
            {
                var url = ApiUrlBuilder.GetSteamAppIdUrl(SteamApiType.AppIdList, lastId);
                var json = await _httpClient.GetStringAsync(url);

                if (string.IsNullOrEmpty(json))
                {
                    await Console.Error.WriteLineAsync($"Failed to fetch app id list");
                    continue;
                }

                var rootShort = CreateRootShortFromJson(json);

                Console.WriteLine($"Iteration count: {iter}");

                if (rootShort == null || rootShort.Response == null)
                    continue;

                haveMoreApps = rootShort.Response.HaveMoreResults;

                if (rootShort.Response.LastAppId > 0)
                    lastId = rootShort.Response.LastAppId;

                _parsedRoots.Add(rootShort);
                iter++;

                Console.WriteLine($"Last id:  {lastId}. Root positions: {_parsedRoots.Count}");
                await SaveResult(lastId);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Exception: {e.Message}");
                return;
            }
        }
        
        Console.WriteLine("Parsing app id list completed");
    }

    private RootShort? CreateRootShortFromJson(string json)
    {
        if (string.IsNullOrEmpty(json))
        {
            Console.WriteLine("File have invalid format");
            return null!;
        }
        
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        
        var root = JsonSerializer.Deserialize<RootShort>(json, options);

        if (root == null || root.Response== null)
            throw new NullReferenceException("Root short is null");
        
        return root;

    } //Creating 

    private async Task SaveResult(int lastId)
    {
        var mainRoot = new RootShort();
        mainRoot.Response = new ResponseShort();
        mainRoot.Response.Apps = new List<AppShort>();
        mainRoot.Response.HaveMoreResults = false;
        mainRoot.Response.LastAppId = lastId;
        foreach (var rootShort in _parsedRoots)
        {
            if (rootShort.Response != null && rootShort.Response.Apps.Count > 0)
            {
                mainRoot.Response.Apps.AddRange(rootShort.Response.Apps);
            }
                
        }

        var option = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };
        
        var json = JsonSerializer.Serialize(mainRoot, option);
        await File.WriteAllTextAsync(PathManager.GetFilePath(FileType.AppIdListFile), json);
    }

    private async Task<RootShort?> CreateMainRootShort(string filePath)
    {
        if (File.Exists(filePath))
        {
            var jsonData = await File.ReadAllTextAsync(filePath);
            return CreateRootShortFromJson(jsonData);
        }

        return null;
    }
    
    public void Dispose()
    {
        _httpClient.Dispose();
        _parsedRoots.Clear();
    }
}