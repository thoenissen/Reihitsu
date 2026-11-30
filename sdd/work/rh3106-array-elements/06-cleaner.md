Role: cleaner
Commit: see git log (this commit)
Verdict: clean

My prompt carried no intended fix or hoped-for verdict.

## Formatted
_None._ (format.sh: 0 of 3 files changed, before and after.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| S1172 unused parameter `cancellationToken` (error under TreatWarningsAsErrors) | `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer.cs`, `TakesNaturalTypeInImplicitlyTypedArray` | Removed the unused parameter, its `<param>` doc line, and the argument at the one call site (private method) |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3106UnnecessaryDelegateParenthesesShouldBeRemoved"`: Passed 140, Failed 0.

## Follow-up candidates
_None._
