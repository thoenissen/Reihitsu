Role: cleaner
Commit: see git log
Verdict: clean

My prompt carried no intended fix; I re-derived the wording from the code.

## Formatted
_None._ Comment-only change; no build or test run needed.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Audit finding #1 | `TokenSeparationUtilities.cs` class summary and string-overload summary | Now say the lexer's tokens decide it, with one clause for the parser's composition of touching dot tokens |
| Audit hint | `RH3002...Analyzer.CreateReplacement` summary | Cause now reads "would not read back as themselves", with the `.. (..5)` touching-dots example |

## Unresolved
_None._

## Checks
TEXT-ONLY PROOF: PASS — base=cae54cf head=worktree — 4 changed file(s) (2 non-compiled, 2 C# comment/layout-only); xml-doc impact: 2 file(s)

## Follow-up candidates
_None._
