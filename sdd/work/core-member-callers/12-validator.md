Role: validator
Commit: 969f52dea95400d7772bb1cef29e5a298687440c
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| build-free check | not build-free | src/Reihitsu.Core/Enumerations/FluentChainAttachedPartKind.cs, src/Reihitsu.Core/FluentChain.cs, src/Reihitsu.Core/FluentChainAttachedPart.cs, src/Reihitsu.Core/FluentChainLink.cs, src/Reihitsu.Core/OrderingDeclarationUtilities.cs, tests/Reihitsu.ArchitectureTests/General/UnusedCoreMembersTests.cs, tests/Reihitsu.ArchitectureTests/Helpers/UnusedMemberScan.cs, tests/Reihitsu.Core.Test/FluentChainTests.cs, tests/Reihitsu.Core.Test/OrderingDeclarationUtilitiesTests.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; no rule page under documentation/rules/ changed |
| scripts/build.sh | ok | Release; 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 17254/0 failed; Formatter 12406/0; Core 1071/0; Cli 697 passed, 1 skipped, 0 failed; ArchitectureTests 367/0; Tooling 577/0; Playground 177/0 |
| line-count rows | ok | SelfHosting RH2008/RH2111 rows: 16 passed, 0 failed (diff adds 236 and 202 lines to test C# files) |

## Failures
_None._

## Log
/tmp/validator-build.log (build), /tmp/validator-test.log (default run, no-build), /tmp/validator-linecount.log (line-count rows)
