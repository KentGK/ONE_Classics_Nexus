# Central Package Management Conversion Report

## Overview

- **Scope**: All six .NET projects in `ONE_Classics_Nexus.sln`.
- **Direct PackageReferences centralized**: 22 references across 15 unique package IDs.
- **Skipped projects or package references**: None.
- **Version conflicts**: None among direct PackageReferences; all shared package IDs used the same version across projects.
- **VersionOverride entries**: None required.
- **Version changes during conversion**: None. Assessment-recommended package upgrades remain scheduled for the framework-upgrade tasks.

## Package Comparison

### Changes

| Package / Project | Status | Before | After |
|---|---|---|---|
| None | No package versions, references, or resolutions changed during CPM conversion. | — | — |

### Unchanged

| Package | Projects | Resolved version before | Resolved version after |
|---|---|---:|---:|
| coverlet.collector | Tests | 10.1.1 | 10.1.1 |
| Dapper | Infrastructure | 2.1.72 | 2.1.72 |
| FluentAssertions | API, Application, Domain, Infrastructure, Tests, WinForms | 8.11.0 | 8.11.0 |
| FluentValidation | API | 11.11.0 | 11.11.0 |
| Microsoft.AspNetCore | Tests | 2.3.14 | 2.3.14 |
| Microsoft.AspNetCore.Authentication | Tests | 2.3.14 | 2.3.14 |
| Microsoft.AspNetCore.Mvc.Testing | Tests | 7.0.0 | 7.0.0 |
| Microsoft.Extensions.Configuration.Abstractions | Infrastructure | 9.0.8 | 9.0.8 |
| Microsoft.Extensions.DependencyInjection | WinForms | 10.0.5 | 10.0.5 |
| Microsoft.Extensions.DependencyInjection.Abstractions | Application, Infrastructure | 9.0.8 | 9.0.8 |
| Microsoft.NET.Test.Sdk | Tests | 18.12.0 | 18.12.0 |
| MySqlConnector | API, Infrastructure | 2.6.2 | 2.6.2 |
| Swashbuckle.AspNetCore | API | 6.6.2 | 6.6.2 |
| xunit.runner.visualstudio | Tests | 4.0.1 | 4.0.1 |
| xunit.v3 | Tests | 4.0.3 | 4.0.3 |

## Validation

- Root `Directory.Packages.props` has `ManagePackageVersionsCentrally` set to `true` and versions for all 15 direct package IDs.
- All six projects report CPM enabled; no project `PackageReference` retains an inline `Version` attribute.
- Full solution restore and rebuild succeeded before and after the conversion. Both builds reported the same 132 existing compiler/analyzer warnings and no errors; warning output was identical before and after CPM.
- Per-project package-list comparison confirms identical direct package IDs and resolved versions in all six projects.
- Baseline integration tests could not fully pass because MySQL was unreachable in the environment; this pre-existing test limitation is recorded in the prerequisite progress report.

## Risk Assessment

**Low** — the conversion centralizes versions without changing package versions or resolved direct package versions. Existing compiler/analyzer warnings and the unavailable MySQL test dependency were present before the conversion.

## Follow-up Items

- [ ] Apply the assessment-recommended package upgrades in their framework-upgrade tasks: `Microsoft.AspNetCore.Mvc.Testing` 7.0.0 → 10.0.15; `Microsoft.Extensions.Configuration.Abstractions` 9.0.8 → 10.0.15; `Microsoft.Extensions.DependencyInjection` 10.0.5 → 10.0.15; and `Microsoft.Extensions.DependencyInjection.Abstractions` 9.0.8 → 10.0.15.
- [ ] Provide MySQL connectivity or an appropriate test environment to validate the integration suite.
- [ ] Reassess the existing compiler/analyzer warnings during migration validation; CPM introduced no new warnings.

## Artifacts

- `baseline.binlog` and `after-cpm.binlog` capture the full solution builds.
- `baseline-packages-*.json` and `after-cpm-packages-*.json` capture resolved direct packages for each project.
