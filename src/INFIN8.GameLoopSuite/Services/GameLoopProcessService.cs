using System.IO;
using System.Diagnostics;

namespace INFIN8.GameLoopSuite.Services;

public static class GameLoopProcessService
{
    private static readonly string[] ProcessNames = ["GameLoop", "AndroidEmulatorEn", "aow_exe", "AppMarket"];
    private static readonly Dictionary<int, ProcessPriorityClass> PreviousPriorities = [];

    public static string Launch()
    {
        var installation = GameLoopService.Detect();
        if (!installation.Exists || !File.Exists(installation.Path)) throw new FileNotFoundException("GameLoop executable was not found. Refresh detection and check the installation path.");
        Process.Start(new ProcessStartInfo(installation.Path) { UseShellExecute = true });
        return "GameLoop launch request sent.";
    }

    public static string ApplyAboveNormal()
    {
        var changed = 0; var denied = 0;
        foreach (var name in ProcessNames)
        foreach (var process in Process.GetProcessesByName(name))
        {
            try
            {
                if (!PreviousPriorities.ContainsKey(process.Id)) PreviousPriorities[process.Id] = process.PriorityClass;
                process.PriorityClass = ProcessPriorityClass.AboveNormal; changed++;
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or System.Security.SecurityException) { denied++; }
            finally { process.Dispose(); }
        }
        if (changed == 0) return denied > 0 ? "Windows denied priority changes. Run this app under the same Windows account as GameLoop." : "No GameLoop processes are running. Start GameLoop first.";
        return $"Applied Above Normal priority to {changed} process(es). {denied} could not be changed.";
    }

    public static string RestorePriorities()
    {
        var restored = 0; var unavailable = 0;
        foreach (var item in PreviousPriorities.ToArray())
        {
            try { using var process = Process.GetProcessById(item.Key); process.PriorityClass = item.Value; restored++; }
            catch { unavailable++; }
            PreviousPriorities.Remove(item.Key);
        }
        return $"Restored {restored} process(es). {unavailable} had exited or could not be restored.";
    }
}