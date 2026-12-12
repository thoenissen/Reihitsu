Role: spec author
Commit: 5966301
Verdict: spec written

This round adds the five amendments from `03-skeptic.md`, as `00-lead.md` *Decisions taken* rows 2 to 5 decide them. The prompt carried no intended fix or hoped-for verdict. I left both output questions of `02-spec-author.md` on option A, and I did not set the change doc's status (still `Draft`).

Files:
- `sdd/specs/formatter/pipeline.md` (FMT-PIPE-037)
- `sdd/changes/2026-12/kept-part-leading-comments.md`

## Changed requirements

- FMT-PIPE-037 — The layout-only mode keeps the lines above a part with the part — changed (still added by this run):
  - Row 3, skeptic row 20: the coverage sentence no longer leaves out a part whose first token stands behind a comment on its own line. *Which lines* now says the lines above the part move by the part's shift (the columns its first token moves, FMT-PIPE-035), not by the columns that comment moves. There is a new example for this case.
  - The "as written and in the result" restriction is gone. It is replaced by a coverage statement: no caller that asks for the lines above its parts has the phases join a part onto the line in front of it. RH5404, RH5403, RH5417, and RH5305 each put the parts on lines of their own, and I found no rule that joins.
  - Row 4: *Why* now bases the `///`-behind-code boundary on where the comment stands (on the line of the code in front, not above the part). The old reason was "a shape the formatter relocates", which conflicted with keeping `/* c */ /// …` above a part (skeptic row 8). *Columns* now reads "a line of a `///` comment whose marker does not start in column 0".

## Change doc amendments

- Row 2: RH5107 and RH5109 are named next to RH5101 and RH5102 as fixes that never reach the case (RH5107-004, RH5109-004 withhold for a comment or directive in the parameter list).
- Row 3: *What* (boundary bullet) and a new decision, "A comment in front of the part's first token does not decide the shift". The new *Visible output changes* 11 shows it.
- Row 4: the boundary decision and the matching alternative now give the reason by where the line stands.
- Row 5: new *Visible output changes* 9 (comment in the member's column above a misindented member; RH5204 then reports the comment line) and 10 (`#region` in the same case; RH5204 and RH7304 then report it; `#endregion` above the unshifted `int _b;` keeps its column). The lead can show these to the maintainer as information.

## Examples for the tests

- FMT-PIPE-037: the new example with a comment in front of the first token. Seeds for rule-level RH5404 tests: change doc 9, 10, 11.
- The existing RH5404 test `FixInsertsNoBlankLineInFrontOfADocumentationCommentBetweenTwoMembers` must be updated, not duplicated (skeptic row 3).

## Examples checked

Fixtures are in `/tmp/f2181c/` (inputs in `in/`, derived outputs in `out/`).

- Change doc 9, 10, 11 and the FMT-PIPE-037 example (`in/r1.cs`, `in/r2.cs`, `in/r20.cs`): `scripts/apply-fix.sh RH5404 /tmp/f2181c/in` gives exactly the "before" blocks under LF and CRLF.
- The "after" blocks (`out/`):
  - `scripts/compile-fixture.sh` compiles 3 of 3, for both `in/` and `out/`.
  - `scripts/apply-fix.sh RH5404 /tmp/f2181c/out` gives 6 no-diagnostic.
  - `--diagnostics-only RH5204` reports `r1.cs(3,3)` and `r2.cs(3,3)`. `--diagnostics-only RH7304` reports `r2.cs(3,3)`. Neither reports `r20.cs`. This matches the change doc text.
- The blank line under `#region R` in change doc 10 follows from FMT-PIPE-037 *Blank lines*: the gap between the brace and the first member belongs to the phases, so it is today's output. It is derived, not measured, because the change is not built.
- A variant with two spaces between `/* d */` and `int` also kept its spacing today, with a shift of -6. I did not use it in an example.
- `scripts/test.sh --project architecture`: 294 passed, 1 failed. The failure is the same one as before, `EveryRequirementOfAnEnforcedSpecIsCovered` for FMT-PIPE-037, which the test implementer covers.

## Output questions

_None new._ Questions 1 and 2 of `02-spec-author.md` are still open with the maintainer. The draft stays on A for both.

## Internal choices

- Row 20 is decided in the spec by 1A (lines above move by the first token's shift), as decision row 3 says. The alternative was "as today".
- The "in the result" half of the old coverage restriction is replaced by a statement that no asking caller joins a part onto the line in front of it, instead of a guard. If the implementer finds such a join, this needs revisiting.
- Change doc 9 and 10 are listed as visible output changes, not as a separate output question, because answered patterns 1A and 2A cover them (decision row 5).

## Follow-up candidates

_None._

## Status note

The maintainer answered questions 1 and 2 of `02-spec-author.md` with A for both ("as recommended"; `00-lead.md`, *Maintainer answers*, batch 2). The draft was already written on A, so no spec text changed. The change doc's *Decisions* now records both answers, under "RH5303 and RH5304 lay out the lines above an element as before" and "A line above a part that would land left of the construct's line is laid out as before". The lead accepted the change doc, so its status is now `Accepted`.
