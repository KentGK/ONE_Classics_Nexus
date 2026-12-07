# ONE_Classics_Nexus.WinForms\ONE_Classics_Nexus.WinForms.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0-windows
- **Proposed Target Framework:** net10.0-windows
- **SDK-style**: True
- **Project Kind:** WinForms
- **Dependencies**: 2
- **Dependants**: 0
- **Number of Files**: 152
- **Number of Files with Incidents**: 80
- **Lines of Code**: 23665
- **Estimated LOC to modify**: 28358+ (at least 119.8% of the project)

## Related Projects

**Depends on (2)** — projects this one references:

- [R:\Nexus_App\ONE_Classics_Nexus.API\ONE_Classics_Nexus.API.csproj](../projects/ONE_Classics_Nexus.API.md)
- [R:\Nexus_App\ONE_Classics_Nexus.Application\ONE_Classics_Nexus.Application.csproj](../projects/ONE_Classics_Nexus.Application.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["ONE_Classics_Nexus.WinForms.csproj"]
        MAIN["<b>📦&nbsp;ONE_Classics_Nexus.WinForms.csproj</b><br/><small>net8.0-windows</small>"]
        click MAIN "../projects/ONE_Classics_Nexus.WinForms.md"
    end
    subgraph downstream["Dependencies (2)"]
        P2["<b>📦&nbsp;ONE_Classics_Nexus.Application.csproj</b><br/><small>net8.0</small>"]
        P1["<b>📦&nbsp;ONE_Classics_Nexus.API.csproj</b><br/><small>net8.0</small>"]
        click P2 "../projects/ONE_Classics_Nexus.Application.md"
        click P1 "../projects/ONE_Classics_Nexus.API.md"
    end
    MAIN --> P2
    MAIN --> P1

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 27452 | High - Require code changes |
| 🟡 Source Incompatible | 857 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 49 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 22193 |  |
| ***Total APIs Analyzed*** | ***50551*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.Extensions.DependencyInjection | 10.0.5 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

## Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Windows Forms Legacy Controls | 962 | 3.4% | Legacy Windows Forms controls that have been removed from .NET Core/5+ including StatusBar, DataGrid, ContextMenu, MainMenu, MenuItem, and ToolBar. These controls were replaced by more modern alternatives. Use ToolStrip, MenuStrip, ContextMenuStrip, and DataGridView instead. |
| GDI+ / System.Drawing | 857 | 3.0% | System.Drawing APIs for 2D graphics, imaging, and printing that are available via NuGet package System.Drawing.Common. Note: Not recommended for server scenarios due to Windows dependencies; consider cross-platform alternatives like SkiaSharp or ImageSharp for new code. |
| Windows Forms | 27452 | 96.8% | Windows Forms APIs for building Windows desktop applications with traditional Forms-based UI that are available in .NET on Windows. Enable Windows Desktop support: Option 1 (Recommended): Target net9.0-windows; Option 2: Add <UseWindowsDesktop>true</UseWindowsDesktop>; Option 3 (Legacy): Use Microsoft.NET.Sdk.WindowsDesktop SDK. |

