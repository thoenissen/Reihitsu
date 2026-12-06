Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

The prompt carried no intended fix or hoped-for verdict. I worked from 10-auditor.md finding #1 only.

## Formatted
_None._

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Audit finding #1 (stale cause in a test summary) | `tests/Reihitsu.Formatter.Test/Unit/LineBreaks/LineBreakRewriterTests.cs`, `CollapsesAutoPropertyWithJoinableWrappedSignature` | The summary now says the accessor list collapses onto the line the declaration ends on, with the "since the joined signature becomes single-line" clause dropped |

## Unresolved
_None._

## Checks
TEXT-ONLY PROOF: PASS — base=f845d29 head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)

## Follow-up candidates
_None._
