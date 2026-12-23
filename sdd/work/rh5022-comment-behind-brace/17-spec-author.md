Role: spec author
Commit: 70fc1af
Verdict: change doc written

Repair round 1, follow-up: decision 20, on finding 1 of `16-spec-checker.md`. No code and no test changed.

## Changed requirements

- SHARED-BLANK-011 — A blank line that keeps a directive valid is not removed — clarified: the formatter's one exception is where FMT-BLANK-018 removes the blank lines above a comment glued to a token; the RH5022 fix and the fixes of SHARED-FIX-007 leave the line there. *Why* extended, one example added, FMT-BLANK-018 added under `Uses`.
- FMT-BLANK-018 — A comment glued to a token belongs to the token's line — clarified: where it removes the blank lines above a glued comment, it does so also below a `///` comment where SHARED-BLANK-011 otherwise keeps one.
- FMT-BLANK-007, FMT-BLANK-010 — unchanged: "A blank line that SHARED-BLANK-011 keeps stays" is now exact, because SHARED-BLANK-011 holds the exception. RH5022-004, SHARED-FIX-007, and SHARED-DIAG-010 stay true for the same reason.
- Change doc: *What* (the rare class), the sentence below the example of *a blank line that a directive needs*, the decision of that name, and FMT-BLANK-018 under `Affected requirements`.

No rule page changed.

## Examples for the tests

- SHARED-BLANK-011, new example (`{ /** a */ /* b */ /// c`, blank line, `/* d */ }`). The code already behaves so. No test in `tests/` holds this shape; the coverage check passes without one, because both requirements have other tests.

## Examples checked

- SHARED-BLANK-011, new example, and finding 1's input (the same with `/* d */ }` in column 1): input and output compile (`scripts/compile-fixture.sh`).
  - `scripts/apply-fix.sh RH5022`, LF and CRLF: `no-fix-offered`, so the line is reported and no fix is offered.
  - `scripts/format.sh`: removes the blank line and gives the example's output (`/* d */ }` indented by four spaces); a second run changes nothing.
- Boundary of the exception, `scripts/format.sh`, second run without change, every output compiles:
  - removed: `a++;`, blank line, `/* b */ /// c`, blank line, `/* d */ }` (no brace in front);
  - kept: `// x` on its own line between the run and `/* d */ }`; `/** d */ }` (not glued); an `#if` group between the run and `/* d */ }`; a `#pragma` in the same gap above `/* b */ /// c`.
  - `apply-fix.sh RH5022` offers no fix for any of these behind a brace.
- `scripts/apply-fix.sh RH7303`, a region between the brace line and `/* d */ }`: one blank line stays, LF and CRLF, as SHARED-BLANK-011 says of the fixes.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The exception is stated in SHARED-BLANK-011 and FMT-BLANK-018 only, by pointing to FMT-BLANK-018's own condition instead of listing tokens. Alternative: repeat it in FMT-BLANK-007 and FMT-BLANK-010.

## Follow-up candidates

_None._
