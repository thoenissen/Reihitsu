Role: spec author
Commit: ff66fa44e1c2e35ed6452c3f9a5f1a4dda2265fb
Verdict: change doc written

Change doc: `sdd/changes/2026-12/brace-fixes-other-builds.md` (`Status: Draft`).

## Changed requirements

- SHARED-BRACE-004 — The fix is withheld where the braces could change another build — added
- SHARED-BRACE-002 — changed: names SHARED-BRACE-004 next to SHARED-BRACE-003
- SHARED-BRACE-003 — changed: a conditional directive inside the body is decided by SHARED-BRACE-004; its two conditional-group examples left for SHARED-BRACE-004, and a `#pragma` pair wholly inside the body takes the place of the "keeps the fix" example
- SHARED-FIX-008 — example only: the RH5406 example with `#if NEVER` inside the body is removed, because the fix is now withheld there under every line ending. The statement is unchanged.

Rule pages are unchanged: a withheld fix is covered by `documentation/rules/general-notes.md`.

## Examples for the tests

- SHARED-BRACE-004, all examples: RH5405, RH5406, RH5407, both sides of each condition
- SHARED-BRACE-003: the `#pragma warning` pair wholly inside the body

Existing tests whose expected value or tag the changed requirements touch:

- `RH5406…Tests.FixIsOfferedForAConditionalGroupWhollyInsideTheBody` — asserts the fix; SHARED-BRACE-004 withholds it
- `RH5406…Tests.FixIsOfferedForDisabledTextOfTheBodyWithTheLineEndingOfTheDocument` — asserts the fix; SHARED-BRACE-004 withholds it
- `RH5406…Tests.NoFixIsOfferedForAnotherLineBreakInsideDisabledTextOfTheBody`, `RH5406…Tests.NoFixIsOfferedForAConditionalGroupThatEndsBehindTheBody`, `RH5406…Tests.NoFixIsOfferedForAConditionalGroupThatStartsInFrontOfTheBody`, `RH5407…Tests.NoFixIsOfferedForAConditionalGroupThatEndsBehindAnElseBody` — expected values stay; the reason is now SHARED-BRACE-004, their tags name SHARED-BRACE-003

## Examples checked

Every block of SHARED-BRACE-004, the new blocks of SHARED-BRACE-003, and every block of the change doc were run as files of their own.

- `scripts/compile-fixture.sh`: 25 of 25 compile.
- `scripts/apply-fix.sh --diagnostics-only` for RH5405, RH5406, RH5407: the reported spans are the marked ones.
- `scripts/apply-fix.sh` (LF, compared by text): the outputs of SHARED-BRACE-003 (`#pragma` pair) and of the SHARED-BRACE-004 example with an `#if` behind an `if` with `else` and an `#else` behind the body are today's results; every *before* of the change doc is today's result.
- Results not built yet (they compile; not comparable with today's fix): the two partial results of SHARED-BRACE-004 (RH5405 body on one line, RH5405 header with an operand) and *after* of input 3 of the change doc.
- `scripts/format.sh` once on the withheld inputs: the formatter leaves every body unbraced that SHARED-BRACE-004 withholds, and braces the ones that keep the fix. Same for the `#if Y` group behind `#endif` that the text describes.
- Damage of today's fix in the other build, from compiling its results with `#define X`: header group — CS1002; `try` with `finally` — CS1513; `else` body (RH5407) and `try` before the outer `else` — do not compile. The `else` behind `if (b)` and the group in front of an `else` inside the body compile with a different meaning (read from the braces, not executed).

`scripts/test.sh --project architecture`: Failed!  - Failed:     1, Passed:   367, Skipped:     0, Total:   368, Duration: 56 s. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`: SHARED-BRACE-004 has no test yet.

## Output questions

_None._ The change doc lists five visible changes; each only withholds a fix for a rare class (a conditional directive in or behind an unbraced body), and the maintainer's recorded answer covers them: *What cannot be formatted safely is not formatted* in `sdd/changes/2026-12/brace-embedded-statements.md` states that such a body stays unbraced for every owner, also where the braces would do no harm, and that a further shape of this kind needs no question of its own.

## Internal choices

1. All three conditions of FMT-STRUCT-003 that reach an `if` or `else`, not only the `#if` directly behind the body that the issue names. The other two break another build today (above). Alternative: only the issue's condition. Consequence: SHARED-BRACE-003 and SHARED-FIX-008 showed the fix offered for a group inside an argument list, where it does no harm; it is now withheld, as the formatter leaves that body unbraced.
2. A requirement of its own instead of a further case of SHARED-BRACE-003, as the issue's "Done when" asks, because its reason differs. Alternative: a sixth case in SHARED-BRACE-003.
3. SHARED-BRACE-004 refers to FMT-STRUCT-003 for the conditions and explains only what they mean for `if` and `else`. Alternative: a full second statement.
4. The SHARED-FIX-008 example is removed without a replacement: the other moving fixes checked (RH7004, RH7309, the ordering rules) are withheld for conditional directives or disabled text as well, by their specs. The words "or inside disabled text" stay in the statement and stay true.

## Architecture findings

- The formatter and the brace fixes share one decision: which body next to a conditional directive gets no braces. Its checks are private members of the formatter's `ControlFlowBraceTransform`, plus `ReihitsuFormatterHelpers.StartsConditionalGroup`. Code fixes may not call a transform (FMT-PIPE-009, `sdd/formatter-architecture.md`), so building SHARED-BRACE-004 in `StatementBracesCodeFixProviderBase` alone would create a second copy of the rule (FC-015). Input on which the two disagree today: every input of the change doc.

## Follow-up candidates

_None._
