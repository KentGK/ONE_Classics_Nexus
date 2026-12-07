# .NET Version Upgrade

## Strategy
**Selected**: Top-Down (Application-First)
**Rationale**: Six modern SDK-style projects and a five-level dependency graph benefit from upgrading applications before consolidating libraries.

### Execution Constraints
- Upgrade entry-point applications first, then consolidate shared libraries after application consumers target .NET 10.
- Keep project references compatible during each application upgrade; validate each task before continuing.
- Update the test project alongside the application it exercises, then run the full solution build and tests at final validation.

## Preferences
- **Flow Mode**: Automatic
- **Target Framework**: net10.0
- **Commit Strategy**: After Each Task
- **Final validation**: Defer the failed MySQL-dependent validation for now while publishing the upgrade to master.

## Source Control
- **Source Branch**: master
- **Working Branch**: upgrade-dotnet-10
- **Commit Strategy**: After Each Task
- **Branch Sync**: Auto (Merge)
- **Pending Changes**: User confirmed committing the existing `.csproj.user` change on `master` before creating the working branch.

## Upgrade Options

### Strategy
- Upgrade Strategy: Top-Down

### Project Structure
- Package Management: Central Package Management (CPM)

### Compatibility
- Unsupported API Handling: Fix Inline
