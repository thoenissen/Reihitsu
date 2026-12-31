Role: spec author
Commit: dabf88ab (production code as audited at 83c41619)
Verdict: spec written

Repair round 1: a clarification of one requirement on decision 11 and maintainer answer 15.

## Changed requirements

- SHARED-HEADER-006 — An element at a syntax error is not reported — clarified. The compiler's error decides, not the skipped text. An error about text the parser skips in the gap counts also when it is located at the next element; text skipped without any error, and a warning, do not silence the rule.

The change doc states the same in its section 12 and in the decision *An element at a syntax error is not reported*. No requirement ID, `Uses` row, or code owner changed. The rule pages stay: they do not mention syntax errors.

## Examples for the tests

SHARED-HEADER-006, three new inputs (a slash separates two lines):

- `using System;` / `#pragma foo` / `)` / `class C;` — RH5051 reports.
- `using System;` / `)` / `class C;` — not reported.
- `[assembly: System.CLSCompliant(true)]` / `using class C;` — RH5052 does not report.

## Examples checked

- SHARED-HEADER-006 and change doc section 12, `#pragma foo` / `)`: `scripts/compile-fixture.sh` compiles the input and the fix result. `scripts/apply-fix.sh RH5051`: one action, one iteration, the result the change doc shows, under LF and CRLF; the result is not reported again. `scripts/format.sh` writes the same text, and so does the formatter of the base `27e63c0`.
- SHARED-HEADER-006, `)` alone: a syntax error by design, CS1022 at (2,1). `apply-fix.sh` answers `parse-error`, so the silence was not run.
- SHARED-HEADER-006, `using class C;`: a syntax error by design, CS1041 at (2,7), the `class`. `apply-fix.sh` answers `parse-error`; by `10-auditor.md` and `11-test-implementer.md`, RH5052 still reports it today, which is finding 1.

## Output questions

_None._ Decision 11 covers the report. Where the fix writes the blank line follows from answer 7: the fix writes what the formatter writes.

## Internal choices

- The place of the blank line, below the `)` and not above the `#pragma`, is shown in the change doc only. FMT-BLANK-026 does not mention skipped text; without the `)`, the blank line goes above the `#pragma foo`. The alternative, a sentence in FMT-BLANK-026, would specify a rare shape this run does not change.
- For the lead to route: the next element on the line of the skipped text, which compiles:

  ```csharp
  using System;
  #pragma foo
  ) class C;
  ```

  RH5051 reports it, and one application of its fix writes only a line break in front of `class`; the blank line needs a second application (`apply-fix.sh`: 2 iterations). SHARED-FIX-001 asks for one application, and SHARED-HEADER-004 for an empty line. Recommendation: withhold the fix when the next element does not start its line, as SHARED-HEADER-007 does behind a comment, and state it there; the shape is rare (`sdd/policy.md`, *Code-fix coverage*). Alternative: insert both line breaks at once. No requirement was written for it, since the task was SHARED-HEADER-006 alone.

## Follow-up candidates

- The formatter needs two passes for the input above: the first writes `class C;` on its own line without the blank line, the second adds it. The CLI reaches it. The formatter of the base `27e63c0` does the same, so this run did not cause it. No code is damaged; no corpus hit.
