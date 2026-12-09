Role: spec author
Commit: 60255f9
Verdict: spec written

Follow-up round on `00-lead.md` decisions 7 to 9 and the answer to output question 1 (A: the rule page text of 80cd77e stays, so `documentation/rules/RH5025.md` is untouched in this round). The request named no fix or verdict to ignore.

## Changed requirements

- RH5025-008 — retitled "A blank line above a brace that starts an element of a list is reported" — changed (decision 7). The "follows an earlier element" condition is dropped: the requirement now covers the first element as well as a later one and states that RH5022 reports the same line when the list's opening token is `{`. The "first token of an element" boundary against RH5025-001 is kept. The Why now covers the line between the list's opening token and its first element. A second example shows first elements: a dictionary initializer, a switch expression, and a list pattern after `[`.
- RH5025-001 — clarified (decision 8): the shapes list now reads "such as the body of …", so it no longer reads as complete. No other wording changed.
- Spec intro: "or that starts an element of a list".
- SHARED-FIX-008 — unchanged (decision 9).

## Examples for the tests

- RH5025-008: both blocks. The first gives later elements (5 shapes); the second gives first elements (3 shapes). The skeptic's cells in `02-skeptic.md` also apply. The RH5025-005 switch-section cell and the FMT-PIPE-007 mixed and tie cells are as in `01-spec-author.md` and `02-skeptic.md`.

## Examples checked

- RH5025-008 later-element block (/tmp/rh5025spec2/Example0.cs, markup replaced by empty lines): `apply-fix.sh --diagnostics-only RH5025` gives 5 diagnostics under LF and CRLF, at the blank lines 8, 14, 20, 26, and 30. These are exactly the marked lines. RH5022 reports nothing.
- RH5025-008 first-element block (Example1.cs): RH5025 gives 3 diagnostics under LF and CRLF, at blank lines 7, 12, and 17, exactly the marked lines. RH5022 gives 2, at lines 7 and 12, the lines below the `{` of the dictionary initializer and the switch expression. It reports nothing below `[`, matching the text.
- `apply-fix.sh RH5025` on both files: 4 fixed, 0 not-converged, 0 line-ending-drift. `compile-fixture.sh`: 2 compiled.
- `scripts/test.sh --project architecture`: 281 passed. The 1 failure is `EveryRequirementOfAnEnforcedSpecIsCovered` ("RH5025-008: no test covers it"), as expected until the tests are written.

## Output questions

_None._

## Internal choices

_None_ beyond decisions 7 to 9 as given.

## Follow-up candidates

_None._
