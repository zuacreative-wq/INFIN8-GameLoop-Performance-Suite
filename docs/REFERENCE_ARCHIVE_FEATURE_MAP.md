# Reference archive feature map

Inspected user-provided `New folder.zip` (GL Performance Suite 1.1.24 distribution).

## What the archive contains

- A compiled .NET 10 / WPF Windows x64 application.
- Compiled application assemblies: `GLPerfomanceSuite.dll`, `GLPerfomanceSuite.Core.dll`, `GLPerfomanceSuite.Contracts.dll`, and `GLPerfomanceSuite.Guard.dll`.
- Runtime and third-party binaries including PresentMon, LibreHardwareMonitor, HidSharp, DiskInfoToolkit, RAMSPDToolkit-NDD, and a PawnIO installer.
- The archive does not include the original editable C# project, solution, XAML source, or build workflow.

Because the custom application assemblies are compiled binaries and no source or redistribution license for them was supplied, INFIN8 is being implemented independently. The archive is used as a feature and workflow reference, not as a source-code donor. Third-party components must be reviewed individually for version, license, security, and redistribution requirements before bundling.

## Feature areas identified in the reference application

1. Live system monitoring: CPU, GPU, RAM, temperatures, FPS, and frame time.
2. GameLoop discovery and session controls.
3. PUBG/GameLoop display and graphics profiles: render resolution, FPS limits, quality, upscaling, and GPU preferences.
4. Android device profile selection.
5. Mouse and keyboard layout / keymap support.
6. Boost tools: process priority and CPU affinity, low-latency session options, and profile restore.
7. Storage tools: GameLoop/PUBG resource scan, backup, folder inspection, and disk-space checks.
8. Advanced maintenance: renderer pack management, firewall checks, startup controls, and removal/restore workflows.
9. Performance overlay and benchmark reporting.

## INFIN8 implementation status

### Implemented in the current development milestone

- Live CPU utilization and RAM usage readings using Windows APIs.
- GameLoop executable detection, launch, and installation-folder opening.
- Windows Display and Graphics Settings shortcuts.
- Reversible Above Normal priority for detected GameLoop processes, with restore on request and when the INFIN8 app closes.
- Timestamped GameLoop JSON configuration backup to the current user's Documents folder.

### Not yet implemented

GPU utilization and temperature, FPS/frame-time capture, PUBG graphics-setting writes, device-profile writes, keymap import/export, overlays, resource backup, renderer replacement, firewall changes, service changes, and GameLoop removal. These require verified file formats, supported APIs, safe rollback, and/or third-party license review. The UI must not present these as working controls until implemented and tested.

## Safety boundaries

- No modifications to D: or E:.
- No GameLoop/PUBG binary patching or anti-cheat interaction.
- No deletion of game resources or Windows files.
- No disabling Microsoft Defender, Windows Firewall, or essential services.
- Any future system-level change must have explicit user confirmation and a tested restore path.
