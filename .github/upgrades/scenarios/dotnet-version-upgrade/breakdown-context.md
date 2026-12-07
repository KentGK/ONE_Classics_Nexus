## Detected Hints

### hint: test-project-lifecycle
- **Status**: active
- **Priority**: MUST
- **Evidence**: `ONE_Classics_Nexus.Tests` references the API being upgraded; both must move to `net10.0` in the same subtask so tests are not left targeting an incompatible API.
- **Detected**: 2026-05-04, during task 04-api-tests research

### hint: test-framework-upgrade
- **Status**: active
- **Priority**: SHOULD
- **Evidence**: The test project uses `Microsoft.AspNetCore.Mvc.Testing` 7.0.0; assessment recommends 10.0.15. Keep this update with the test TFM change.
- **Detected**: 2026-05-04, during task 04-api-tests research

## Breakdown Decisions

### task: 04-api-tests
- Broken into 2 subtasks: retarget API and Tests with assessed packages together, then review compatibility findings and resolve the two projects' existing warnings. The second boundary isolates 51 potential test behavior findings and 127 test-project warning locations (plus the API's duplicate using) for targeted validation.
