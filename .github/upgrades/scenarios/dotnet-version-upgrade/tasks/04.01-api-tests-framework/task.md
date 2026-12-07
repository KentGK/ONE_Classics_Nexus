# 04.01-api-tests-framework: Retarget API and tests with assessed packages

## Objective
Upgrade `ONE_Classics_Nexus.API` and its referencing test project to `net10.0` together, and apply the assessed package versions through CPM without leaving project references incompatible.

## Scope
- `ONE_Classics_Nexus.API/ONE_Classics_Nexus.API.csproj`: `net8.0` → `net10.0`.
- `ONE_Classics_Nexus.Tests/ONE_Classics_Nexus.Tests.csproj`: `net8.0` → `net10.0`.
- Root `Directory.Packages.props`: `Microsoft.AspNetCore.Mvc.Testing` 7.0.0 → 10.0.15; `Microsoft.Extensions.Configuration.Abstractions` and `Microsoft.Extensions.DependencyInjection.Abstractions` 9.0.8 → 10.0.15. `Microsoft.Extensions.DependencyInjection` is already at 10.0.15.
- API/Application/Infrastructure/Domain project references must remain resolvable; shared library TFMs remain unchanged.

## Confirmed research

- Both target properties are project-local `<TargetFramework>net8.0</TargetFramework>` values; no shared target override was found. API references Application and Infrastructure; Tests references API, Application, Domain, and Infrastructure. WinForms already targets `net10.0-windows` and consumes API, so upgrading the API and Tests together preserves compatibility.
- CPM is enabled. Current central versions: MVC testing 7.0.0; Configuration.Abstractions 9.0.8; DI.Abstractions 9.0.8; DI 10.0.15. The first is a direct Tests package; Configuration.Abstractions and DI.Abstractions are direct references in Application/Infrastructure, which remain on net8.0 until the next task. API has no package compatibility finding.
- The baseline build succeeds. Existing warnings (to be fixed in the following subtask) include API's duplicate `Microsoft.AspNetCore.Mvc` using and the test-project warning inventory described in parent `04-api-tests/task.md`.
- The output target directory for API and Tests must be `bin/Debug/net10.0`; there are no WinForms designer-resource requirements in these two projects.
- After the recommended package and TFM updates, restore surfaced `NU1902` for transitive `Microsoft.AspNetCore.WebUtilities` 2.3.12, pulled through the test project's ASP.NET Core 2.3.x references. `get_supported_package_version` confirmed `10.0.15` supports `net10.0`; add a direct CPM-managed reference in Tests to align the transitive dependency and remove this audit warning.

## Steps
1. Retarget API and Tests in the same change to keep the test reference compatible.
2. Update the assessed package versions in `Directory.Packages.props`; add the CPM-managed `Microsoft.AspNetCore.WebUtilities` 10.0.15 reference in Tests to resolve the restore audit warning. Do not add inline package versions.
3. Restore and build the API and test project, checking the produced TFMs, package graph, and unchanged project-reference graph.

## Done when
Both projects restore and compile for `net10.0`, assessed packages resolve to the requested versions, the WebUtilities audit warning is gone, and all existing project references remain valid. Existing code-warning cleanup and test behavior validation are handled in the following subtask.
