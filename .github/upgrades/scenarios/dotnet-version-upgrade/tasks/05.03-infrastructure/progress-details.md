# Progress: Retarget Infrastructure and validate consumers

## Changes

- Updated `ONE_Classics_Nexus.Infrastructure.csproj` to target `net10.0`.
- Preserved centrally managed package references; restore resolves both Microsoft.Extensions abstractions packages at 10.0.15.
- The full dependency chain is now Domain → Application → Infrastructure on `net10.0`; API and Tests target `net10.0`, and WinForms targets `net10.0-windows`.

## Validation

- Clean rebuild of the full solution with warnings treated as errors: passed, 0 warnings and 0 errors; all six solution projects emitted outputs for their intended .NET 10 TFMs.
- Test Explorer: 223 tests ran; 179 passed and 44 failed. This matches the established pre-upgrade baseline while MySQL is unavailable (37 connection failures and 7 database-backed HTTP 500 expectations); no new failures were observed.
- `git diff --check`: passed.
