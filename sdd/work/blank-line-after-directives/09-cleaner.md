Role: cleaner
Commit: see git log (subject ends in [skip ci])
Verdict: clean

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ (`scripts/format.sh`: Formatted 0 of 1 file(s).)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Auditor hint: inaccurate summary | `BlankLineCodeFixUtilities.TryInsertBlankLineBefore` summary | States that the line break goes at the start of the leading trivia, or with `behindLeadingDirectives` behind the last directive, so trivia up to that directive stays above the blank line |

## Unresolved
_None._

## Checks
`TEXT-ONLY PROOF: PASS — base=7db8201 head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`

## Follow-up candidates
_None._
