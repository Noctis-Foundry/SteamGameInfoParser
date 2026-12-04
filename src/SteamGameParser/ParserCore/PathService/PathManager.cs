using System.Diagnostics;
using System.Text.Json;
using SteamGameParser.ParserCore.PathService;

namespace SteamGameParser.ParserCore;

public static class PathManager
{
    private static string _assetsDirectory = Path.Combine(AppContext.BaseDirectory, "Assets");
    private static string _fileNameWithPaths = "paths.json";

    private static Dictionary<FileType, string> _paths = new();

    private static Dictionary<FileType, string> _basePaths = new Dictionary<FileType, string>()
    {
        [FileType.AppIdListFile] = "app_id.json",
        [FileType.AppsInfoFile] = "app_info.json",
        [FileType.LastAppIdFile] = "last_app_id.json",
        [FileType.AppsInfoTempFile] = "app_info_temp.json"
    };
    
    private static bool _isInitialized = false;
    
    public static string GetFilePath(FileType fileType)
    {
        if (!_isInitialized)
            InitializePathDictionary();
        
        var path = Debugger.IsAttached ? _basePaths[fileType] : _paths[fileType];
        
        return path;
    }

    public static (string path, bool isTemp) GetAppInfoFilePath(FileType fileType)
    {
        if (!_isInitialized)
            InitializePathDictionary();
        
        var path = Debugger.IsAttached ? _basePaths[fileType] : _paths[fileType];

        if (fileType == FileType.AppsInfoFile && File.Exists(path))
        {
            var tempPath = Debugger.IsAttached ? _basePaths[FileType.AppsInfoTempFile] : _paths[FileType.AppsInfoTempFile];
            Console.WriteLine($"Return temp file");
            return (tempPath, true);
        }
        
        Console.WriteLine($"Return normal file");
        return (path, false);
    }

    private static void InitializePathDictionary()
    {
        var pathsFile = Path.Combine(_assetsDirectory, _fileNameWithPaths);
        
        if (!File.Exists(pathsFile))
            throw new FileNotFoundException($"File {pathsFile} not found");
        
        var pathsInfoRoot = JsonSerializer.Deserialize<PathsInfoRoot>(File.ReadAllText(pathsFile));
        
        if (pathsInfoRoot is null || pathsInfoRoot.PathsInfoResponse is null 
                                  || pathsInfoRoot.PathsInfoResponse.Paths is null)
            throw new Exception($"File {pathsFile} failed to deserialize");
        
        var paths = pathsInfoRoot.PathsInfoResponse.Paths;
        
        _paths[FileType.AppIdListFile] = string.IsNullOrEmpty(paths.GameAppIdArrayPath) ? "" : paths.GameAppIdArrayPath;
        _paths[FileType.AppsInfoFile] = string.IsNullOrEmpty(paths.GameInfoPath) ? "" : paths.GameInfoPath;
        _paths[FileType.LastAppIdFile] = string.IsNullOrEmpty(paths.GameLastAppIdPath) ? "" : paths.GameLastAppIdPath;
        _paths[FileType.AppsInfoTempFile] = string.IsNullOrEmpty(paths.GameInfoTempPath) ? "" : paths.GameInfoTempPath;
        
        _isInitialized = true;
    }
}

