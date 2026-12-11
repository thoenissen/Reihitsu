Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

My prompt carried no intended fix or hoped-for verdict beyond the named change (auditor finding 1); nothing to set aside.

## Formatted
_None._ `scripts/format.sh` reported 0 of 1 file(s) changed.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Auditor finding 1 (comment) | `src/Reihitsu.Formatter/ReihitsuFormatter.cs`, `<remarks>` of `FormatNodeInDocumentAsync(Document, SyntaxNode, CancellationToken)` | Added the else-if-line fact to the captured list, and the FMT-PIPE-036 exception to the layout sentence |

## Unresolved
_None._ Findings 2 and 3 go to the spec author and were not touched.

## Checks
- Text-only proof: `TEXT-ONLY PROOF: PASS — base=5b7ca0f head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`. The C# file: 3372 tokens identical, changed trivia: documentation.
- No build or tests run: the edit is documentation only, as the proof shows.

## Follow-up candidates
_None._
