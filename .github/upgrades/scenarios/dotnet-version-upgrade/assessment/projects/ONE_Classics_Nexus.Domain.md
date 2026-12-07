# ONE_Classics_Nexus.Domain\ONE_Classics_Nexus.Domain.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 0
- **Dependants**: 3
- **Number of Files**: 47
- **Number of Files with Incidents**: 1
- **Lines of Code**: 3182
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depended on by (3)** — projects that reference this one:

- [R:\Nexus_App\ONE_Classics_Nexus.Application\ONE_Classics_Nexus.Application.csproj](../projects/ONE_Classics_Nexus.Application.md)
- [R:\Nexus_App\ONE_Classics_Nexus.Infrastructure\ONE_Classics_Nexus.Infrastructure.csproj](../projects/ONE_Classics_Nexus.Infrastructure.md)
- [R:\Nexus_App\ONE_Classics_Nexus.Tests\ONE_Classics_Nexus.Tests.csproj](../projects/ONE_Classics_Nexus.Tests.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (3)"]
        P2["<b>📦&nbsp;ONE_Classics_Nexus.Application.csproj</b><br/><small>net8.0</small>"]
        P3["<b>📦&nbsp;ONE_Classics_Nexus.Infrastructure.csproj</b><br/><small>net8.0</small>"]
        P6["<b>📦&nbsp;ONE_Classics_Nexus.Tests.csproj</b><br/><small>net8.0</small>"]
        click P2 "../projects/ONE_Classics_Nexus.Application.md"
        click P3 "../projects/ONE_Classics_Nexus.Infrastructure.md"
        click P6 "../projects/ONE_Classics_Nexus.Tests.md"
    end
    subgraph current["ONE_Classics_Nexus.Domain.csproj"]
        MAIN["<b>📦&nbsp;ONE_Classics_Nexus.Domain.csproj</b><br/><small>net8.0</small>"]
        click MAIN "../projects/ONE_Classics_Nexus.Domain.md"
    end
    P2 --> MAIN
    P3 --> MAIN
    P6 --> MAIN

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 4289 |  |
| ***Total APIs Analyzed*** | ***4289*** |  |

