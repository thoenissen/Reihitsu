Role: spec author
Commit: 0f07a9d9b6372df8a3a8e4a9d7a79e9f1f051e30
Verdict: change doc written

Repair round 2, the documentation side of decision 27 (auditor 19, finding 5 and the multi-line initializer hint). My prompt named the change. It carried no suspected cause and no hoped-for verdict. I worked from `00-lead.md`, `19-auditor.md`, `14-spec-author.md`, the specs, and measurements under `/tmp/p9s20`. The change doc stays `Status: Accepted`. No rule page changes: the change is a rare-class withholding plus a fallback that keeps `main`'s output.

## Changed requirements

- **RH5417-003: no change.**
  - It already names the initializer behind the accessor list as a part (SHARED-FIX-013).
  - SHARED-FIX-013 (*Withholding*) already withholds the fix for a multi-line part with a tab in front of a moving line, and for a tab in front of a moving line above a part.
  - SHARED-FIX-013 keeps the lines above every part with it, unless the rule's spec says otherwise. RH5417-003 does not.
  - The multi-line fallback is inherited through the FMT-PIPE-035 citation, as in RH5403-003.
- **Change doc `sdd/changes/2026-12/layout-fix-headers-keep-their-code.md`**:
  - *What*, bullet "New withholding for a rare class": names the RH5417 initializer. The fix is withheld for (a) a multi-line initializer with a tab in front of a moving line and (b) a tab in front of a moving line above the initializer. It is still offered for a one-line initializer on its own line with a tab in front of it.
  - *Section 11*: retitled, and a new RH5417 input added that holds both (a) and (b). "Before" was measured on 035a71b; "after" is withheld. The section now also has a sentence for the offered side.
  - *Section 15*: two new inputs.
    - A multi-line initializer that keeps its lines and moves as one piece with its `=`. "Before" (035a71b) lays out `1,` / `2`. "After" keeps `1,  2`, shifted.
    - A multi-line initializer that cannot keep its lines. It falls back under FMT-PIPE-035 (*A part that cannot keep its lines*), and before and after are the same.
  - The measurement note names 035a71b for the new inputs.
  - Decision "A rare class: a header that spans lines with a tab in it" now names the initializer.

## Examples for the tests

These are proposed names, all in `RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests`. The analyzer test file uses C# 14 `field`.

**Required by decision 27:**

- `VerifyNoFixIsOfferedForAMultiLinePropertyInitializerWithATabInFrontOfALine` (cell a, `VerifyNoCodeFixIsOffered`).
  - Input: the `P` member of the section 11 RH5417 input.
  - Expect one RH5417 diagnostic on the getter's `{`.
- `VerifyATabInFrontOfAOneLinePropertyInitializerOnItsOwnLineWithholdsNothing` (the other side; the fix is offered).
  - Input: `class C⏎{⏎    public int P { get { return field; } }⏎→=  5;⏎}`.
  - Output: the section 15 layout ending in `    } =  5;`.

**Optional (the lead decides):**

- `VerifyNoFixIsOfferedForATabInFrontOfACommentLineAbovePropertyInitializer` (cell b).
  - Input: the `Q` member of the section 11 input.
  - The shared helper owns this arm.
- `VerifySpecificationExampleOfAMultiLinePropertyInitializerMovesAsOnePiece`.
  - Input: the first new input of section 15.
  - Output: the section 15 "after".
- `VerifyAMultiLinePropertyInitializerThatCannotKeepItsLinesIsLaidOut`.
  - Input: the second new input of section 15.
  - Output: the section 15 "before" of the first input.

**Existing tests whose expectation changes:** none.

## Examples checked

All fixtures are under `/tmp/p9s20`. Every arm ran under LF and CRLF, with identical results.

- **Section 11, RH5417 input (combined P and Q), extracted from the change doc.**
  - HEAD: `apply-fix.sh RH5417` gives `no-fix-offered`.
  - 035a71b worktree: fixed, with exactly the "before" shown (2 iterations).
  - `compile-fixture.sh`: compiles.
- **Cell (a) alone.** `no-fix-offered` at HEAD. Fixed at 035a71b.
- **Cell (b) alone.** `no-fix-offered` at HEAD. Fixed at 035a71b, giving `}⏎⏎        // c⏎        = 5;`.
- **One-line initializer with a tab.** Fixed at HEAD, giving `} =  5;`. Compiles.
- **Section 15, the multi-line input that keeps its lines.**
  - HEAD gives the "after" shown.
  - 035a71b gives the "before" shown.
  - Compiles.
- **Section 15, the fallback input.** HEAD and 035a71b give the same output: `1,` / `2` on lines of their own, matching the first input's "before". Compiles.
- **`scripts/test.sh --project architecture`**: 302 passed, 0 failed.

## Output questions

_None._ Decision 27 is a rare-class withholding (RH5601 reports the tab). The fallback keeps `main`'s output.

## Internal choices

- **RH5417-003 left unchanged.** It reaches the withholding, the lines above, and the fallback through SHARED-FIX-013 and FMT-PIPE-035 by citation. Restating them would make a second copy. The alternative was a sentence in RH5417-003 naming the initializer's tab withholding.
- **Section 11, one combined input for cells (a) and (b)** instead of two blocks. The "before" is measured on the combined file.

## Follow-up candidates

_None._
