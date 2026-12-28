# Overall

Overall is a lightweight Windows desktop utility for hardware monitoring, system diagnostics, configuration inventory, and safe workstation optimization.

## Solution layout

- `src/Overall.App` — WinUI 3 application shell, UI, and navigation.
- `src/Overall.Core` — platform-independent domain types and contracts.
- `src/Overall.Infrastructure` — Windows and hardware data providers.
- `tests/Overall.Core.Tests` — MSTest project for platform-independent behavior.

The shell includes Dashboard, System Information, Monitoring, Optimization, and Settings pages. Dashboard hardware cards are placeholders; the initial build does not collect system data, perform optimization, or change Windows settings.

The app targets Windows 10 version 1809 (build 17763) and later, including Windows 11, with x86, x64, and ARM64 configurations.

## Development prerequisites

- .NET 10 SDK.
- Visual Studio 2026 with the **WinUI application development** workload and a Windows SDK.

Build and test from the repository root:

```powershell
dotnet build Overall.sln --configuration Debug --property:Platform=x64
dotnet test Overall.sln --configuration Debug --no-build --property:Platform=x64
```

Publish a portable x64 build:

```powershell
dotnet publish src\Overall.App\Overall.App.csproj --configuration Release --runtime win-x64 --self-contained true --property:Platform=x64
```

The app uses unpackaged deployment and bundles the Windows App SDK runtime. Self-contained publishing also includes the .NET runtime. Validate releases on clean Windows 10 and Windows 11 machines.
