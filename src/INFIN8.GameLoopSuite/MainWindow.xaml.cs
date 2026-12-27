using INFIN8.GameLoopSuite.Services;
using System.Windows;

namespace INFIN8.GameLoopSuite;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        RefreshData();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e) => RefreshData();

    private void RefreshData()
    {
        try
        {
            var system = SystemInfoService.Read();
            CpuText.Text = system.Cpu;
            GpuText.Text = system.Gpu;
            MemoryText.Text = system.Memory;
            WindowsText.Text = system.Windows;
            ArchitectureText.Text = system.Architecture;

            var gameLoop = GameLoopService.Detect();
            GameLoopStatus.Text = gameLoop.Exists ? "DETECTED" : "NOT FOUND";
            GameLoopPath.Text = gameLoop.Path;
            GameLoopVersion.Text = $"Version: {gameLoop.Version}";
            FooterStatus.Text = $"Last scan: {DateTime.Now:T} • Read-only scan completed.";
        }
        catch (Exception ex)
        {
            FooterStatus.Text = $"Scan issue: {ex.Message}";
        }
    }

    private void Backup_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var path = ConfigBackupService.CreateBackup();
            FooterStatus.Text = $"Backup created: {path}";
            MessageBox.Show($"GameLoop configuration backup created successfully:\n\n{path}\n\nNo original GameLoop files were changed.",
                "INFIN8 Backup", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            FooterStatus.Text = $"Backup not created: {ex.Message}";
            MessageBox.Show(ex.Message, "Backup unavailable", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
