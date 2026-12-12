Role: cleaner
Commit: see git log
Verdict: clean

The prompt carried no intended fix or hoped-for verdict.

## Formatted
_None._ Every changed C# file was already formatted.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

Auditor finding #2 (decision 15): the summary of `MovesWithWrappedCode` in `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` now names the RH3005 operand.

## Unresolved
_None._

## Checks
- `scripts/build.sh`: 0 Warning(s), 0 Error(s)
- `scripts/verify-text-only.sh --base HEAD --head worktree` (HEAD 0b00c24): `TEXT-ONLY PROOF: PASS — base=0b00c24 head=worktree — 1 changed file(s) (0 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`
- Focused tests not rerun: the only change is a documentation comment.

## Follow-up candidates
_None._
