using System.Runtime.InteropServices;

namespace INFIN8.GameLoopSuite.Services;

public sealed record LiveMetrics(double CpuPercent, double MemoryPercent, double UsedMemoryGb, double TotalMemoryGb);

public static class PerformanceService
{
    private static ulong _lastIdle, _lastKernel, _lastUser;
    private static bool _hasPrevious;

    public static LiveMetrics Read()
    {
        var idle = new FILETIME(); var kernel = new FILETIME(); var user = new FILETIME();
        var cpu = 0d;
        if (GetSystemTimes(out idle, out kernel, out user))
        {
            var idleNow = ToUInt64(idle); var kernelNow = ToUInt64(kernel); var userNow = ToUInt64(user);
            if (_hasPrevious)
            {
                var idleDelta = idleNow - _lastIdle;
                var totalDelta = (kernelNow - _lastKernel) + (userNow - _lastUser);
                if (totalDelta > 0) cpu = Math.Clamp(100d * (totalDelta - idleDelta) / totalDelta, 0, 100);
            }
            _lastIdle = idleNow; _lastKernel = kernelNow; _lastUser = userNow; _hasPrevious = true;
        }
        var status = new MEMORYSTATUSEX { dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>() };
        if (!GlobalMemoryStatusEx(ref status) || status.ullTotalPhys == 0) return new LiveMetrics(cpu, 0, 0, 0);
        var total = status.ullTotalPhys / 1024d / 1024d / 1024d;
        var available = status.ullAvailPhys / 1024d / 1024d / 1024d;
        var used = Math.Max(0, total - available);
        return new LiveMetrics(cpu, 100d * used / total, used, total);
    }

    private static ulong ToUInt64(FILETIME value) => ((ulong)value.dwHighDateTime << 32) | value.dwLowDateTime;
    [StructLayout(LayoutKind.Sequential)] private struct FILETIME { public uint dwLowDateTime; public uint dwHighDateTime; }
    [StructLayout(LayoutKind.Sequential)] private struct MEMORYSTATUSEX { public uint dwLength, dwMemoryLoad; public ulong ullTotalPhys, ullAvailPhys, ullTotalPageFile, ullAvailPageFile, ullTotalVirtual, ullAvailVirtual, ullAvailExtendedVirtual; }
    [DllImport("kernel32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool GetSystemTimes(out FILETIME lpIdleTime, out FILETIME lpKernelTime, out FILETIME lpUserTime);
    [DllImport("kernel32.dll", SetLastError = true)] [return: MarshalAs(UnmanagedType.Bool)] private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);
}