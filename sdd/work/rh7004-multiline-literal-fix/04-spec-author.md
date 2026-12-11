Role: spec author
Commit: 47a9ba5
Verdict: spec written

Amendment on the maintainer's batch-2 answers 1B, 2B, 3B (`00-lead.md`, *Maintainer answers*) and lead decisions 6 and 7. The prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore.

Change doc `sdd/changes/2026-12/moved-strings-and-comments.md`: `Status: Accepted` (set on the lead's instruction). Changes:
- *What* now states the 1B rule for raw strings.
- *What* now states that the layout-only mode and the SHARED-FIX-013 fixes are unchanged.
- Two RH7004 inputs were added under *Visible output changes*: a raw string opened behind `*/`, and a raw string in a `$@"` hole. A sentence was added for the RH3004 block body.
- Three new *Decisions*: "A raw string literal moves as the line of its opening quotes" (batch 2, 1B; A and C rejected), "No shape is declared unsupported" (batch 2, 2B and 3B), and "Only the RH7004 fix and the RH3004 block body change" (lead decision 6).

Rule pages: unchanged, for the same reason as in `02-spec-author.md`.

## Changed requirements

- SHARED-FIX-007 — *Moved code* — changed.
  - A line inside a raw string literal now moves exactly as the line of the literal's opening quotes moves: by the shift where that line moves, not at all where it keeps its column.
  - The opening line is classified like any other line. It also moves inside a hole of a non-raw interpolated string. It keeps its column behind the end of a verbatim or non-raw interpolated string, or of a comment, that spans lines. For nested raw literals, the innermost raw literal decides.
  - The difference from FMT-PIPE-035 is stated: the formatter's own rule and the SHARED-FIX-013 fixes are not decided here.
  - In a raw literal that moves, a whitespace-only line in an interpolation hole is now a blank line, written empty (decision 6).
  - The "any other string literal" sentence now excepts lines inside a raw literal nested in it (skeptic wording point).
  - The *Why* states the RH5202 reason.
- RH7004-007 — clarified. A tab in front of a raw-string line that keeps its column does not withhold the fix. The *Why* now limits the tab class to raw lines that move.
- RH7004-008 — changed.
  - Bullet 1: raw lines move as the opening line does.
  - Bullet 2: excepts a raw literal nested in a hole.
  - The *Why* was extended.
  - Two new examples: a raw string in a `$@"` hole moves, and a raw string opened behind `*/` keeps its lines.
- RH3004-006 — changed.
  - The "stays" bullet adds a raw literal whose opening quotes stand on a line that stays, and excepts a raw literal nested in a verbatim or interpolated string.
  - The "moves" bullet is limited to raw literals opened on a moving line.
  - The summary sentence, the tab paragraph, the whitespace-only sentence, and the *Why* were adjusted to match.
- RH3004-007 — changed.
  - The block-body bullet now says the literal moves as its opening line does.
  - New example: a raw string opened behind the end of a verbatim string's later line keeps its lines while `Run(@"a` moves +11. This is the skeptic's `in_3004.cs` / `out_3004.cs` under 1B.
- RH3004-008 — clarified. The *Path* bullet reads "a raw string literal as the line of its opening quotes". Its conditions are unchanged (2B, 3B: nothing is declared unsupported, and the local refusals stay).

No requirement ID was added, removed, or retired.

## Examples for the tests

- RH7004-008: the two new examples (raw in a `$@"` hole: moves; raw behind `*/`: keeps). The earlier eight blocks are unchanged.
- RH3004-007: the new block-body example (raw opened behind a verbatim string's end: keeps).
- The other cells for the 1B rule are in `03-skeptic.md`, *Breaking inputs* (FC-007 table rows; RH7004 and RH3004 cell tables). The FC-007 rows now expect "literal stays as written" and no RH5202 in the result.

## Examples checked

Fixtures are in `/tmp/sa4/in` and `/tmp/sa4/out`: `h7004` (hole), `c7004` (comment tail), `v3004` (verbatim tail, RH3004).
- `scripts/apply-fix.sh RH7004 /tmp/sa4/in`: `no-fix-offered` for `h7004` and `c7004` (LF, CRLF). The change is not built yet.
- `scripts/apply-fix.sh RH3004 /tmp/sa4/in`: `no-fix-offered` for `v3004` (LF, CRLF).
- `scripts/compile-fixture.sh` on the inputs and the outputs: all 6 compile.
- `scripts/apply-fix.sh --diagnostics-only RH5202` on the inputs and the outputs: no diagnostic. The hole example was re-indented so its raw lines sit under the opening quotes, so RH5202 is clean before and after.
- `scripts/format.sh` on a copy of the outputs, run twice:
  - `h7004`: stable apart from the final line break.
  - `c7004`: also gains a blank line after the multi-line statement.
  - `v3004`: realigns the raw literal and breaks the argument list.
  - Whole-document formatting does these to the inputs as well. Moved code keeps its layout (SHARED-FIX-007), so the examples correctly do not show them.
- The change doc's two new RH7004 blocks are byte-identical to the RH7004-008 ones (checked by script).
- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered` ("RH7004-008: no test covers it"), as in `02-spec-author.md`. The test implementer clears it.

## Output questions

_None._ Every output in this pass follows answer 1B, 2B, or 3B, or lead decision 6. The output of the whitespace-only hole line differs only in trailing whitespace.

## Internal choices

- A comment line in column 0 inside a hole of a raw literal still keeps its column, as FMT-PIPE-035 and `02-spec-author.md` had it. 1B speaks of the literal's lines, and that line is code in a hole, not literal text. Alternative: it follows the literal's opening line too.
- The whitespace-only hole line is written empty only where the literal moves. Where the literal keeps its column, every line stays exactly as written, which matches 1B's "the literal stays as written". Alternative: always write it empty.
- The FMT-PIPE-035 difference is stated in SHARED-FIX-007 rather than by changing FMT-PIPE-035, per decision 6 (the formatter is unchanged). The implementer shares the classification and adds the "follow the opening line" step for the two fixes only.

## Follow-up candidates

_None new._ I tried to check whether the layout-only mode (FMT-PIPE-035) has the same RH5202 class for a SHARED-FIX-013 part. I probed one RH5102 input. It fell back to the full layout, so it did not reach the class, and I am not filing anything unverified.

## Amendment (lead decision 8)

The first internal choice above is reversed by lead decision 8. Now a comment line in column 0 that starts in a hole of a raw string literal follows the literal, as every other line of it does: it moves exactly as the line of the literal's opening quotes moves. Lines inside a non-raw string or inside a comment that spans lines, nested in a hole, still keep their column. Edits:
- SHARED-FIX-007 *Moved code*: the column-0 exception inside a raw literal is replaced by the sentence above.
- RH3004-006 "stays" bullet: a column-0 comment line stays "unless it starts in a hole of a raw string literal".
- The change doc: one paragraph under *Only the RH7004 fix and the RH3004 block body change*.

RH7004-007 and RH7004-008 did not repeat the exception, so they are unchanged. No requirement ID references changed. The other two internal choices were accepted by decision 8.
