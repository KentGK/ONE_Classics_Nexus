# .NET 8 Upgrade Report

## Project target framework modifications

| Project name                                      | Old Target Framework | New Target Framework | Status                               |
|:--------------------------------------------------|:---------------------|:---------------------|:-------------------------------------|
| ONE_Classics_Nexus.Domain\ONE_Classics_Nexus.Domain.csproj           | net48                | net8.0               | Validated                            |
| ONE_Classics_Nexus.Application\ONE_Classics_Nexus.Application.csproj | net48                | net8.0               | Build blocked by missing project APIs |

## NuGet packages

- Added `Microsoft.Extensions.DependencyInjection.Abstractions` 9.0.8 to Application to provide the existing dependency-injection interface (no prior direct reference).

## Project feature upgrades

- Domain: Converted to SDK-style, removed included generated build artifacts, enabled implicit usings, and added vehicle fields used by existing snapshot code; validation succeeded.
- Application: Converted to SDK-style, removed included build artifacts, enabled implicit usings and newer C# syntax; validation did not succeed.

## All commits

All 74 commits on the upgrade branch relative to `master`, grouped by change type:

- Upgrade plan: `c622395`.
- Domain project conversion and related changes: `d5d895a`, `2402735`, `91da16e`, `693ec9b`, `a817ffd`, `73f7e3a`, `8eef1ef`, `ce3ba2e`, `0c9d6e4`, `0bfc755`, `492da44`, `41ad5ef`, `e848272`, `6621a0b`, `47fbb30`, `ce0acc7`, `6c39620`, `c7f2efe`, `d03a8b0`, `eb77576`, `c48bde6`, `3829dec`, `31b6651`, `522ba88`, `682ee7a`, `32e2e34`.
- Application conversion and related changes: `dc10b98`, `990dd60`, `9db4aea`, `ed13403`, `e1f3c8e`, `6dc762e`, `71b8e3a`, `ee982e0`, `ee4a183`, `95c7b57`, `68ef46b`, `2a63718`, `5f9c92f`, `5497a86`, `b06d211`, `8f82dae`, `5f9e1ab`, `19fed42`, `17c548c`, `0f8e3df`, `e490558`, `daecf70`, `476415c`, `0324eff`, `2191b04`, `a326fc7`, `0f9887e`, `5b38a42`, `41c9e32`, `5c17bf1`, `00c8ea2`, `7f32ebb`, `689d559`, `585da67`, `77b63f5`, `7d45310`, `dfa646c`, `7652dd9`, `5f3869e`, `1414249`, `bd0f40c`, `b9c9bb4`, `b879fa9`, `f7e307f`, `2a87e67`, `6f50f97`, `4bc2efa`.

## Next steps

- Resolve the existing Application contracts: `Vehicle` lacks the `Rehydrate` and `ChangeStatus` methods and several fields required by `VehicleService`; `IVehicleRepository` lacks methods called by handlers; additional appraisal and inspection interfaces are also inconsistent. Re-run Application validation after reconciling these APIs, then continue remaining project steps and tests.
- Token usage and cost: unavailable from this session's tools.
