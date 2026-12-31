Role: spec author
Commit: 0c0a9351
Verdict: spec written

Repair round 2, decisions 20 to 22. Wording only; no new ID, and nothing the maintainer answered changes. The worklist carried no intended fix beyond the decisions of `00-lead.md`.

## Changed requirements

- SHARED-DIAG-010 — A layout rule does not report a shape the formatter keeps — changed (decision 22): a comment on its own line in a gap that holds text the parser skips is a named exception, by that cause; RH5020 and RH8303 report it. New example with both rules.
- SHARED-HEADER-006 — An element at a syntax error or at text the parser skips is not reported — clarified (decision 20): the gap ends at the first token of the next element that has text of its own, so text skipped behind an empty token stands in the gap. An error about a missing part alone still changes nothing (decision 14). New example.
- FMT-BLANK-026 — clarified, *Why* only: it names RH8303 next to RH5020 and points to SHARED-DIAG-010.
- FMT-BLANK-011 — checked, unchanged. It and FMT-BLANK-026 both except the gap between two using directives without a condition, so decision 21 needs no other wording.
- RH5020 and RH8303 — checked, unchanged: SHARED-DIAG-010 refers to RH5020-001 and RH8303-001, which state the report.

Change doc: SHARED-DIAG-010 and FMT-BLANK-011, which round 1 changed, are affected requirements; visible output change 15 no longer introduces the example behind the using block as one between two using directives, and names RH8303; the decision about skipped text names the exception.

## Examples for the tests

- SHARED-HEADER-006: the two inputs with `partial int x;`, with and without a blank line.
- SHARED-DIAG-010: the input with the two comments.

## Examples checked

- SHARED-DIAG-010: `scripts/compile-fixture.sh`: compiles. `scripts/format.sh`: unchanged, also with both blank lines inserted. `scripts/apply-fix.sh --diagnostics-only RH5020` and `RH8303`: one diagnostic each, at the marked spans, LF and CRLF, and none with the blank lines. `scripts/apply-fix.sh` with both rules (the documentation comment on one line): fixed in one iteration.
- SHARED-HEADER-006, `partial int x;`: a syntax error by design (CS1031, CS1525, CS1003), so `scripts/apply-fix.sh` gives `parse-error` and does not run the rule. A disposable program that prints the tokens showed two empty tokens behind the `;` of the using directive, the text skipped on the second. The expected silence is not built yet; finding 2 states today's report.
- SHARED-HEADER-006, the existing example `where` / `async` / `: x`: the same program shows one empty token without text between the `;` and `where`. So an empty token between the two is not enough to silence the rule; the example stays reported (decision 14), and the skipped text decides.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed (before a last wording change without an ID).

## Output questions
_None._

## Internal choices

- Decision 20 says that the rule does not report where the token behind the element's last token is not the first token of the next element. Taken literally, that also silences the `where` example, which decision 14 reports. The spec states the cause as skipped text in the gap, so both decisions hold. Alternative: silence every gap with an empty token, which reverses decision 14.
- The exception in SHARED-DIAG-010 stands there only; the specs of RH5020 and RH8303 do not repeat it.

## Follow-up candidates
_None._
