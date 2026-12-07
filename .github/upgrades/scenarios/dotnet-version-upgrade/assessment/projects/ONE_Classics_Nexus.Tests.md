# ONE_Classics_Nexus.Tests\ONE_Classics_Nexus.Tests.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 4
- **Dependants**: 0
- **Number of Files**: 35
- **Number of Files with Incidents**: 7
- **Lines of Code**: 5778
- **Estimated LOC to modify**: 51+ (at least 0.9% of the project)

## Related Projects

**Depends on (4)** — projects this one references:

- [R:\Nexus_App\ONE_Classics_Nexus.API\ONE_Classics_Nexus.API.csproj](../projects/ONE_Classics_Nexus.API.md)
- [R:\Nexus_App\ONE_Classics_Nexus.Application\ONE_Classics_Nexus.Application.csproj](../projects/ONE_Classics_Nexus.Application.md)
- [R:\Nexus_App\ONE_Classics_Nexus.Domain\ONE_Classics_Nexus.Domain.csproj](../projects/ONE_Classics_Nexus.Domain.md)
- [R:\Nexus_App\ONE_Classics_Nexus.Infrastructure\ONE_Classics_Nexus.Infrastructure.csproj](../projects/ONE_Classics_Nexus.Infrastructure.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["ONE_Classics_Nexus.Tests.csproj"]
        MAIN["<b>📦&nbsp;ONE_Classics_Nexus.Tests.csproj</b><br/><small>net8.0</small>"]
        click MAIN "../projects/ONE_Classics_Nexus.Tests.md"
    end
    subgraph downstream["Dependencies (4)"]
        P3["<b>📦&nbsp;ONE_Classics_Nexus.Infrastructure.csproj</b><br/><small>net8.0</small>"]
        P2["<b>📦&nbsp;ONE_Classics_Nexus.Application.csproj</b><br/><small>net8.0</small>"]
        P1["<b>📦&nbsp;ONE_Classics_Nexus.API.csproj</b><br/><small>net8.0</small>"]
        P5["<b>📦&nbsp;ONE_Classics_Nexus.Domain.csproj</b><br/><small>net8.0</small>"]
        click P3 "../projects/ONE_Classics_Nexus.Infrastructure.md"
        click P2 "../projects/ONE_Classics_Nexus.Application.md"
        click P1 "../projects/ONE_Classics_Nexus.API.md"
        click P5 "../projects/ONE_Classics_Nexus.Domain.md"
    end
    MAIN --> P3
    MAIN --> P2
    MAIN --> P1
    MAIN --> P5

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 51 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 7748 |  |
| ***Total APIs Analyzed*** | ***7799*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.AspNetCore.Mvc.Testing | 7.0.0 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

