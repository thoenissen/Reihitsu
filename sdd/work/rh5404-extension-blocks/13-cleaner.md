Role: cleaner
Commit: see git log (subject ends [skip ci])
Verdict: clean

## Formatted
_None._

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| none | | |

Auditor finding 2: the `declaration` parameter doc of `ApplyCodeFixAsync` in `RH5404ElementMustNotBeOnSingleLineCodeFixProvider.cs` now reads "Reported type declaration, on a single line or spanning several lines" (comment-only). No intended fix from the prompt was used.

## Unresolved
_None._

## Checks
- scripts/build.sh: Build succeeded, 0 Warning(s), 0 Error(s)
- scripts/format.sh: Formatted 0 of 2 changed files; 0 of 1 for the provider
- TEXT-ONLY PROOF: PASS — base=2b19944 head=worktree — 1 changed file(s), changed trivia: documentation
- Focused tests not run: comment-only change.

## Follow-up candidates
_None._
