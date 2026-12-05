Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

## Formatted
_None._ (`scripts/format.sh`: Formatted 0 of 1 file(s).)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Auditor finding #1 (comment only) | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ListElementInteriorJoinRewriter.cs`, class remarks and `IsOwnedGap` comment | Both lists now name the gap in front of a lambda's `=>` as well as the one behind it |

## Unresolved
_None._

## Checks
- No build or tests run: comment-only change.
- TEXT-ONLY PROOF: PASS — base=d07911d head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)

## Follow-up candidates
_None._
