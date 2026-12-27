Role: spec author
Commit: af572c0
Verdict: text written

Scope: finding 2 of `26-auditor.md`, comments only. The prompt held no intended fix or hoped-for verdict beyond the finding; the user's background messages to the coordinator were not used.

- `src/Reihitsu.Formatter/ReihitsuFormatter.cs`, `MapToCallerTree`: the summary now says that a line break of the copy may stand in for the first characters of a left-out member.
- The same file, `MapPastLeftOutSpans`: the summary now speaks of the text the copy lacks, not of each whole member.
- Both `leftOutSpans` parameters now state what `CreatePhaseInput` states: each span is without the characters a line break of the copy stands in for.

Search for the same outdated fact: every comment under `src/` and in the tests of the field split that speaks of left-out members or their spans. No other comment states it; the shorter descriptions ("the context without the members ...") make no claim about the copy's text or the spans, and `CreatePhaseInput` is correct.

`scripts/format.sh` on the file changed nothing. Proof (`scripts/verify-text-only.sh --base af572c0 --head worktree`):

`TEXT-ONLY PROOF: PASS — base=af572c0 head=worktree — 1 changed file(s) (0 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`

No test suite was run.

## Changed requirements
_None._

## Examples for the tests
_None._

## Examples checked
_None._

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._
