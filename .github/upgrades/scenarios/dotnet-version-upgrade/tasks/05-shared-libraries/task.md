# 05-shared-libraries: Consolidate shared libraries on .NET 10

Move ONE_Classics_Nexus.Domain, ONE_Classics_Nexus.Application, and ONE_Classics_Nexus.Infrastructure from `net8.0` to `net10.0` after their application and test consumers have moved. These libraries form the dependency chain Domain → Application → Infrastructure; apply the recommended Microsoft.Extensions package versions centrally and verify all consumers resolve the .NET 10 assets.

## Scope Inventory

- **Projects affected**: `ONE_Classics_Nexus.Domain`, `ONE_Classics_Nexus.Application`, and `ONE_Classics_Nexus.Infrastructure`; all are SDK-style class libraries. Each declares `TargetFramework` in its project file; no `Directory.Build.props` or `Directory.Build.targets` exists.
- **Distinct concerns**: retarget the projects in dependency order; restore and verify centrally managed package versions; validate API, WinForms, and test consumers after the chain is migrated.
- **Dependency order**: Domain is the leaf. Application references Domain. Infrastructure references both Application and Domain. API and Tests reference Infrastructure; API and WinForms also reference Application, while Tests reference all three libraries. API and Tests already target `net10.0`, and WinForms targets `net10.0-windows`.
- **Assessment findings**: all three projects have zero API compatibility issues. Domain has only the required TFM change. Application has one Microsoft.Extensions package recommendation; Infrastructure has two. Assessment reports 9.0.8 and recommends 10.0.15 for those packages.
- **Central package management**: `Directory.Packages.props` already pins `Microsoft.Extensions.DependencyInjection.Abstractions` and `Microsoft.Extensions.Configuration.Abstractions` to 10.0.15. Project files have versionless package references, so preserve CPM and verify the restored assets resolve to those versions; no project-level version attributes are needed. Domain's FluentAssertions, and Infrastructure's Dapper, FluentAssertions, and MySqlConnector are assessed compatible.
- **Patterns and checks**: `get_project_dependencies` confirms CPM and the project-reference chain. No `// STUB:` markers were found in the three projects. The test framework and consumer TFMs were upgraded in the previous task; no test-framework change is needed here.
- **Breakdown**: the mandatory `multi-project-dependency-ordering` hint applies because three projects form a dependency chain. Execute one subtask per tier in leaf-to-root order: Domain, Application, Infrastructure. Run consumer integration build/test validation after the full chain is retargeted.

**Done when**: All three libraries target `net10.0`, all application and test project references restore and compile, and affected tests pass with no build warnings or errors.
