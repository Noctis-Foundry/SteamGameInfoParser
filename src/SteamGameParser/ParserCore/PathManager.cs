namespace SteamGameParser.ParserCore;

public static class PathManager
{
    private const string EnvName = "SteamAPI";
    
    private static readonly string SaveDir = Path.Combine(AppContext.BaseDirectory, "Assets");
    private const string AppIdFileName = "apps_ids.json";
    private const string AppInfoFileName = "app_infos.json";
    private const string AppLastIdFileName = "last_app_id.json";

    public static string GetAppIdJson()
    {
        if (!Directory.Exists(SaveDir))
        {
            Console.WriteLine("Unknown dir path. Creating directory");
            Directory.CreateDirectory(SaveDir);
        }
        
        return Path.Combine(SaveDir, AppIdFileName);
    }

    public static string GetAppInfoJson()
    {
        if (!Directory.Exists(SaveDir))
        {
            Console.WriteLine("Unknown dir path. Creating directory");
            Directory.CreateDirectory(SaveDir);
        }
        
        return Path.Combine(SaveDir, AppInfoFileName);
    }
    
    public static string GetLastAppidJson()
    {
        if (!Directory.Exists(SaveDir))
        {
            Console.WriteLine("Unknown dir path. Creating directory");
            Directory.CreateDirectory(SaveDir);
        }
        
        return Path.Combine(SaveDir, AppLastIdFileName);
    }
}