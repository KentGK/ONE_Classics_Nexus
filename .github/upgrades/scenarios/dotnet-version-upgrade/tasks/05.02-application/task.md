# 05.02-application: Retarget the Application library to .NET 10

## Objective
Retarget `ONE_Classics_Nexus.Application` from `net8.0` to `net10.0` after Domain, its project dependency, has moved.

## Scope
- Modify `ONE_Classics_Nexus.Application/ONE_Classics_Nexus.Application.csproj`; its `TargetFramework` is declared in the project file and it references Domain.
- Assessment has no API compatibility issues and recommends `Microsoft.Extensions.DependencyInjection.Abstractions` 10.0.15. `Directory.Packages.props` already centrally pins this package to 10.0.15; preserve the versionless project reference and verify restore resolves the centrally selected version.
- Infrastructure remains `net8.0` until its next dependency-tier subtask. Defer consumer/solution builds and tests until the chain is complete.

## Validation
- Restore and build Application with its Domain project reference.
- Confirm the assembly is emitted under `bin/Debug/net10.0` and this project has zero warnings/errors.

## Done when
The Application project targets `net10.0`, resolves the central package version, and builds warning-free against Domain.
