Role: spec author
Commit: eb1da94aa98605af109b56a406d3f132699ed10e
Verdict: text written

Text cleanup of decision 34, findings 11 and 12 of `51-auditor.md`. The behavior is unchanged. No intended fix was handed to me beyond the recorded decision.

## Changed requirements
- PLAY-022 — The totals are those RH2009 computes for the code alone — clarified: an error marks a name at a member access only in an expression; an error at the whole of `T.Item` or `value?.Refresh` marks none (finding 11).
- PLAY-024 — A line says that a total can differ — clarified: its *Why* also excepts a missing declaration that the code uses without writing its name (finding 12).
- Change doc: read, not changed. It repeats neither sentence, and what it says about both cases is true.

## Examples for the tests
None.

## Examples checked
No example changed. I compared the sentences with `GetMarkedName` by reading; the results for `T.Item`, `value?.Refresh;`, and the indexer are those measured in `51-auditor.md`, not run again.

## Output questions
_None._

## Internal choices
- `unmanaged[Unknown]` stays unmentioned in PLAY-022, as in `46-spec-author.md`: only the core library can declare it.

## Follow-up candidates
_None._
