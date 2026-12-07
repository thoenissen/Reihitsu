Role: cleaner
Commit: see git log (commit "Fix comment findings FC-031 [skip ci]")
Verdict: clean

## Formatted
_None._ Comment-only edits; no prompt-carried fix hints were used.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Auditor finding 1 (FC-031) | RH5206 analyzer inline comment | Reason restated as the rule's non-goal |
| Auditor finding 2 (FC-031) | `CollapseSeparatorsToPreviousElementLine` summary; `LineBreakPhase` class summary | Added switch-expression arms; added one arm per line and the `)` join |

## Unresolved
_None._

## Checks
TEXT-ONLY PROOF: PASS — base=bf96b88 head=worktree — 5 changed file(s) (2 non-compiled, 3 C# comment/layout-only); xml-doc impact: 2 file(s)

## Follow-up candidates
_None._
