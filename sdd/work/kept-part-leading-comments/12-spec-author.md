Role: spec author
Commit: 0f42d48
Verdict: spec written

Repair round 1, second spec pass. It carries out `00-lead.md` *Decisions taken* row 16, prompted by the `/* a */ ///` same-column case in `11-test-implementer.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict. Visible output changes only in the case row 16 names: it moves back to `main`'s output. So the change doc keeps `Status: Accepted`, and the amendment adds a before-and-after-equal example under *Unchanged*.

Files:
- `sdd/specs/formatter/pipeline.md` (FMT-PIPE-037)
- `sdd/changes/2026-12/kept-part-leading-comments.md`

## Changed requirements

- FMT-PIPE-037 — The layout-only mode keeps the lines above a part with the part — changed (still added by this run):
  - **The bullet is renamed to *A `///` comment whose markers do not line up*, and its condition is widened.** Take two lines above a part that follow each other with no line between them, where each holds a `///` comment. The lines above that part stay with it only when, on each of the two lines, the `///` marker is the first text on the line and both markers start in the same column. In every other case, the phases lay out the lines above that part and the part keeps its code.
    - This now also covers a comment such as `/* a */` in front of either marker, in whichever column the markers start.
    - A lone `///` line, with no `///` line directly above or below it, is compared with nothing. It stays with the part even when a `/* */` comment stands in front of its marker, so the one-line `/* a */ /// <summary>x</summary>` case stays as it was.
  - **The *Why* states the cause.** A parsed `///` comment that spans lines is one trivia, starting at its first marker. The indentation phase places the later markers from that start, while the lines above a part move by the part's shift. The two agree only under the stated precondition. The sentence on "a `/* */` comment in front of a `///` comment on a line" gained the lone-line qualifier, and the sentence on what the condition reads now names "their columns and whether text stands in front of them".
  - **The prose note under the cell (a) example** adds the `/* a */` same-column case as handed to the phases.

## Change doc amendments

- *What*: the bullet is renamed and widened, as in the spec.
- *Unchanged*: a new example, `/* a */ ///` with all markers in column 18, in parsed mode. Before and after are equal, giving `main`'s output.
- *Decisions*: "The boundary is the leading trivia that starts a line" gained the lone-line qualifier. The `///` decision is renamed to "…whose markers do not line up…" and states the cause.
- *Alternatives considered*: both `///` entries are reworded to the new condition.

## Examples for the tests

- FMT-PIPE-037: the `/* a */` same-column case, test `FixMovesADocumentationCommentWhoseFirstMarkerStandsBehindABlockCommentInTheColumnOfTheNextMarkersWithTheMember`. It is now on the refused side, and its expected output becomes `main`'s output:
  - Parsed: `/* a */` on its own line, then the three `///` lines, all in column 4.
  - Not parsed: measure on `main`. The different-column sibling test gives `/* a */ /// <summary>` on one line and the later lines in column 4. I did not measure the not-parsed rows for the same-column input.
  - The test name should change to say "lays out".
- The other row-11 tests are unchanged. The aligned side (every marker first on its line, one column) still moves by the shift.

## Examples checked

- `/* a */` same-column input (`/tmp/sa12fx/same.cs`): `scripts/apply-fix.sh RH5404` on a throwaway worktree of `origin/main` (now removed), default parsed mode, LF and CRLF. Both are fixed in one iteration, with the output shown in the change doc: `/* a */`, `/// <summary>`, `/// x`, `/// </summary>`, and `int _b = 1+2;`, all in column 4.
- `scripts/compile-fixture.sh /tmp/sa12cmp` (input and output of that example): 2 of 2 compile.
- No requirement ID, `Uses` row, or code owner was added or removed, so I did not run the architecture tests.

## Output questions

_None._ The widened refusal gives `main`'s output for a rare class, following row 16 and the answered pattern of batch 2 Q2.

## Internal choices

- **I kept a lone `/* a */ ///` line (no `///` neighbour) on the kept side.** Row 16 limits the refusal to a `///` comment that spans several lines, and a one-line comment has no later markers for the phase to place. The alternative was to refuse every line with text in front of a `///` marker. That would change the accepted one-line behaviour stated in the boundary decision.
- **"Text in front of the marker" is stated as "a comment, such as `/* a */`".** Only trivia can stand in front of a marker on a line above a part, for example a block comment or the end `*/` of a multi-line block comment. The rule says "first text on the line", so the list is only an explanation.

## Follow-up candidates

_None._
