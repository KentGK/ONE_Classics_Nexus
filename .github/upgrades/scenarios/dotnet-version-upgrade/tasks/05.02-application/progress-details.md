# Progress: Retarget Application to .NET 10

## Changes

- Updated `ONE_Classics_Nexus.Application.csproj` to target `net10.0` and preserved the versionless CPM package references.
- Confirmed restore resolves `Microsoft.Extensions.DependencyInjection.Abstractions` 10.0.15 from `Directory.Packages.props`.
- Fixed two nullable warnings exposed by the dependent clean build: marked `Inspection.Create`'s optional `inspectionType` nullable, and matched `DomainMappings.ToSummaryDto`'s nullable VIN handling to the existing `SearchVehiclesHandler` behavior (`string.Empty`).

## Validation

- Forced rebuild of Application and its Domain dependency with warnings treated as errors: passed, 0 warnings and 0 errors.
- Confirmed both assemblies were produced under `bin/Debug/net10.0`.
- API, WinForms, and test builds remain deferred until Infrastructure is retargeted; the test suite will be run after the entire library chain is on .NET 10.
