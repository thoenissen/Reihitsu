Role: spec author
Commit: 992c391
Verdict: spec written

Repair round on `02-skeptic.md` (8392fae), the maintainer's answer A to Q1, and lead decisions 2–5 in `00-lead.md`. Still a clarification: no change doc, and the rule page is unchanged because "A conditional that fits on a single line is never reported" already states answer A.

## Changed requirements

- RH5308-001 — clarified (reworded relative to 050683e):
  - Second sentence: "a conditional expression that is itself the `true` or the `false` branch of such a conditional MUST be checked in the same way".
  - Third sentence: an outermost conditional (RH5308-003) on one line MUST NOT be reported, whether or not one of its branches is itself a conditional. This is answer A.
  - Fourth sentence: a one-line conditional that is itself the `true` or `false` branch of a multi-line conditional is checked with it. One that only lies inside such a branch (in parentheses, an argument, or a lambda) is not a branch, so it is an outermost conditional itself.
  - `Why:` drops P11 as the reason for the rule's silence. The reason is now that a conditional on one line mixes no shapes. P11 is cited only for the formatter spreading such a conditional.
  - Example adds `t` (wrapped, false branch `(b ? 2 : 3)`, not reported), with an explanation line.
- RH5308-002 — clarified wording: "a conditional that is itself the `true` or the `false` branch" replaces "nested in".
- RH5308-003 — clarified wording: the order names "a conditional that is the `true` branch" and "a conditional that is the `false` branch".
- FMT-BREAK-018 — `Why:` only (decision 4). It no longer restates what RH5308 reports. It reads: "Which of these shapes RH5308 reports is RH5308-001's to state; where this requirement spreads a conditional the rule does not report, such as one written on one line, the formatter may do more than the rules (P11)." RH5308-001 is added to the `Uses` row of `sdd/specs/formatter/line-breaks.md` at its sorted position. Other formatter and shared specs already list analyzer IDs there.

## Examples for the tests

RH5308-001: the whole example block (`x`, `y`, `z`, `w`, `v`, `u`, `t`; signature `int M(bool a, bool b)`). Per decision 6, it replaces the body of `VerifyOperatorThatDoesNotStartItsLineIsReported`. Expected spans: `x` on `?`, `y` on `:`, `u` on the nested `?`. The `u` location is derived from RH5308-003 and the test confirms it.

## Examples checked

- The RH5308-001 example, markup removed, run with `scripts/apply-fix.sh RH5308 /tmp/rh5308ex2`: fixed under LF and CRLF. The diff changes only `x`, `y`, and `u`; `z`, `w`, `v`, and `t` are unchanged.
- `t` alone: no diagnostic under LF and CRLF.
- `scripts/compile-fixture.sh /tmp/rh5308ex2`: 2 of 2 compile.
- `scripts/test.sh --project architecture`: 282 passed. The first run failed with "formatter/line-breaks.md: RH5308-001 is referenced but missing from Uses"; adding the `Uses` entry fixed it.

## Output questions

_None._ Q1 was answered A, and the spec states it.

## Internal choices

- "Is itself the `true` or the `false` branch" matches the code's test, `Parent is ConditionalExpressionSyntax`. The alternative was keeping "nested in", which contradicts the code and existing tests.
- RH5308-004's "one further level for each nested conditional" is left alone. It describes the formatter's layout, which the fix delegates to, not the analyzer's predicate.
- The P11 link in FMT-BREAK-018 is kept because it justifies the formatter doing more there.
- This supersedes the earlier handover's note that the parenthesized case is "left unspecified": it is now specified as not reported (`t`).

## Follow-up candidates

_None._
