Role: cleaner
Commit: 9927428
Verdict: clean

My prompt carried no intended fix or hoped-for verdict.

## Formatted
Formatter changed no file. `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs` was reordered by hand (below).

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| RH7103 (4x) | KeptParts.cs, `RemoveMarks`, `ToValues`, `Matches`, `FromValues` | Moved instance method `KeepsLineBreaksIn` behind the static members. |

## Unresolved
_None._

## Checks
- scripts/build.sh: 0 Warning(s), 0 Error(s).
- Formatter LayoutOnlyMode tests: Passed 11, Failed 0.
- Dead-code check of EmptyTypeDeclarationSemicolonAnalysisUtilities (decision 6): every member has a caller. HasMeaningfulTriviaInFrontOfSemicolon is used by RH5404 and the RH5110-adjacent code-fix base; no member is dead.

## Follow-up candidates
_None._
