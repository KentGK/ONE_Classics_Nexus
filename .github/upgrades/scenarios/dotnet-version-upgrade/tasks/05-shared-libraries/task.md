# 05-shared-libraries: Consolidate shared libraries on .NET 10

Move ONE_Classics_Nexus.Domain, ONE_Classics_Nexus.Application, and ONE_Classics_Nexus.Infrastructure from `net8.0` to `net10.0` after their application and test consumers have moved. These libraries form the dependency chain Domain → Application → Infrastructure; apply the recommended Microsoft.Extensions package versions centrally and verify all consumers resolve the .NET 10 assets.

**Done when**: All three libraries target `net10.0`, all application and test project references restore and compile, and affected tests pass with no build warnings or errors.
