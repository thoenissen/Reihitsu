Role: cleaner
Commit: see git log (commit "[skip ci]" on top of 1ac550f)
Verdict: clean

## Formatted
_None._ (formatter changed 0 of 1 file)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Auditor finding 4: 154-column doc line | RH3004UseLambdaSyntaxCodeFixProvider.cs, `WithholdsFixForLines` summary | Re-wrapped the line after "moving line"; words unchanged |

## Unresolved
_None._

## Checks
- verify-text-only (base 1ac550f, head worktree): TEXT-ONLY PROOF: PASS, 1 C# comment/layout-only file, changed trivia: documentation
- scripts/build.sh: see report; no tests run, comment-only change

## Follow-up candidates
_None._ (other long lines in the file are older, within the file's existing style)
