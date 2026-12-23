Role: spec author
Commit: b142e00
Verdict: change doc written

Repair round 1, follow-up: decision 15 replaces the "whatever follows" part of decision 11.

## Changed requirements

- SHARED-BLANK-011 — A blank line that keeps a directive valid is not removed — changed: the line is kept only where a directive, a comment, or disabled text follows the run in the same token's leading trivia. Directly in front of the token itself, the blank lines go. What follows is read on the result, without the directive lines a fix removes. One example added on that side. It still needs its covering test.
- FMT-BLANK-010 — changed: "whatever the next line holds" dropped from the pointer.
- RH5022-004, FMT-BLANK-007, SHARED-FIX-007, SHARED-DIAG-010 — unchanged: they point to SHARED-BLANK-011 without repeating its boundary, and the RH7303 example has a `#pragma` behind the region, so it stays valid.
- Change doc: the class in *What*, the sentence below the example of *a blank line that a directive needs*, and the decision of that name.

No rule page changed.

## Examples for the tests

- SHARED-BLANK-011: every example. The new pair (`{ /** a */ /* b */ /// c`, blank line, closing brace) holds for the RH5022 fix and the formatter.

Cells without an example of their own:

- Kept: `{ /** a */ /* b */ /// c`, blank line, then a comment line (`// d` or `/// d`) in front of code.
- Removed by the RH5022 fix: the same brace line, blank line, then `a++;`. In the formatter this input is not in the class, because FMT-DOC-001 first moves `/// c` onto its own line; the closing brace is the case that reaches the blank-line phase.
- Removed by the formatter, no brace in front: `/* b */ /// c` on its own line, blank line, closing brace.
- RH7303: a region behind the brace line with only `a++;` behind it leaves no blank line; with a `#pragma` behind it, one stays (SHARED-FIX-007).

This supersedes `11-spec-author.md`, *Internal choices*, second line.

## Examples checked

All on head, before the repair is built.

- SHARED-BLANK-011, new pair: `scripts/compile-fixture.sh` compiles the input; `scripts/apply-fix.sh RH5022` (LF and CRLF) and `scripts/format.sh`, run twice, give the example's output.
- The removed cells above: `apply-fix.sh RH5022`, `apply-fix.sh RH7303`, and `format.sh` already give these outputs. The kept cell with `// d` is removed on head, by the RH5022 fix and the formatter.
- The *Why* on comments: `/// d` below the brace line, followed by `#if`, is CS1040 without the blank line and compiles with it (`compile-fixture.sh`).
- `scripts/test.sh --project architecture`: 366 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, for the missing test of SHARED-BLANK-011.

## Output questions

_None._

## Internal choices

- "Follows" is read on the result, not on the input: a removed `#region` line does not count, so the fixes keep `main`'s removal in front of code. Alternative: read the input, which would keep the line behind every removed region.

## Follow-up candidates

_None._
