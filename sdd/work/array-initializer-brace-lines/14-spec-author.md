Role: spec author
Commit: e0613b5
Verdict: spec written

Answer 14 is carried into the spec and the change doc. The change doc stays `Accepted`; it now holds nine cases, with the syntax error as case and decision 8 and the code-fix title (9A) unchanged as 9.

## Changed requirements

- RH5310-001 — An opening brace that shares its line is reported — changed: "except in a file with a syntax error (SHARED-JOIN-002)", with an example on each side of the boundary.
- RH5310-002 — A closing brace that shares its line is reported — changed: the same exception.
- RH5310-007, RH5310-008 — deleted with their ledger lines; neither was ever on `main`.
- `Uses` of RH5310 — SHARED-JOIN-002 added; SHARED-FIX-011 removed, because only the two deleted requirements referenced it.

## Examples for the tests

- RH5310-001, last two blocks (also RH5310-002 and SHARED-JOIN-002): a syntax error elsewhere in the file, not reported; an unknown type, both braces reported and fixed.
- The seven tests tagged RH5310-007 in `RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzerTests` cover behavior that no longer exists.

## Examples checked

- RH5310-001, syntax error, and case 8, first block: `apply-fix.sh` answers `parse-error`, so it shows no diagnostics; `compile-fixture.sh` prints only CS1525 at the `;` of `_x`. Parsed only. The change is not built: `00-lead.md` records that the analyzer reports both braces of such a file today.
- RH5310-001, unknown type, and case 8, second and third block: `apply-fix.sh` gives `fixed` with the shown output, for LF and CRLF, and `no-diagnostic` on the result; `compile-fixture.sh` prints only CS0246 for `Missing`, which is the point of the example.
- `scripts/test.sh --project architecture`: 374 passed, 1 failed: `EveryRequirementReferenceNamesAnActiveRequirement`, only because of the seven tags of RH5310-007.

## Output questions

_None._

## Internal choices

- The exception stands in RH5310-001 and RH5310-002, as in RH5105, RH5106, RH5115, RH5116, RH5118, and RH7101; the alternative was a requirement of its own, which would restate SHARED-JOIN-002.
- `line-join-rules.md` and `specs/README.md` are unchanged: neither lists the rules that use SHARED-JOIN-002, and the code owners stay the same.
- `documentation/rules/RH5310.md` is unchanged: it says nothing about files with syntax errors, which are a corner case.

## Follow-up candidates

_None._
