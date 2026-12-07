# 01-prerequisites: Verify .NET 10 build prerequisites

Confirm the .NET 10 SDK is available and that any repository SDK pin in `global.json` supports the target. Resolve prerequisite configuration issues before changing project targets so subsequent restore, build, and test results are attributable to the migration.

**Research findings**: Assessment confirms all six projects are SDK-style, currently targeting `net8.0` or `net8.0-windows`. No repository `global.json` exists. SDK validation reports a compatible .NET 10 SDK and Visual Studio MSBuild with the web application targets installed; no prerequisite project-file edits are needed.

**Done when**: The repository can use a .NET 10 SDK and its SDK configuration is compatible with `net10.0` and `net10.0-windows`.
