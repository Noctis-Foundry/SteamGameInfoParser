using System.Diagnostics;
using SteamGameParser.ParserCore.DataClass;

namespace SteamGameParser.ParserCore;

public static class ApiUrlBuilder
{
    private const string SteamLocalApiUrl = "https://localhost:5000/steamapi/v0001/";
    private const string SteamDomainApiUrl = "https://api.arocka.site/steam/v0001/";

    // https://api.arocka.site/steam/v0001/appidlist?appId=225&timeout=10
    
    private static Dictionary<SteamApiType, string> _steamApiUrls = new Dictionary<SteamApiType, string>
    {
        [SteamApiType.AppIdList] = "appidlist",
        [SteamApiType.GameInfo] = "gameinfo",
    };
    
    public static string GetSteamAppIdUrl(SteamApiType apiType, int appid)
    {
        var apiPath = _steamApiUrls[apiType];

        if (string.IsNullOrEmpty(apiPath))
            return "Unknown api type";

        var apiUrl = Debugger.IsAttached ? SteamDomainApiUrl : SteamLocalApiUrl;
        
        var url = $"{apiUrl}{apiPath}?appId={appid}";
        Console.WriteLine($"Url: {url}");
        return url;
    }
}