Role: cleaner
Commit: see git log (subject "[skip ci] Correct two XML summaries")
Verdict: clean

The prompt carried no intended fix or hoped-for verdict; texts were re-derived from the code.

## Formatted
_None._ (`scripts/format.sh`: Formatted 0 of 2 file(s).)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Auditor finding 1 (FC-031) | `EqualityComparerArgumentUtilities.IsNullLikeOperation` summary | Names only built-in conversions; states that a throw branch or arm is skipped |
| Decision 8 | RH1001 `OnImplicitObjectCreation` summary | Describes target-typed `new(...)` expressions whose target type is a checked collection type |

## Unresolved
_None._

## Checks
TEXT-ONLY PROOF: PASS — base=8081a2a head=worktree — 4 changed file(s) (2 non-compiled, 2 C# comment/layout-only); xml-doc impact: 2 file(s)

## Follow-up candidates
_None._
