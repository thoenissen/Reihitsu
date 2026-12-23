Role: cleaner
Commit: e40913d
Verdict: clean

No intended fix, cause, or hoped-for verdict was in the prompt.

## Formatted
_None._ (0 of 49 changed C# files against merge base 1787428; 0 of 1 after the edit below.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| MSTEST0049 (reported as error) | `tests/Reihitsu.Core.Test/AdjacentTokenSpacingUtilitiesTests.cs`, `TouchesCommentInFrontDecidesTheFirstToken` and `TouchesCommentBehindDecidesTheLastToken` | `GetText(TestContext.CancellationToken)`, with the `TestContext` property added to the class; inputs and assertions unchanged |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- core, `ClassName~AdjacentTokenSpacing`: Passed 65, Failed 0
- analyzer, `ClassName~RH600|ClassName~RH601|ClassName~RH602|ClassName~RemoveWhitespaceRun|ClassName~SpacingNextToComments`: Passed 593, Failed 0
- architecture: Passed 367, Failed 0

## Follow-up candidates
_None._
