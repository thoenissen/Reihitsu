Role: spec author
Commit: 3fd7c28b5746601d92bb1e12eafb7dbfa2a03721
Verdict: spec written

Repair round 1. My prompt named the change: the spec side of decisions 23 to 26. It carried no suspected cause and no hoped-for verdict. I worked from `00-lead.md` (decisions 23–26), `13-auditor.md`, `07-spec-author.md`, the specs, and measurements under `/tmp/p9s14`. The change doc stays `Status: Accepted`. No rule page changes: every change is a corner case (a withheld fix for a rare class, a fallback that keeps `main`'s output, and an initializer behind block-bodied accessors).

## Changed requirements

- **RH5110-003 — changed** (decisions 23 and 24).
  - New bullet *Code that cannot keep its lines* (decision 24). Where the code in front of the first clause or the code behind the last clause spans lines, and one of its later lines would start left of the declaration's line, that code is laid out as formatting lays it out, as on `main`. This covers a line written that way and a line that lands there once the code moves. The bullet cites FMT-PIPE-035, *A part that cannot keep its lines*, which FMT-PIPE-038 keeps. So an expression body becomes a block body. The other side: every later line at or right of that indentation keeps the code. The bullet points to FMT-PIPE-035 for which lines count.
  - *Behind the last clause*: the "neither turns an expression body into a block body …" sentence now starts with "Apart from code that cannot keep its lines".
  - New paragraph after the refused-shape paragraph (decision 23). The fix MUST NOT be offered where either piece of code spans lines and has a tab in front of a line that moves. The paragraph points to SHARED-FIX-013 (*Withholding*) for which lines move and which tab withholds nothing. Lines above the code do not stay with it, so a tab in front of them withholds nothing. This matches the `keepsLinesAboveParts: false` call the auditor suggested.
  - *Why*: one sentence for the fallback and one for the tab.
  - *Uses*: SHARED-FIX-013 added.
  - New examples:
    - The wrapped expression body that falls back, and its other side, which keeps its expression body and moves `2);` by the shift.
    - A tab in the header (`U>`) and a tab in the body (`T _x;`), which withhold the fix, and the other side: a tab in front of a `#pragma` line, where the fix is offered and the tab is kept. The examples contain real tab characters, as `shared/code-fixes.md` does.
- **RH5417-003 — clarified** (decision 25). The code behind the accessor list's closing brace is now named as a part: a property's initializer, from `=` through the semicolon. The gap in front of it is laid out (FMT-PIPE-035). New example: `} }  =  5;` becomes `} =  5;`.
- **FMT-PIPE-038 — changed** (decision 26).
  - *The rest of the mode* no longer says that a phase decides a construct's shape "on the part as written".
  - A new paragraph says that no caller of the variant has a construct of the target whose shape a phase decides from a part's lines, so the requirement does not decide that case. The reason: RH5110's own tokens are its clauses, and every list lies inside a part or a clause. This follows the "does not decide that case" pattern of FMT-PIPE-035.
- **FMT-PIPE-035 — clarified** (decision 23). The tab sentence now cites "(SHARED-FIX-013, RH5110-003)". Its scope sentence now also covers the parts the RH5110 fix passes (FMT-PIPE-038). Without this, the sentence "no caller passes a part … with a tab" would have rested on SHARED-FIX-013 alone, and RH5110 is not a SHARED-FIX-013 fix.
- **Change doc `sdd/changes/2026-12/layout-fix-headers-keep-their-code.md`**
  - *Affected requirements*: the FMT-PIPE-035 entry names the tab sentence.
  - *What*:
    - The RH5110 bullet names the fallback exception.
    - The RH5417 bullet names the initializer as a part.
    - The rare-class bullet adds RH5110: its code in front of the clauses and behind them, the body included.
  - Measurement note: it now names 035a71b for the new inputs.
  - *Section 2*:
    - New input that keeps its expression body. "Before" is a block, measured on 035a71b; "after" keeps the expression body.
    - New input that falls back: "before and after" are the same.
    - One sentence on a header line written left of the declaration's line.
  - *Section 11*: retitled. It adds the RH5110 tab input, with "before" measured on 035a71b (`class C<T, U>⏎    where T : class;` …) and "after" withheld, plus the `#pragma` other side.
  - *Section 15* (new): RH5417, the initializer behind the accessor list. Before: `} = 5;` (035a71b). After: `} =  5;`.
  - *Decisions*:
    - The P9 list now covers sections 12 to 15.
    - The tab decision covers RH5110.
    - New decision: "Code around RH5110's clauses that cannot keep its lines is laid out as on `main`".

## Examples for the tests

- **RH5110-003**:
  - **Fallback**, both sides. Seeds: the wrapped expression body with `2);` in column 8 (falls back to a block), and `2);` in column 38 (keeps the expression body, `2);` lands in column 31).
  - **Header written left of the declaration's line**, named in the change doc: `void P<T>(int a,⏎int b) where T : class` with a body `int  x  =  a;`. The header is laid out (`int b)` under `int a`) and the body keeps `int  x  =  a;`. This is measured on HEAD.
  - **Tab, withheld**: one test for the header (`class C<T,⏎→U> where …`) and one for the body (`{⏎→T _x;⏎}`). Each is reported, and no code fix is offered.
  - **Tab, other side**: the `#pragma` line indented with a tab. The fix is offered and the tab is kept.
- **RH5417-003**: the property initializer example.
  - It needs C# 14 `field`. `scripts/compile-fixture.sh` compiles it at the default language version.
  - It reports two RH5417 diagnostics, at (3,24) and (3,46), and both are fixed in one iteration.
- **Formatter**:
  - Delete `ReihitsuFormatterLayoutOnlyModeKeptLineBreaksTests.ParameterListDecidesItsShapeOnAPartThatKeepsItsLineBreak` (decision 26).
  - FMT-PIPE-038 stays covered by the other six tests tagged with it.
- **Existing tests whose expectation changes**: none.
  - No RH5110 test input holds a tab (checked with `grep` for a tab and `\t` over `tests/Reihitsu.Analyzer.Test/Formatting/RH5110*.cs`).
  - No RH5417 test has a property initializer (no `field`, no `} =`).

## Examples checked

Fixtures are in `/tmp/p9s14`. Every run was under LF and CRLF, which gave identical results.

- **RH5110 fallback, column-8 input.**
  - `apply-fix.sh RH5110` at HEAD and on a worktree of 035a71b gives the block output shown, identical on both.
  - `compile-fixture.sh` shows it compiles.
- **RH5110 fallback, other side (column-38 input).**
  - At HEAD, `apply-fix.sh` gives the "after" shown.
  - At 035a71b, it gives the block output, which is the "before" shown.
  - Input and output compile. `--diagnostics-only` reports no diagnostic on the output and one diagnostic at the marked span on the input.
- **RH5110 header written left.** `apply-fix.sh` at HEAD gives `int b)` aligned under `int a`, and the body is kept.
- **RH5110 tab, withheld example.**
  - The input compiles, and its diagnostics are at the marked spans: (2,5) and (6,12).
  - At HEAD the fix is still offered: it gives ` U>` and ` T _x;`, with the tab turned into one space. That is the auditor's finding 1, and decision 23 is not built yet.
  - At 035a71b it gives the section 11 "before".
  - The "withheld" outcome itself is unverified until the fix is built.
- **RH5110 tab, `#pragma` other side.** `apply-fix.sh` at HEAD gives exactly the output shown, with the tab kept. The output compiles and gets no diagnostic.
- **RH5417 initializer.**
  - At HEAD and at 035a71b, `apply-fix.sh RH5417` gives `} = 5;`, which is the section 15 "before".
  - The "after" (`} =  5;`) is derived, because decision 25 is not built. It compiles and gets no RH5417 diagnostic.
- **`scripts/test.sh --project architecture`**: 302 passed, 0 failed.

## Output questions

_None._
- Decision 23 is a rare-class withholding.
- Decision 24 keeps `main`'s output.
- Decision 25 is decided by RH5417-003 as written.
- Decision 26 changes no output.

## Internal choices

- **FMT-PIPE-038**: I replaced the dropped clause with a "this requirement does not decide that case" paragraph rather than deleting it silently. Without the paragraph, "everything else FMT-PIPE-035 states holds" would still pull in FMT-PIPE-035's *The shape around the parts*. Alternative: delete the clause only.
- **RH5110 tab rule**: written by reference to SHARED-FIX-013 (*Withholding*), not restated. Alternative: restating the line classification, which would be a second copy.
- **RH5110 fallback**: stated for both pieces of code, not only for code that moves. Measured: a header line written left of the declaration's line falls back too. Alternative: only the moving case, as the auditor phrased it, which would leave the header case unspecified.
- **FMT-PIPE-035 tab sentence**: now names RH5110-003 and FMT-PIPE-038. This is a citation fix that the decision 23 withholding makes true.
- **RH5417 initializer gap**: the gap in front of the initializer is laid out (`}  =` becomes `} =`), because a part's surrounding gap belongs to the phases (FMT-PIPE-035), as for the header's gap in front of `{`.

## Follow-up candidates

_None._
