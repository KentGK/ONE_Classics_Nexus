# 03-winforms-app: Upgrade the WinForms application

Upgrade ONE_Classics_Nexus.WinForms from `net8.0-windows` to `net10.0-windows` while keeping its API and shared library dependencies on their current targets. The assessment reports 27,452 binary-incompatibility and 857 source-incompatibility findings in this project, including legacy Windows Forms controls and GDI+/System.Drawing usage; inspect the actual source and compiler diagnostics to distinguish real migrations from compatibility-report matches, then resolve required API changes inline. Apply the recommended Microsoft.Extensions.DependencyInjection package update through central package management.

**Done when**: The WinForms project targets `net10.0-windows`, its project references restore and compile, relevant API compatibility issues are resolved, and the project builds without warnings or errors.
