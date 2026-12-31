Role: spec author
Commit: e4e7f4b5 (production code as audited at 83c41619)
Verdict: spec written

Repair round 1: SHARED-HEADER-006 on decision 11 and maintainer answer 15, and a new requirement on decision 12.

## Changed requirements

- SHARED-HEADER-006 — An element at a syntax error is not reported — clarified. The compiler's error decides, not the skipped text. An error about text the parser skips in the gap counts also when it is located at the next element; text skipped without any error, and a warning, do not silence the rule.
- SHARED-HEADER-008 — Text the parser skips in the gap withholds the fix — added. The specs of RH5050 to RH5053 list it under `Uses` and in their fix requirement.

The change doc states both in its section 12 and in the decisions *An element at a syntax error is not reported* and *Text the parser skips in the gap withholds the fix*. No code owner changed. The rule pages stay: they do not mention syntax errors.

## Examples for the tests

A slash separates two lines.

SHARED-HEADER-006:

- `using System;` / `#pragma foo` / `)` / `class C;` — RH5051 reports.
- `using System;` / `)` / `class C;` — not reported.
- `[assembly: System.CLSCompliant(true)]` / `using class C;` — RH5052 does not report.

SHARED-HEADER-008:

- `using System;` / `#pragma foo` / `)` / `class C;` — reported, no fix.
- `using System;` / `#pragma foo` / `) class C;` — reported, no fix.
- `using System;` / `#pragma foo` / `class C;` — reported, and the fix writes the blank line above the `#pragma`.

Until a test carries the tag SHARED-HEADER-008, `RequirementCoverageTests` fails.

## Examples checked

With `scripts/compile-fixture.sh` and `scripts/apply-fix.sh`, under LF and CRLF, on the code as audited:

- SHARED-HEADER-006 and SHARED-HEADER-008, `#pragma foo` / `)` / `class C;` and `#pragma foo` / `) class C;`: both compile, and RH5051 reports both. The fix is still offered today; decision 12 is not built yet.
- SHARED-HEADER-008, `#pragma foo` / `class C;`: compiles; one action, one iteration, and the result is the example's.
- SHARED-HEADER-006, `)` alone: a syntax error by design, CS1022 at (2,1). `apply-fix.sh` answers `parse-error`, so the silence was not run.
- SHARED-HEADER-006, `using class C;`: a syntax error by design, CS1041 at (2,7), the `class`. `apply-fix.sh` answers `parse-error`; by `10-auditor.md` and `11-test-implementer.md`, RH5052 still reports it today, which is finding 1.

## Output questions

_None._ Decisions 11 and 12 cover the shape.

## Internal choices

- SHARED-HEADER-008 is a requirement of its own, not a part of SHARED-HEADER-007: its cause is the skipped text, not a line break inside a comment.
- Text on a directive's own line, such as the `foo` of `#pragma foo`, does not withhold the fix. The alternative, withholding there too, would take away a fix whose place FMT-BLANK-026 gives.

## Follow-up candidates

- The formatter needs two passes for `using System;` / `#pragma foo` / `) class C;`: the first writes `class C;` on its own line without the blank line, the second adds it. The CLI reaches it. The formatter of the base `27e63c0` does the same, so this run did not cause it. No code is damaged; no corpus hit.
