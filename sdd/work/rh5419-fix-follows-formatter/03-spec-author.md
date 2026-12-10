Role: spec author
Commit: 8af206c
Verdict: spec written

Follow-up pass. It routes the maintainer's answers of batch 1 (Q1: A, Q2: A, as recorded under `Maintainer answers` in `00-lead.md`). My prompt carried no intended fix or suspected cause. It stated the two answers, and I took them from `00-lead.md`.

## Changed requirements

- RH5419-004 — The fix is withheld where the indexer cannot be put on one line — changed (explanation, `Why:`, examples):
  - The sentence "a parameter list that the formatter keeps on several lines is one FMT-BREAK-058 does not join: one that holds a comment …" contradicted the measure for the comment class. It is replaced. A list now counts by the line breaks the formatter leaves in it, not by whether FMT-BREAK-058 joins it.
  - A list FMT-BREAK-058 does not join stays on several lines where a line break is left:
    - one between two parameters (FMT-BREAK-012);
    - one in a gap that also holds a comment, a directive, or disabled text (FMT-BREAK-001);
    - one the formatter keeps inside a parameter.
  - Where every line break is one the formatter removes, the fix is offered and the block comment stays between the same two tokens. Those line breaks are the ones behind the `[` (FMT-BREAK-012), in front of the `]` (FMT-BREAK-013), and inside a parameter (FMT-BREAK-015, FMT-BREAK-019).
  - `Why:` first sentence: the old reason (joining would move the comment) no longer applies. It now says the fix removes no line break of its own, so it moves no comment, and the fix gives the formatter's result as the maintainer decided.
  - Two examples added, one on each side of the boundary: block comment offered, and block comment withheld.
  - The measure (first sentence) is unchanged, so Q1's answer needed no change to the requirement text. The draft was already written on option A.
- RH5419 non-goal on FMT-BREAK-058 — clarified. It now says "where the formatter keeps such a list on several lines" instead of claiming that every list with a comment stays on several lines.
- RH5419 `Uses` — added FMT-BREAK-001, FMT-BREAK-012, FMT-BREAK-013, FMT-BREAK-015, and FMT-BREAK-019, which the new sentence references.
- FMT-BREAK-058 — `Why:` only. "withheld for every list this requirement keeps on several lines" became "every list the formatter leaves on several lines", because a list this requirement does not join can still end on one line.
- SHARED-DIAG-010 — unchanged. Its wording ("withheld for every list the formatter keeps on several lines") already holds under both answers.
- Change doc `sdd/changes/2026-12/rh5419-fix-follows-formatter.md`:
  - `Status: Accepted`.
  - *What*: a paragraph on the comment class. "Nothing else changes" is narrowed to what really stays.
  - New visible output change: "a block comment inside a wrapped list that the formatter puts on one line no longer keeps the fix from being offered" (before: no fix; after: the formatter's output).
  - New unchanged neighbour: "a block comment next to a line break the formatter keeps".
  - *Decisions*: Q1 is recorded under "The fix formats through the formatter alone", including the rule confirmation against option C. Q2 is recorded as a new decision, "A block comment inside the list withholds the fix only where the formatter keeps a line break".
  - *Alternatives*: the comment-class option B is added as rejected.
- No requirement ID added or retired. Rule page `documentation/rules/RH5419.md` unchanged: the change only widens or narrows a withheld fix in rare classes, and the page names neither.
- Correction to `01-spec-author.md`: its statement that the comment guard's inputs "keep their outcome" is false for c6, d1, d3, d5, d8, e1, e3, e4. Those are now offered under Q2 = A.

## Examples for the tests

- RH5419-004, new example "a block comment inside a wrapped parameter list does not withhold the fix …": three indexers, reported, fixed to one line each.
- RH5419-004, new example "a block comment … withholds the fix where a line break the formatter keeps is left": three indexers, reported, no fix.
- RH5419-004, earlier examples from `01`: spanning parameter withheld (four indexers), and a joined line break inside a parameter offered.
- The test implementer also pins the skeptic's comment cells c6, d1, d3, d5, d8, e1, e3, e4 (`02-skeptic.md`, *Comment class*) as offered, with the formatter's output as the fixed result. The withheld neighbours listed there stay withheld.

## Examples checked

Fixtures are in `/tmp/sa3/{off,off_fmt,wh,wh_fmt}`.

- RH5419-004, block comment offered (`/tmp/sa3/off`):
  - `apply-fix.sh --diagnostics-only RH5419`: 3 diagnostics per line ending.
  - `apply-fix.sh RH5419` on today's code: no-fix-offered. This is the change doc's *before*.
  - `format.sh --force`, run twice: equals the example's output and is idempotent. That output is the *after* under RH5419-003.
  - `compile-fixture.sh`: input and output compile.
- RH5419-004, block comment withheld (`/tmp/sa3/wh`):
  - `--diagnostics-only`: 3 diagnostics.
  - `apply-fix.sh`: no-fix-offered today.
  - `format.sh` twice: every indexer stays on several lines, so it is withheld after the change too. The third indexer is split one parameter per line. Idempotent.
  - Compiles.
- Examples from `01`: unchanged and not re-run, since the measure did not change.
- `scripts/test.sh --project architecture`: 282 passed, after adding the five `Uses` entries.

## Output questions

_None._ Both are answered (Q1 A, Q2 A).

## Internal choices

- The explanation now states the boundary by the line breaks the formatter leaves, which is the skeptic's internal-choice recommendation. The alternative was to keep "one FMT-BREAK-058 does not join" and add an exception for the comment class. That would keep two statements of one boundary.
- FMT-BREAK-058's `Why:` was reworded in one phrase for the same reason. The alternative was to leave it, which reads as withholding the fix for c6-type lists.
- The change doc's `Status` is set to `Accepted` by me because the lead's prompt asked for it (`sdd/README.md` gives that step to the lead).

## Follow-up candidates

_None._
