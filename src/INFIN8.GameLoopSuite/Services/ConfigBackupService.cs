using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace INFIN8.GameLoopSuite.Services;

public static class ConfigBackupService
{
    public static string CreateBackup()
    {
        var sources = new List<string>();
        var roaming = GameLoopService.GetRoamingConfigDirectory();
        if (roaming is not null) sources.Add(roaming);

        var programFiles = @"C:\Program Files\Tencent\GameLoop\Application";
        if (Directory.Exists(programFiles)) sources.Add(programFiles);

        if (sources.Count == 0)
            throw new InvalidOperationException("GameLoop configuration folders were not found. No files were changed.");

        var outputDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "INFIN8 Backups");
        Directory.CreateDirectory(outputDir);
        var output = Path.Combine(outputDir, $"GameLoop-Config-Backup-{DateTime.Now:yyyyMMdd-HHmmss}.zip");

        using var archive = ZipFile.Open(output, ZipArchiveMode.Create);
        var copied = 0;
        foreach (var source in sources)
        {
            foreach (var file in Directory.EnumerateFiles(source, "*.json", SearchOption.AllDirectories))
            {
                var info = new FileInfo(file);
                if (info.Length > 10 * 1024 * 1024) continue;
                var rootName = source.Contains("AppData", StringComparison.OrdinalIgnoreCase) ? "Roaming" : "ProgramFiles";
                var relative = Path.GetRelativePath(source, file);
                archive.CreateEntryFromFile(file, Path.Combine(rootName, relative).Replace('\\', '/'), CompressionLevel.Optimal);
                copied++;
            }
        }

        if (copied == 0)
        {
            File.Delete(output);
            throw new InvalidOperationException("No JSON configuration files were found. No GameLoop files were changed.");
        }
        return output;
    }
}
