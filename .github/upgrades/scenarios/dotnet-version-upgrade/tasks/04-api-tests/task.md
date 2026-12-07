# 04-api-tests: Upgrade the API and its tests

Upgrade ONE_Classics_Nexus.API and ONE_Classics_Nexus.Tests to `net10.0` after the WinForms consumer is on .NET 10. The API depends on Application and Infrastructure and is referenced by both WinForms and Tests; the test project also exercises the shared libraries. Update the recommended Microsoft.AspNetCore.Mvc.Testing and Microsoft.Extensions package versions in the central package file, investigate the assessment's 51 behavioral findings in Tests, and run the test suite.

**Done when**: API and Tests target `net10.0`, their project references compile, the tests pass, and the task's projects build without warnings or errors.
