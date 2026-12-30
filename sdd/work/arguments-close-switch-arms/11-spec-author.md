Role: spec author
Commit: 011a8c1
Verdict: change doc written

The answer to question 13 (13A, "do not report") is carried into the change doc `sdd/changes/2026-12/switch-arm-and-argument-parenthesis-rules.md`: a visible output change (*RH5118 — a file with a syntax error*), a decision (*RH5118 reports nothing in a file with a syntax error*), and the rejected alternative. No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Changed requirements

- RH5118-001 — A closing parenthesis below the last argument is reported — clarified: one sentence in `Why:` names the decision. The normative text and the examples are unchanged.

## Examples for the tests

_None._ `ParenthesisInAFileWithASyntaxErrorIsNotReported` already pins the output.

## Examples checked

- Change doc, corrected file (`int _broken = 0;`): `scripts/apply-fix.sh --diagnostics-only RH5118` reports the marked parenthesis, `scripts/apply-fix.sh RH5118` fixes it in one iteration, and `scripts/compile-fixture.sh` compiles it.
- Change doc, file with the error (`int _broken = ;`): does not compile, as intended (CS1525). `scripts/apply-fix.sh` skips it as `parse-error` in both modes, so the missing report was not observed here; it rests on the existing test named above, which was not re-run.
- `scripts/test.sh --project architecture`: 368 passed, on the final text.

## Output questions

_None._

## Internal choices

- The change doc lists only the RH5118 output; the RH5117 report in such a file is decided by the unchanged SHARED-FIX-011 (10-auditor.md) and gets no entry of its own.
- The rule page is left alone: a file with a syntax error is a corner case.

## Follow-up candidates

_None._
