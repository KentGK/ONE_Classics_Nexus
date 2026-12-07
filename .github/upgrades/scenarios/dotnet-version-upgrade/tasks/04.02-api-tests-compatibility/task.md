# 04.02-api-tests-compatibility: Review test behavior findings and clear project warnings

## Objective
Review the 51 assessed behavior findings in the test sources, address any verified .NET 10 behavior change, remove all existing build warnings in API and Tests, then run tests and validate the projects.

## Scope
- Seven assessed integration-test files use standard `HttpContent` JSON/text reads, `JsonDocument.Parse`, or a `Uri` location. Inspect these in context; do not rewrite calls unless a real compatibility issue is established.
- Baseline warning inventory: one API duplicate using; in Tests, one duplicate using (CS0105), one fake return nullability mismatch (CS8619), two duplicate xUnit theory rows (xUnit1025), and 123 xUnit1051 call sites across `VehicleCrudIntegrationTests`, `ClientContactIntegrationTests`, `AppraisalRequestPartyIdentificationIntegrationTests`, `VehicleSnapshotIntegrityIntegrationTests`, and `GlobalExceptionHandlingMiddlewareTests`.

## Research findings

- The 51 assessment items are concentrated in server-side integration tests: `HttpContent.ReadAsStringAsync`/`ReadFromJsonAsync` and the test `ReadAsAsync` wrapper, plus two `JsonDocument.Parse` calls and one `HttpResponseMessage.Headers.Location` URI. All are used to inspect API responses or follow a server-generated location.
- The .NET 10 HTTP streaming change applies to browser HTTP clients and `ReadAsStreamAsync`; the affected tests use `WebApplicationFactory`/server `HttpClient`, and a source scan found no `ReadAsStreamAsync` use or JSON polymorphism declarations. No behavior requiring a source rewrite was found; retain existing response assertions and parsing.
- xUnit analyzer code-fix support is available through `dotnet format analyzers`. Use it for xUnit1051 cancellation-token calls, then manually address the duplicate imports, duplicate theory inputs, and nullable fake return. The duplicate API import is at the top of `Controllers/VehiclesController.cs`.
- The previous subtask resolved the NU1902 warning by updating the test dependency graph to `Microsoft.AspNetCore.WebUtilities` 10.0.15. The remaining 130 warnings in the post-retarget build include the baseline warnings identified in this task plus warnings from untouched referenced projects; the target API/Tests warnings must be reduced to zero.

## Steps
1. Confirm findings and exact source locations from the assessment and baseline build captured in the parent task.
2. Preserve test behavior while making cancellation-aware calls use `TestContext.Current.CancellationToken`; remove duplicate imports and redundant theory data, and correct the fake's nullable return type.
3. Remove the API duplicate using and rebuild both task projects with their references.
4. Run the existing test project; compare failures to the recorded baseline that requires an available MySQL host.

## Done when
API and Tests build without warnings or errors in their own compilation, all assessed behavior findings have been reviewed with no unaddressed verified incompatibilities, and tests are run with any MySQL-blocked results clearly distinguished from regressions.
