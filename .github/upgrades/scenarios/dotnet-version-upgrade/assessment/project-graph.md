# Projects Relationship Graph

[← Back to the assessment index](../assessment.md)

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;ONE_Classics_Nexus.API.csproj</b><br/><small>net8.0</small>"]
    P2["<b>📦&nbsp;ONE_Classics_Nexus.Application.csproj</b><br/><small>net8.0</small>"]
    P3["<b>📦&nbsp;ONE_Classics_Nexus.Infrastructure.csproj</b><br/><small>net8.0</small>"]
    P4["<b>📦&nbsp;ONE_Classics_Nexus.WinForms.csproj</b><br/><small>net8.0-windows</small>"]
    P5["<b>📦&nbsp;ONE_Classics_Nexus.Domain.csproj</b><br/><small>net8.0</small>"]
    P6["<b>📦&nbsp;ONE_Classics_Nexus.Tests.csproj</b><br/><small>net8.0</small>"]
    P1 --> P3
    P1 --> P2
    P2 --> P5
    P3 --> P2
    P3 --> P5
    P4 --> P2
    P4 --> P1
    P6 --> P3
    P6 --> P2
    P6 --> P1
    P6 --> P5
    click P1 "projects/ONE_Classics_Nexus.API.md"
    click P2 "projects/ONE_Classics_Nexus.Application.md"
    click P3 "projects/ONE_Classics_Nexus.Infrastructure.md"
    click P4 "projects/ONE_Classics_Nexus.WinForms.md"
    click P5 "projects/ONE_Classics_Nexus.Domain.md"
    click P6 "projects/ONE_Classics_Nexus.Tests.md"

```

