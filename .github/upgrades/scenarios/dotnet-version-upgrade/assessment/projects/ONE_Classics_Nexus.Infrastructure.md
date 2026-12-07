# ONE_Classics_Nexus.Infrastructure\ONE_Classics_Nexus.Infrastructure.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 2
- **Dependants**: 2
- **Number of Files**: 68
- **Number of Files with Incidents**: 1
- **Lines of Code**: 5988
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depends on (2)** — projects this one references:

- [R:\Nexus_App\ONE_Classics_Nexus.Application\ONE_Classics_Nexus.Application.csproj](../projects/ONE_Classics_Nexus.Application.md)
- [R:\Nexus_App\ONE_Classics_Nexus.Domain\ONE_Classics_Nexus.Domain.csproj](../projects/ONE_Classics_Nexus.Domain.md)

**Depended on by (2)** — projects that reference this one:

- [R:\Nexus_App\ONE_Classics_Nexus.API\ONE_Classics_Nexus.API.csproj](../projects/ONE_Classics_Nexus.API.md)
- [R:\Nexus_App\ONE_Classics_Nexus.Tests\ONE_Classics_Nexus.Tests.csproj](../projects/ONE_Classics_Nexus.Tests.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P1["<b>📦&nbsp;ONE_Classics_Nexus.API.csproj</b><br/><small>net8.0</small>"]
        P6["<b>📦&nbsp;ONE_Classics_Nexus.Tests.csproj</b><br/><small>net8.0</small>"]
        click P1 "../projects/ONE_Classics_Nexus.API.md"
        click P6 "../projects/ONE_Classics_Nexus.Tests.md"
    end
    subgraph current["ONE_Classics_Nexus.Infrastructure.csproj"]
        MAIN["<b>📦&nbsp;ONE_Classics_Nexus.Infrastructure.csproj</b><br/><small>net8.0</small>"]
        click MAIN "../projects/ONE_Classics_Nexus.Infrastructure.md"
    end
    subgraph downstream["Dependencies (2)"]
        P2["<b>📦&nbsp;ONE_Classics_Nexus.Application.csproj</b><br/><small>net8.0</small>"]
        P5["<b>📦&nbsp;ONE_Classics_Nexus.Domain.csproj</b><br/><small>net8.0</small>"]
        click P2 "../projects/ONE_Classics_Nexus.Application.md"
        click P5 "../projects/ONE_Classics_Nexus.Domain.md"
    end
    P1 --> MAIN
    P6 --> MAIN
    MAIN --> P2
    MAIN --> P5

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 3862 |  |
| ***Total APIs Analyzed*** | ***3862*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.Extensions.Configuration.Abstractions | 9.0.8 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.Extensions.DependencyInjection.Abstractions | 9.0.8 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

