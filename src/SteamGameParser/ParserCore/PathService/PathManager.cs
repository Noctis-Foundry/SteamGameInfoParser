using System.Diagnostics;
using System.Text.Json;
using SteamGameParser.ParserCore.PathService;
using Path = System.IO.Path;

namespace SteamGameParser.ParserCore;

public static class PathManager
{
    private static readonly string AssetsDirectory = Path.Combine(AppContext.BaseDirectory, "Assets");
    private static readonly string ServerPaths = "paths.json";
    private static readonly string LocalPaths = "basePaths.json";
    
    private static readonly Dictionary<FileType, string> ServerFilePaths = new();

    private static readonly Dictionary<FileType, string> LocalFilePaths = new();
    
    private static bool _isInitialized = false;
    
    public static string GetFilePath(FileType fileType)
    {
        if (!_isInitialized)
            InitializePathDictionary();
        
        var path = Debugger.IsAttached ? LocalFilePaths[fileType] : ServerFilePaths[fileType];
        
        return path;
    }

    private static void InitializePathDictionary()
    {
        var serverPathsJson = File.ReadAllText(Path.Combine(AssetsDirectory, ServerPaths));
        var localPathsJson = File.ReadAllText(Path.Combine(AssetsDirectory, LocalPaths));

        var serverPaths = JsonSerializer.Deserialize<PathsRoot>(serverPathsJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        
        var localPaths = JsonSerializer.Deserialize<PathsRoot>(localPathsJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        
        if (serverPaths == null || localPaths == null || serverPaths.PathsInfoResponse == null || localPaths.PathsInfoResponse == null)
            throw new FileNotFoundException("Paths file not found");

        foreach (var path in serverPaths.PathsInfoResponse.Paths)
        {
            ServerFilePaths.TryAdd(path.FileType, path.FilePath);
        }

        foreach (var path in localPaths.PathsInfoResponse.Paths)
        {
            var filePath = Path.Combine(AssetsDirectory, path.FilePath);
            LocalFilePaths.TryAdd(path.FileType, filePath);
        }
    }
}

