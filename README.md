# INFIN8 GameLoop Performance Suite

An independent Windows companion for GameLoop and PUBG Mobile. This project is developed from scratch; it does not contain or reproduce proprietary GL Performance Suite source code.

## Current milestone: 0.1.0 foundation

- Read-only Windows and hardware discovery.
- GameLoop executable discovery in common installation locations.
- GameLoop executable product-version detection.
- Backup of discovered GameLoop JSON configuration files to a ZIP in Documents.
- No changes to GameLoop, PUBG Mobile, Windows settings, or D:/E: data drives.

## Build

Requirements: Windows x64 and .NET 10 SDK.

```powershell
dotnet restore src/INFIN8.GameLoopSuite/INFIN8.GameLoopSuite.csproj
dotnet build src/INFIN8.GameLoopSuite/INFIN8.GameLoopSuite.csproj -c Release
dotnet publish src/INFIN8.GameLoopSuite/INFIN8.GameLoopSuite.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

GitHub Actions builds a self-contained Windows x64 artifact on pushes, pull requests, and manual dispatches.

## Safety

The first milestone is intentionally read-only except for creating a backup ZIP under the current user's Documents folder. No system-wide administrator privileges are requested. Configuration restore, graphics changes, process tuning, and cleanup will not be enabled until their formats, scope, and rollback behavior are verified.

## License

Project licensing and third-party notices will be finalized before redistributing any bundled third-party components. The application is an independent implementation and is not affiliated with Tencent or the publisher of GL Performance Suite.
