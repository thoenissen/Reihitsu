Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

My prompt carried no intended fix or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh --force` over the 43 changed C# files: 0 changed.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| RH7103 (error in Release) | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs`, `IsJoinedAttributeListGap` | Moved the static method, with its documentation, in front of the instance method `IsJoinedGap` |

## Unresolved
_None._

## Checks
- `scripts/build.sh` (Release): Build succeeded, 0 Warning(s), 0 Error(s).
- formatter, filter `LineBreaks|Structural`: Passed 3219 of 3219.
- analyzer, filter `RH55|RH6014`: Passed 862 of 862.

## Follow-up candidates
_None._
