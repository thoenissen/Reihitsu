Role: spec author
Commit: b6b7f3d
Verdict: spec written

Repair round 1, on the one finding of `07-spec-checker.md`. The finding holds. What RH5103 reports, and where its fix is withheld, does not change.

## Changed requirements

- RH5103-001 — A statement that starts on the last line of its predecessor is reported — clarified: the statement behind an empty one is reported "also where the formatter keeps that line as it is", no longer "although the formatter keeps" it.
- SHARED-DIAG-010 — A layout rule does not report a shape the formatter keeps — clarified: the RH5103 exception is limited to the lines on which no FMT-BLANK requirement asks for a blank line next to the empty statement (FMT-BREAK-006); the same limit in `Why:`.

Change doc: the decision on the empty statement and the rejected alternative "Report nothing behind an empty statement" carry the limit. *Why* claimed the opposite without limit, that the formatter writes every one of these statements on a line of its own; it now excepts the lines with an empty statement that FMT-BREAK-006 leaves as written.

Places in the finding: three. Found in addition: `Why:` of SHARED-DIAG-010, and the rejected alternative and *Why* of the change doc. Read and left, because they are right: FMT-BREAK-006 and FMT-BREAK-007, the rule page, SHARED-STMT-007, and the comment of the test `FormatterKeepsAStatementBehindAnEmptyStatementThatStaysReported`, which speaks of its own fixture.

## Examples for the tests

_None new._ No example changed.

## Examples checked

No example changed. The claims, with `scripts/format.sh` on fixtures and `scripts/apply-fix.sh --diagnostics-only RH5103` on the result:

- Block, `M(); ; return 1;` and `M(); ; if (x > 0) …`, and switch section, `M(); ; return 1;`: split behind the `;`, no longer reported.
- Block, `} ; M();` behind an `if`: split in front of the `;`, no longer reported.
- Block and switch section, `M(); ; M();`: kept, still reported.
- Top level, `…; ; if (…)` and `…; ; Console.WriteLine("d");`: both kept, still reported; the formatter puts no blank line in front of a top-level statement.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._

## Internal choices

- The specs refer to FMT-BREAK-006 for the limit and do not repeat its list of FMT-BLANK requirements. Alternative: name them in each place, which would go stale with that list.

## Follow-up candidates

_None._
