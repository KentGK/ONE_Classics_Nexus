# 05.01-domain: Retarget the Domain library to .NET 10

## Objective
Retarget the leaf `ONE_Classics_Nexus.Domain` library from `net8.0` to `net10.0` and verify its own compilation.

## Scope
- Modify `ONE_Classics_Nexus.Domain/ONE_Classics_Nexus.Domain.csproj`; its `TargetFramework` is declared in the project file.
- Preserve the existing versionless FluentAssertions package reference and root CPM configuration; the assessment marks FluentAssertions compatible and reports no API issues.
- Domain is the leaf in the shared-library chain. Application and Infrastructure remain `net8.0` until their subsequent dependency-tier subtasks, so validate Domain itself here and defer consumer/solution builds until the chain is complete.

## Research Findings

The project declares `<TargetFramework>net8.0</TargetFramework>` directly in its SDK-style csproj, has no project references, and uses the root CPM-managed FluentAssertions 8.11.0 package. Assessment reports only the target-framework change; no API compatibility findings or stubs were found.

## Validation
- Restore and build the Domain project on `net10.0`.
- Confirm the assembly is emitted under `bin/Debug/net10.0` and this project has zero warnings/errors.

## Done when
The Domain project targets `net10.0` and builds warning-free.
