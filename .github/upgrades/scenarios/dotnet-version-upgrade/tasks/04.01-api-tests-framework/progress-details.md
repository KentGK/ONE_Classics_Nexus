# 04.01-api-tests-framework Progress Details

## Changes

- Retargeted `ONE_Classics_Nexus.API` and `ONE_Classics_Nexus.Tests` from `net8.0` to `net10.0` together; shared library TFMs remain unchanged.
- Updated central package versions: `Microsoft.AspNetCore.Mvc.Testing` 10.0.15, `Microsoft.Extensions.Configuration.Abstractions` 10.0.15, and `Microsoft.Extensions.DependencyInjection.Abstractions` 10.0.15. `Microsoft.Extensions.DependencyInjection` was already 10.0.15.
- Restore exposed NU1902 for transitive `Microsoft.AspNetCore.WebUtilities` 2.3.12. Confirmed 10.0.15 is supported for `net10.0`, then added the direct CPM-managed WebUtilities reference at 10.0.15 in Tests to resolve the vulnerable transitive version.

## Validation

- MSBuild restored and built the test project plus referenced API and libraries successfully; output assemblies were produced under `bin/Debug/net10.0` for API and Tests.
- `get_project_dependencies` confirms the new package versions and existing project-reference graph. The later WinForms consumer remains compatible with API `net10.0`.
- Build completed with 0 errors. Existing warnings remain for the following compatibility/warning-cleanup subtask; NU1902 for WebUtilities no longer appears.
- Tests were not run in this framework/package subtask; they are scheduled in the next subtask after warning fixes.
