using Microsoft.Win32;
using System.Diagnostics;

namespace INFIN8.GameLoopSuite.Services;

public sealed record SystemSnapshot(string Cpu, string Gpu, string Memory, string Windows, string Architecture);

public static class SystemInfoService
{
    public static SystemSnapshot Read()
    {
        var cpu = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "Unknown CPU";
        var memory = "Unknown";
        try
        {
            var totalKb = GetTotalPhysicalMemoryKb();
            if (totalKb > 0) memory = $"{totalKb / 1024d / 1024d:0.0} GB detected";
        }
        catch { memory = "Unavailable"; }

        return new SystemSnapshot(cpu, ReadGpuNames(), memory,
            $"{Environment.OSVersion.VersionString}", Environment.Is64BitOperatingSystem ? "64-bit OS" : "32-bit OS");
    }

    private static long GetTotalPhysicalMemoryKb()
    {
        // GlobalMemoryStatusEx is native Windows API; avoid external packages for the first build.
        var status = new MEMORYSTATUSEX { dwLength = (uint)System.Runtime.InteropServices.Marshal.SizeOf<MEMORYSTATUSEX>() };
        if (!GlobalMemoryStatusEx(ref status)) return 0;
        return (long)(status.ullTotalPhys / 1024);
    }

    private static string ReadGpuNames()
    {
        var names = new List<string>();
        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}");
            if (key is not null)
            {
                foreach (var subName in key.GetSubKeyNames().Where(n => n.Length == 4 && int.TryParse(n, out _)))
                {
                    using var sub = key.OpenSubKey(subName);
                    var name = sub?.GetValue("DriverDesc") as string;
                    if (!string.IsNullOrWhiteSpace(name) && !names.Contains(name)) names.Add(name);
                }
            }
        }
        catch { }
        return names.Count == 0 ? "Not detected" : string.Join(", ", names);
    }

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential, CharSet = System.Runtime.InteropServices.CharSet.Auto)]
    private struct MEMORYSTATUSEX
    {
        public uint dwLength, dwMemoryLoad;
        public ulong ullTotalPhys, ullAvailPhys, ullTotalPageFile, ullAvailPageFile, ullTotalVirtual, ullAvailVirtual, ullAvailExtendedVirtual;
    }

    [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
    [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);
}
