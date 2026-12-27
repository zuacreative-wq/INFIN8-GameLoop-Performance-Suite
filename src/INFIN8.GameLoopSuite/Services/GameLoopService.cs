using System.Diagnostics;
using System.IO;

namespace INFIN8.GameLoopSuite.Services;

public sealed record GameLoopInstallation(string Path, string Version, bool Exists);

public static class GameLoopService
{
    private static readonly string[] Candidates =
    [
        @"C:\Program Files\Tencent\GameLoop\Application\GameLoop.exe",
        @"C:\Program Files\Tencent\GameLoop\Application\7.0.224.0\GameLoop.exe",
        @"C:\Program Files\Tencent\GameLoopData\Component\GameLoop\GameLoop.exe",
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TxGameAssistant", "AppMarket", "GameLoop.exe")
    ];

    public static GameLoopInstallation Detect()
    {
        foreach (var path in Candidates.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!File.Exists(path)) continue;
            try
            {
                var version = FileVersionInfo.GetVersionInfo(path).ProductVersion;
                return new GameLoopInstallation(path, string.IsNullOrWhiteSpace(version) ? "Version unavailable" : version, true);
            }
            catch { return new GameLoopInstallation(path, "Version unavailable", true); }
        }
        return new GameLoopInstallation("GameLoop was not found in common install locations.", "—", false);
    }

    public static string? GetRoamingConfigDirectory()
    {
        var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tencent", "GameLoop");
        return Directory.Exists(path) ? path : null;
    }
}
