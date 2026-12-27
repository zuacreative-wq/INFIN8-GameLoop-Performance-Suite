using INFIN8.GameLoopSuite.Services;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace INFIN8.GameLoopSuite;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(2) };

    public MainWindow()
    {
        InitializeComponent();
        RefreshData();
        _timer.Tick += (_, _) => RefreshLiveMetrics();
        _timer.Start();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e) => RefreshData();

    private void RefreshData()
    {
        try
        {
            var system = SystemInfoService.Read();
            CpuText.Text = system.Cpu; GpuText.Text = system.Gpu;
            WindowsText.Text = system.Windows; ArchitectureText.Text = system.Architecture;
            var gameLoop = GameLoopService.Detect();
            GameLoopStatus.Text = gameLoop.Exists ? "DETECTED" : "NOT FOUND";
            GameLoopPath.Text = gameLoop.Path; GameLoopVersion.Text = $"Version: {gameLoop.Version}";
            GameLoopDetail.Text = gameLoop.Exists ? $"{gameLoop.Path}\nVersion: {gameLoop.Version}" : gameLoop.Path;
            DisplayInfoText.Text = $"Primary display size: {SystemParameters.PrimaryScreenWidth:0} × {SystemParameters.PrimaryScreenHeight:0} logical pixels. Use Windows Display Settings for exact native resolution and refresh rate.";
            PcCheckText.Text = $"Windows: {system.Windows}\nArchitecture: {system.Architecture}\nCPU: {system.Cpu}\nGPU: {system.Gpu}\nGameLoop: {(gameLoop.Exists ? "Detected" : "Not detected")}\nAdministrator: {(IsAdministrator() ? "Yes" : "No")}";
            RefreshLiveMetrics();
            FooterStatus.Text = $"Last scan: {DateTime.Now:T} • Scan completed.";
        }
        catch (Exception ex) { FooterStatus.Text = $"Scan issue: {ex.Message}"; }
    }

    private void RefreshLiveMetrics()
    {
        try
        {
            var metrics = PerformanceService.Read();
            CpuUsageText.Text = $"Usage: {metrics.CpuPercent:0}%";
            MemoryText.Text = $"{metrics.UsedMemoryGb:0.0} / {metrics.TotalMemoryGb:0.0} GB";
            MemoryUsageText.Text = $"Usage: {metrics.MemoryPercent:0}%";
        }
        catch (Exception ex) { CpuUsageText.Text = $"Usage unavailable: {ex.Message}"; }
    }

    private void LaunchGameLoop_Click(object sender, RoutedEventArgs e)
    {
        try { GameLoopActionStatus.Text = GameLoopProcessService.Launch(); FooterStatus.Text = GameLoopActionStatus.Text; }
        catch (Exception ex) { GameLoopActionStatus.Text = $"Launch failed: {ex.Message}"; }
    }

    private void OpenGameLoopFolder_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var install = GameLoopService.Detect();
            if (!install.Exists) throw new DirectoryNotFoundException("GameLoop installation was not found.");
            OpenPath(Path.GetDirectoryName(install.Path)!);
            GameLoopActionStatus.Text = "Opened GameLoop installation folder.";
        }
        catch (Exception ex) { GameLoopActionStatus.Text = ex.Message; }
    }

    private void OpenDisplaySettings_Click(object sender, RoutedEventArgs e) => OpenUri("ms-settings:display");
    private void OpenGraphicsSettings_Click(object sender, RoutedEventArgs e) => OpenUri("ms-settings:display-advancedgraphics");
    private void OpenNvidia_Click(object sender, RoutedEventArgs e)
    {
        var candidates = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "NVIDIA Corporation", "Control Panel Client", "nvcplui.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "System32", "nvcplui.exe")
        };
        var path = candidates.FirstOrDefault(File.Exists);
        if (path is null)
        {
            MessageBox.Show("NVIDIA Control Panel executable was not found. It may be installed through Microsoft Store or the NVIDIA driver package.", "NVIDIA Control Panel", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        OpenPath(path);
    }

    private void ApplyPriority_Click(object sender, RoutedEventArgs e)
    {
        try { BoostStatus.Text = GameLoopProcessService.ApplyAboveNormal(); FooterStatus.Text = BoostStatus.Text; }
        catch (Exception ex) { BoostStatus.Text = $"Could not apply priority: {ex.Message}"; }
    }

    private void RestorePriority_Click(object sender, RoutedEventArgs e)
    {
        try { BoostStatus.Text = GameLoopProcessService.RestorePriorities(); FooterStatus.Text = BoostStatus.Text; }
        catch (Exception ex) { BoostStatus.Text = $"Restore issue: {ex.Message}"; }
    }

    private void Backup_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var path = ConfigBackupService.CreateBackup();
            BackupStatus.Text = $"Backup created: {path}"; FooterStatus.Text = "GameLoop configuration backup completed.";
            MessageBox.Show($"Backup created successfully:\n\n{path}\n\nOriginal GameLoop files were not changed.", "INFIN8 Backup", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            BackupStatus.Text = $"Backup not created: {ex.Message}";
            MessageBox.Show(ex.Message, "Backup unavailable", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void OpenBackupFolder_Click(object sender, RoutedEventArgs e)
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "INFIN8 Backups");
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        OpenPath(folder);
    }

    private static void OpenUri(string uri) => Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true });
    private static void OpenPath(string path) => Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });

    private static bool IsAdministrator()
    {
        try
        {
            using var identity = System.Security.Principal.WindowsIdentity.GetCurrent();
            return new System.Security.Principal.WindowsPrincipal(identity).IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
        }
        catch { return false; }
    }

    protected override void OnClosed(EventArgs e)
    {
        _timer.Stop();
        GameLoopProcessService.RestorePriorities();
        base.OnClosed(e);
    }
}