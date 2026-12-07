# ONE_Classics_Nexus.API\ONE_Classics_Nexus.API.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net8.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 2
- **Dependants**: 2
- **Number of Files**: 64
- **Number of Files with Incidents**: 1
- **Lines of Code**: 4186
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depends on (2)** — projects this one references:

- [R:\Nexus_App\ONE_Classics_Nexus.Application\ONE_Classics_Nexus.Application.csproj](../projects/ONE_Classics_Nexus.Application.md)
- [R:\Nexus_App\ONE_Classics_Nexus.Infrastructure\ONE_Classics_Nexus.Infrastructure.csproj](../projects/ONE_Classics_Nexus.Infrastructure.md)

**Depended on by (2)** — projects that reference this one:

- [R:\Nexus_App\ONE_Classics_Nexus.Tests\ONE_Classics_Nexus.Tests.csproj](../projects/ONE_Classics_Nexus.Tests.md)
- [R:\Nexus_App\ONE_Classics_Nexus.WinForms\ONE_Classics_Nexus.WinForms.csproj](../projects/ONE_Classics_Nexus.WinForms.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P4["<b>📦&nbsp;ONE_Classics_Nexus.WinForms.csproj</b><br/><small>net8.0-windows</small>"]
        P6["<b>📦&nbsp;ONE_Classics_Nexus.Tests.csproj</b><br/><small>net8.0</small>"]
        click P4 "../projects/ONE_Classics_Nexus.WinForms.md"
        click P6 "../projects/ONE_Classics_Nexus.Tests.md"
    end
    subgraph current["ONE_Classics_Nexus.API.csproj"]
        MAIN["<b>📦&nbsp;ONE_Classics_Nexus.API.csproj</b><br/><small>net8.0</small>"]
        click MAIN "../projects/ONE_Classics_Nexus.API.md"
    end
    subgraph downstream["Dependencies (2)"]
        P3["<b>📦&nbsp;ONE_Classics_Nexus.Infrastructure.csproj</b><br/><small>net8.0</small>"]
        P2["<b>📦&nbsp;ONE_Classics_Nexus.Application.csproj</b><br/><small>net8.0</small>"]
        click P3 "../projects/ONE_Classics_Nexus.Infrastructure.md"
        click P2 "../projects/ONE_Classics_Nexus.Application.md"
    end
    P4 --> MAIN
    P6 --> MAIN
    MAIN --> P3
    MAIN --> P2

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 8024 |  |
| ***Total APIs Analyzed*** | ***8024*** |  |

