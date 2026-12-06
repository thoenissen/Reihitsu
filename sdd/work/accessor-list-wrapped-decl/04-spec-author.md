Role: spec author
Commit: 69e6b66
Verdict: spec written

Amendment round on decisions 7 and 8 of `00-lead.md` (the skeptic's internal choices 1 and 2 in `03-skeptic.md`). The change doc keeps `Status: Draft`: the maintainer's answer on the RH5111 result (batch 2) is pending.

Files:
- `sdd/specs/formatter/line-breaks.md`, FMT-BREAK-024 qualifier paragraph and the "not decided" sentence.
- `sdd/changes/2026-12/accessor-list-wrapped-declaration.md`, *What*: the sentence on why a declaration stays over several lines, and the third "nothing changes" bullet.

## Changed requirements

- FMT-BREAK-024 — Simple auto-property accessor lists are on one line — changed (wording of this run's draft, no new behavior):
  - Decision 7: the "not decided" sentence now reads "Nor does this requirement decide a list with a comment, a directive, or disabled text in the gap between the token in front of its opening brace and the brace, whether that trivia keeps the brace off the token's line (`int R // r⏎{ get; set; }`) or not (`int Q /* q */ { get; set; }`)." It no longer depends on the brace being kept off the line, so `int Q /* q */ { get; set; }` and `public int // c⏎Z1 /* gap */ { get; set; }` are not demanded on one line; today's output there is untouched. The trailing `(FMT-BREAK-001)` reference was dropped, since the case is no longer only a kept line break.
  - Decision 8: the second qualifier bullet is now "A declaration that stays over several lines, for whatever reason", with a comment or directive (FMT-BREAK-001), a wrap another requirement keeps (FMT-BREAK-012), and a literal or comment spanning several lines given as examples, and the statement that the reasons are not limited to these.
- The change doc repeats both: *What* states the reasons as an open list with the same three examples, and its third bullet uses the decision-7 wording with both sides.

## Examples for the tests

Unchanged from `02-spec-author.md`: the FMT-BREAK-024 example "a declaration that stays over several lines" (members `P`, `Q`, two interface indexers) and the existing FMT-BREAK-024 examples. The two inline fragments now in the "not decided" sentence are boundaries, not examples to assert a new output for; a test of them may only pin today's output (the skeptic's candidate 18), not tag it as FMT-BREAK-024 behavior.

## Examples checked

No example block changed; the checks in `02-spec-author.md` stand. The inline fragments `int R // r⏎{ get; set; }` and `int Q /* q */ { get; set; }` were measured by the skeptic on today's code (both laid out over several lines). No requirement ID, `Uses` row, or code owner was added or removed, so the architecture tests were not re-run.

## Output questions

_None._ The RH5111 result is already with the maintainer (decision 9).

## Internal choices

- Dropped the `(FMT-BREAK-001)` reference from the "not decided" sentence: with the wider wording, the case includes trivia that keeps no line break, which FMT-BREAK-001 does not cover. Alternative: keep it, which would suggest only the kept-break case is meant.
- Named both sides of the decision-7 boundary inline (brace kept off the line and brace on the line) per FC-002, rather than as full example blocks, because the requirement decides neither side's output.

## Follow-up candidates

_None_ beyond those in `02-spec-author.md` and `03-skeptic.md`.
