Role: spec author
Commit: 823829d30e70e80157cfdb175aacbfd66a22bc8e
Verdict: spec written

Amendment for the skeptic's internal choices 1 to 3 (`02-skeptic.md`; lead's decision 6). The change doc `sdd/changes/2026-12/brace-fixes-other-builds.md` now has `Status: Accepted`.

## Changed requirements

- SHARED-FIX-008 — example only: the RH7107 accessor move across a `set` body with `#if NEVER` / `_a = 1;` / `#endif`, withheld with one LF in a CRLF document and offered with uniform line endings. The statement is unchanged.
- SHARED-BRACE-004 — clarified: the three conditions stand besides the one for a directive between the header and the body, for which SHARED-BRACE-003 already withholds the fix. No output differs.
- Change doc, input 3 — one paragraph added: with `if (a) if (b) M(a, b);` on one line in front of the group, neither body gets a fix afterwards.

## Examples for the tests

- SHARED-FIX-008, new example: already pinned on both sides by `FixMovesTheGetAccessorInFrontOfASetAccessorWithDisabledTextInItsBody` and `NoCodeFixWhenDisabledTextOfTheCrossedAccessorHoldsAnotherLineBreak` in `RH7107PropertyAccessorsMustFollowOrderAnalyzerTests`.
- SHARED-BRACE-004 with SHARED-BRACE-003, RH5405: the one-line input of the change doc; both bodies are reported, and neither gets a fix.
- Otherwise as in `01-spec-author.md`.

## Examples checked

- SHARED-FIX-008, uniform line endings: `scripts/apply-fix.sh RH7107`, LF and CRLF — `fixed`, and the diff gives the example's output. `scripts/compile-fixture.sh`: input and output compile.
- SHARED-FIX-008, LF behind `_a = 1;` only: `apply-fix.sh` normalizes each arm's line endings, so it cannot show the mixed document. Checked through the existing tests instead: `scripts/test.sh --project analyzer`, filtered to the RH7107 test class and `TestCategory=SHARED-FIX-008` — 7 passed, 0 failed. The input compiles.
- Change doc, one-line form of input 3: `scripts/apply-fix.sh RH5405`, LF and CRLF — today `fixed (1 action(s), 2 iteration(s))` with the *before* the doc names; `--diagnostics-only` reports both bodies; the input compiles. The *after* is not built yet.
- `scripts/test.sh --project architecture`: Failed!  - Failed:     1, Passed:   367, Skipped:     0, Total:   368. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`: SHARED-BRACE-004 has no test yet. After this run, only the word order of the clarified SHARED-BRACE-004 sentence changed; its requirement IDs did not.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
