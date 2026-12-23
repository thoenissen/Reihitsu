Role: spec author
Commit: bb23d1e
Verdict: spec written

Repair of finding 1 in `08-spec-checker.md`. The prompt carried no suspected cause or hoped-for verdict beyond that finding.

## Changed requirements

- RH5104-009 — A comment that starts with `/***` is a `/* */` comment — clarified: the first sentence now reads "A comment MUST count as a `/** */` comment in this spec exactly when the compiler reads it as one while it parses documentation comments." Wording only; the condition, the rest of the statement, the `Why:`, and the examples are unchanged.

The change doc `sdd/changes/2026-12/rh5104-comment-kinds.md` names RH5104-009 but does not repeat the sentence, so it is unchanged.

## Examples for the tests

_None_ new; no behavior changes.

## Examples checked

No example changed, so none was run again. The architecture tests were not run: no requirement ID, `Uses` row, or code owner changed.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
