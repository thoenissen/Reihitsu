Role: spec author
Commit: 26bed2c57076528380d954df9c58ef598370d447
Verdict: spec written

The merge of `origin/main` (51ea99d0) is complete.

## Changed requirements

None beyond the two conflict resolutions; no text of either side was reworded.

- `sdd/formatter-architecture.md`, phase table: the `IndentationPhase` row is `main`'s (the parts of a `for` header), the `CleanupPhase` row is this pull request's (FMT-CLEAN-011, `CleanDirectiveLineEnds`).
- `sdd/specs/formatter/pipeline.md`, row `Uses`: the union of both sides — `main`'s row, which adds FMT-BREAK-079, 080, 081, 095, 098, 099, 100, and 101, with FMT-CLEAN-011 behind FMT-CLEAN-010.
- For both files, the diff of each side against 1787428 reappears in the merged file; the set of IDs in the `Uses` row equals the union.
- `sdd/specs/requirement-ids.txt`, combined by Git: sorted, no duplicate, FMT-CLEAN-011 and `main`'s 15 IDs present.

## Contradictions

None found between FMT-CLEAN-011 and what `main` added to the specs. The nearest requirements agree with it: FMT-BREAK-078 does not count whitespace behind the last token and gives a directive line no length, so the wrap by width never depends on this whitespace; FMT-PIPE-042 measures lines behind a complete run, the cleanup phase included; FMT-BREAK-099 and FMT-BREAK-100 keep the line break next to a directive and say nothing about whitespace at a line's end.

## Examples for the tests

None new.

## Examples checked

- FMT-CLEAN-011 with FMT-BREAK-099 and FMT-BREAK-100, a scratch fixture: a `for` header wrapped by width whose body holds directives with whitespace at their ends, and a tuple with a directive between its elements; `scripts/format.sh` twice. The header is wrapped, every directive line loses its whitespace (behind a `//` comment too), disabled text keeps it, the tuple keeps the line break next to the directive, and the second run changes nothing. A directive behind a `;` of a `for` header is refused as unsupported syntax, as before.
- `scripts/test.sh --project architecture` on the merged tree: 367 passed, 0 failed, 0 skipped.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
