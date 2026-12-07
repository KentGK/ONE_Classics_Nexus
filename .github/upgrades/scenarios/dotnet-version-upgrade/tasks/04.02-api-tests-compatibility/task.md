# 04.02-api-tests-compatibility: Review test behavior findings and clear project warnings

## Objective
Review the 51 assessed behavior findings in the test sources, address any verified .NET 10 behavior change, remove all existing build warnings in API and Tests, then run tests and validate the projects.

## Scope
- Seven assessed integration-test files use standard `HttpContent` JSON/text reads, `JsonDocument.Parse`, or a `Uri` location. Inspect these in context; do not rewrite calls unless a real compatibility issue is established.
- Baseline warning inventory: one API duplicate using; in Tests, one duplicate using (CS0105), one fake return nullability mismatch (CS8619), two duplicate xUnit theory rows (xUnit1025), and 123 xUnit1051 call sites across `VehicleCrudIntegrationTests`, `ClientContactIntegrationTests`, `AppraisalRequestPartyIdentificationIntegrationTests`, `VehicleSnapshotIntegrityIntegrationTests`, and `GlobalExceptionHandlingMiddlewareTests`.

## Steps
1. Confirm findings and exact source locations from the assessment and baseline build captured in the parent task.
2. Preserve test behavior while making cancellation-aware calls use `TestContext.Current.CancellationToken`; remove duplicate imports and redundant theory data, and correct the fake's nullable return type.
3. Remove the API duplicate using and rebuild both task projects with their references.
4. Run the existing test project; compare failures to the recorded baseline that requires an available MySQL host.

## Done when
API and Tests build without warnings or errors in their own compilation, all assessed behavior findings have been reviewed with no unaddressed verified incompatibilities, and tests are run with any MySQL-blocked results clearly distinguished from regressions.
