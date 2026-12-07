# 02-central-package-management: Centralize package versions

Introduce Central Package Management for the six SDK-style projects by moving explicitly declared package versions into a root `Directory.Packages.props` and removing inline versions from project references. Preserve the current resolved dependency behavior while reconciling package versions that differ between projects; apply the assessment's recommended package upgrades in the project tasks that own those changes.

**Done when**: Restore succeeds for all six projects with centrally managed direct package versions and no unintended dependency-version changes.
