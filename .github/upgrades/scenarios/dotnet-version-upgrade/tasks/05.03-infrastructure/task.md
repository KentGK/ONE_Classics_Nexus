# 05.03-infrastructure: Retarget Infrastructure and validate all consumers

## Objective
Retarget `ONE_Classics_Nexus.Infrastructure` from `net8.0` to `net10.0` after its Application and Domain dependencies have moved, then validate the completed shared-library chain and its consumers.

## Scope
- Modify `ONE_Classics_Nexus.Infrastructure/ONE_Classics_Nexus.Infrastructure.csproj`; its `TargetFramework` is declared in the project file and it references Application and Domain.
- Assessment has no API compatibility issues and recommends `Microsoft.Extensions.Configuration.Abstractions` and `Microsoft.Extensions.DependencyInjection.Abstractions` 10.0.15. `Directory.Packages.props` already centrally pins both to 10.0.15; preserve versionless project references and verify restore resolves those versions. Dapper, FluentAssertions, and MySqlConnector are assessed compatible.
- Consumers: API and Tests reference Infrastructure; both target `net10.0`. The WinForms app targets `net10.0-windows` and consumes Application/API. Build the solution after retargeting Infrastructure so every consumer resolves the `net10.0` libraries.

## Research Findings

The SDK-style Infrastructure project declares `TargetFramework` in its csproj, references Application and Domain, and has versionless Dapper, FluentAssertions, MySqlConnector, Configuration.Abstractions, and DependencyInjection.Abstractions package references. Assessment reports zero API issues; the latter two packages are recommended at 10.0.15 and already have that version in root CPM. The dependency query still sees 9.0.8 in the pre-retarget assets, so restore after the TFM change and verify the resolved versions. The target consumers are API, Tests, and WinForms; no stubs were found in this library.

## Validation
- Restore and build Infrastructure; verify zero warnings/errors for the three shared libraries and their consumers.
- Run the test project. The established baseline is 223 tests: 179 pass and 44 database-backed integration failures while the MySQL host is unavailable; distinguish that known environment limitation from regressions.

## Done when
All three shared libraries target `net10.0`, all solution project references restore and compile without warnings/errors, and the affected test suite is run with MySQL-dependent baseline failures clearly recorded.
