# 02-central-package-management: Centralize package versions

Introduce Central Package Management for the six SDK-style projects by moving explicitly declared package versions into a root `Directory.Packages.props` and removing inline versions from project references. Preserve the current resolved dependency behavior while reconciling package versions that differ between projects; apply the assessment's recommended package upgrades in the project tasks that own those changes.

**Research findings**: `get_project_dependencies` confirms all 22 direct PackageReference entries are defined in the six project files; no existing CPM file, imported package definitions, conditional PackageReferences, or VersionOverride entries were found. There are 15 unique direct package IDs and no conflicting versions among them. The six baseline package-list JSON files and `baseline.binlog` are stored in this task folder. The solution baseline build succeeded with existing warnings; the test project's integration suite has environment-dependent MySQL connection failures documented in the prerequisite progress report.

**Execution notes**: Centralize only explicit PackageReference versions, preserving current versions. Do not apply assessment-recommended upgrades during CPM conversion; those are part of the application and library upgrade tasks.

**Done when**: Restore succeeds for all six projects with centrally managed direct package versions and no unintended dependency-version changes.
