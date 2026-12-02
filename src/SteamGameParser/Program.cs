using SteamGameParser.ParserCore;

namespace SteamGameParser;

class Program
{
    static async Task Main(string[] args)
    {
        var steamAppList = new GetSteamAppList();
        await steamAppList.GetAppList();
        
        Console.WriteLine("Click enter for exit");
        Console.ReadLine();
    }
}