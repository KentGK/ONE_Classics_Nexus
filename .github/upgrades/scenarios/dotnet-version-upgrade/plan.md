# .NET Version Upgrade Plan

## Overview

**Target**: Upgrade all six projects in ONE_Classics_Nexus.sln from .NET 8 to .NET 10, including the WinForms project's Windows-specific target.
**Scope**: Six SDK-style projects, 111 resolved NuGet packages, and a five-level dependency graph. The assessment recommends four package upgrades and flags API compatibility work concentrated in WinForms.

### Selected Strategy
**Top-Down (Application-First)** — Upgrade entry-point applications first, then consolidate the shared libraries.
**Rationale**: The six modern .NET projects form a five-level dependency graph, and the WinForms and API applications depend on shared libraries and one another.

**Applications (Phase 1)**
1. ONE_Classics_Nexus.WinForms — depends on API and Application.
2. ONE_Classics_Nexus.API — depends on Infrastructure and Application; update its test project alongside it.

**Shared libraries (Phase 2)**
- ONE_Classics_Nexus.Domain — no project dependencies.
- ONE_Classics_Nexus.Application — depends on Domain.
- ONE_Classics_Nexus.Infrastructure — depends on Application and Domain.

The API is also referenced by WinForms and Tests; Tests reference API, Application, Infrastructure, and Domain. Keep the existing .NET 8 library targets while the applications move to .NET 10, then consolidate the libraries after all application and test consumers are on .NET 10. A .NET 10 project can consume these .NET 8 dependencies, so temporary multi-targeting is not planned unless validation reveals a compatibility constraint.

**Phase 2 trigger**: Both applications and the test project target .NET 10, with their project references and tests passing.

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | Top-Down | The six modern SDK-style projects form a five-level dependency graph; application-first sequencing separates application and library changes. |
| Package Management | Central Package Management (CPM) | All six projects are SDK-style, the upgrade stays within modern .NET, and no Directory.Packages.props exists. |
| Unsupported API Handling | Fix Inline | Resolve API compatibility changes in the relevant project task rather than leaving deferred stubs. |

## Tasks

### 01-prerequisites: Verify .NET 10 build prerequisites

Confirm the .NET 10 SDK is available and that any repository SDK pin in `global.json` supports the target. Resolve prerequisite configuration issues before changing project targets so subsequent restore, build, and test results are attributable to the migration.

**Done when**: The repository can use a .NET 10 SDK and its SDK configuration is compatible with `net10.0` and `net10.0-windows`.

### 02-central-package-management: Centralize package versions

Introduce Central Package Management for the six SDK-style projects by moving explicitly declared package versions into a root `Directory.Packages.props` and removing inline versions from project references. Preserve the current resolved dependency behavior while reconciling package versions that differ between projects; apply the assessment's recommended package upgrades in the project tasks that own those changes.

**Done when**: Restore succeeds for all six projects with centrally managed direct package versions and no unintended dependency-version changes.

### 03-winforms-app: Upgrade the WinForms application

Upgrade ONE_Classics_Nexus.WinForms from `net8.0-windows` to `net10.0-windows` while keeping its API and shared library dependencies on their current targets. The assessment reports 27,452 binary-incompatibility and 857 source-incompatibility findings in this project, including legacy Windows Forms controls and GDI+/System.Drawing usage; inspect the actual source and compiler diagnostics to distinguish real migrations from compatibility-report matches, then resolve required API changes inline. Apply the recommended Microsoft.Extensions.DependencyInjection package update through central package management.

**Done when**: The WinForms project targets `net10.0-windows`, its project references restore and compile, relevant API compatibility issues are resolved, and the project builds without warnings or errors.

### 04-api-tests: Upgrade the API and its tests

Upgrade ONE_Classics_Nexus.API and ONE_Classics_Nexus.Tests to `net10.0` after the WinForms consumer is on .NET 10. The API depends on Application and Infrastructure and is referenced by both WinForms and Tests; the test project also exercises the shared libraries. Update the recommended Microsoft.AspNetCore.Mvc.Testing and Microsoft.Extensions package versions in the central package file, investigate the assessment's 51 behavioral findings in Tests, and run the test suite.

**Done when**: API and Tests target `net10.0`, their project references compile, the tests pass, and the task's projects build without warnings or errors.

### 05-shared-libraries: Consolidate shared libraries on .NET 10

Move ONE_Classics_Nexus.Domain, ONE_Classics_Nexus.Application, and ONE_Classics_Nexus.Infrastructure from `net8.0` to `net10.0` after their application and test consumers have moved. These libraries form the dependency chain Domain → Application → Infrastructure; apply the recommended Microsoft.Extensions package versions centrally and verify all consumers resolve the .NET 10 assets.

**Done when**: All three libraries target `net10.0`, all application and test project references restore and compile, and affected tests pass with no build warnings or errors.

### 06-final-validation: Validate the complete solution

Build the full solution and run its complete test suite after all framework, package, and API updates. Confirm that every project targets `net10.0` or `net10.0-windows` as appropriate, all project references resolve, and no API changes or deferred recommendations remain unreported.

**Done when**: The full solution builds without warnings or errors, all tests pass, and all six projects target the intended .NET 10 framework.
