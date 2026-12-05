# .NET 8 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8 upgrade.
3. Upgrade ONE_Classics_Nexus.Domain\ONE_Classics_Nexus.Domain.csproj
4. Upgrade ONE_Classics_Nexus.Application\ONE_Classics_Nexus.Application.csproj
5. Upgrade ONE_Classics_Nexus.Infrastructure\ONE_Classics_Nexus.Infrastructure.csproj
6. Upgrade ONE_Classics_Nexus.Tests\ONE_Classics_Nexus.Tests.csproj
7. Upgrade ONE_Classics_Nexus.WinForms\ONE_Classics_Nexus.WinForms.csproj
8. Upgrade ONE_Classics_Nexus.API\ONE_Classics_Nexus.API.csproj

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

None.

### Project upgrade details

#### ONE_Classics_Nexus.Domain\ONE_Classics_Nexus.Domain.csproj modifications

Project properties changes:
- Convert the legacy project file to SDK-style.
- Target framework should be changed from `net48` to `net8.0`.

#### ONE_Classics_Nexus.Application\ONE_Classics_Nexus.Application.csproj modifications

Project properties changes:
- Convert the legacy project file to SDK-style.
- Target framework should be changed from `net48` to `net8.0`.

#### ONE_Classics_Nexus.Infrastructure\ONE_Classics_Nexus.Infrastructure.csproj modifications

Project properties changes:
- Keep existing `net8.0` target framework; no project modifications identified by analysis.

#### ONE_Classics_Nexus.Tests\ONE_Classics_Nexus.Tests.csproj modifications

Project properties changes:
- Keep existing `net8.0` target framework; no project modifications identified by analysis.

#### ONE_Classics_Nexus.WinForms\ONE_Classics_Nexus.WinForms.csproj modifications

Project properties changes:
- Keep existing `net8.0-windows` target framework; no project modifications identified by analysis.

#### ONE_Classics_Nexus.API\ONE_Classics_Nexus.API.csproj modifications

Project properties changes:
- Keep existing `net8.0` target framework; no project modifications identified by analysis.
