Role: spec author
Commit: 1f83b74
Verdict: text written

Repair after a passing audit: finding 3 of `23-auditor.md`, the documentation part (`00-lead.md`, row 27). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

_None._ No requirement changes. The one edit is in `sdd/formatter-architecture.md`, line 18: the seventeenth shape of `PrecheckPhase`. It used to end at "or the name of an explicit interface specifier (FMT-UNSUP-024)". It now reads "…, the name of an explicit interface specifier, or a `ref` or `scoped` type wherever it stands (FMT-UNSUP-024)". This matches the sixth bullet of FMT-UNSUP-024 as the run widened it.

## Search for the same stale statement

I checked every mention of FMT-UNSUP-024 in `sdd/` (outside `sdd/work/`) that this run's diff touches or that states the requirement's scope:
- `sdd/specs/formatter/unsupported-syntax.md`, FMT-UNSUP-024: the title, the type list, *These types only*, and the node-level paragraph all already name a `ref` or `scoped` type wherever it stands. Current.
- `sdd/specs/formatter/line-breaks-joins.md` line 1552 (FMT-BREAK-056) talks about a declaration's type, so its "inside the type" is right in that context. Line 2196 (the Why of FMT-BREAK-066) states the widening. Current.
- `sdd/specs/formatter/indentation.md` line 3285, `sdd/specs/formatter/unsupported-syntax.md` line 1283, and `sdd/specs/analyzer/RH5419.md` line 194 cite the ID for declaration gaps only and state no scope. Current.
- `sdd/changes/2026-12/declaration-keyword-and-designation-joins.md`, What (line 23), *Deleted* (line 651), and the decision (line 706): all state the widening. Current.
- `sdd/changes/2026-12/unsupported-declaration-head-trivia.md` is an earlier change and records its own scope. Leaving it alone is right.

## Examples for the tests

_None._ No example was added or changed.

## Examples checked

_None._ No example was touched. The edit adds no requirement-ID reference, `Uses` row, or code owner, so I did not run `scripts/test.sh --project architecture`.

## Output questions

_None._

## Internal choices

- The wording follows the spec's own phrase ("a `ref` or `scoped` type wherever it stands"), not the auditor's suggested "or a `ref` or `scoped` type wherever it stands" appended at the end. The content is the same.

## Follow-up candidates

_None._
