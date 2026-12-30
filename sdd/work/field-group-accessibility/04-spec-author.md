Role: spec author
Commit: 9cf4287
Verdict: spec written

## Changed requirements

- FMT-BLANK-022 — Two fields of one group are not separated by a blank line — clarified: only its `Why:`. A step of RH7110's order becomes one block per kind, where the declarations of that kind stand together. The statement and the examples do not change.

The change doc `sdd/changes/2026-12/field-groups-by-accessibility.md` has the same correction in *Why*, and its `Status` is `Accepted`.

## Examples for the tests

_None changed._ The list in `02-spec-author.md` stands.

## Examples checked

_None changed._ No requirement-ID reference, `Uses` row, or code owner changed, so the architecture tests were not run.

## Output questions

_None._

## Internal choices

- "Where the declarations of that kind stand together" is added to the "one block per kind" of row 9: RH7110's order does not keep the kinds apart, so public instance, static, and instance fields in turn are three blocks within one step. Alternative: "one block per kind" alone.
- *One statement of the accessibility* in the change doc is unchanged: it already says "the fields of one kind".

## Follow-up candidates

_None._
