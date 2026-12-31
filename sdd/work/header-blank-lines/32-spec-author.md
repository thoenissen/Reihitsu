Role: spec author
Commit: f0efc6ca
Verdict: spec written

Repair round 2, the finding of `30-spec-checker.md` as decision 24 settles it. Wording only.

## Changed requirements

- SHARED-DIAG-010 — A layout rule does not report a shape the formatter keeps — clarified: the exception for a comment covers the gaps in which FMT-BLANK-026 withholds the blank line above it, by reference. The *Why* made the same too wide statement and has the same limit now.

The change doc: in the decision about a gap with skipped text, "there" could be read as the gap between two using directives; the sentence now names the gaps where the formatter withholds the blank line. Visible output change 15 is limited already and stays.

Checked, unchanged: FMT-BLANK-011, FMT-BLANK-026, and SHARED-HEADER-006, whose gap is never one between two using directives. The specs of RH5020 and RH8303 do not state the exception.

## Examples for the tests

_None new._ The example of SHARED-DIAG-010 is unchanged.

## Examples checked

No example changed, so none was run again. The run of the gap between two using directives that shows its blank line is in `30-spec-checker.md`; FMT-BLANK-026 has an example of it. `scripts/test.sh --project architecture` was not run: the edit adds and removes no requirement ID, `Uses` row, or code owner.

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._
