Role: cleaner
Commit: the commit that adds this file, on top of 1e59e74
Verdict: clean

The prompt carried no intended fix.

## Formatted
_None._ (`scripts/format.sh --check` over `git diff --name-only d9340d2 HEAD -- src tests`: "0 of 27 file(s) need formatting.")

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| S1192 (error in the Release build) | `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs`, `GetDirectivesInFront` | the four `"#if false\n"` literals became the private constant `ExcludedBranchLine`, declared in `#region Constants` |

## Unresolved
_None._

## Checks
- `scripts/build.sh` (Release): Build succeeded, 0 Warning(s), 0 Error(s)
- analyzer, the changed test classes: Passed 1057, Failed 0
- formatter, filter on `KeptDirectiveLine`, `LayoutOnlyMode`, `Region`, `Directive`: Passed 2774, Failed 0
- core: Passed 1234, Failed 0
- architecture: Passed 368, Failed 0
- cost, filter on `KeptDirectiveLineCost`, `ReportedTab`, `RH5601`, run on its own: Passed 16, Failed 0

## Follow-up candidates
_None._
