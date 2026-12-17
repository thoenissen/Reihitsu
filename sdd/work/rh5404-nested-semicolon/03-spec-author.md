Role: spec author
Commit: fb71210
Verdict: change doc written

This is an amendment of d1d20dc for the skeptic's defects 1 and 2 (02-skeptic.md), as Decisions taken row 4 in 00-lead.md records. The prompt carried no suspected cause or hoped-for verdict beyond that recorded decision.

## Changed requirements

- RH5404-003 — The fix lays out the declaration — changed (amended). The normative sentence now refers to FMT-PIPE-035 instead of restating it. A member that FMT-PIPE-035 does not let keep its code (*A part that cannot keep its lines*; *Joins inside a part*, case 3) is laid out as formatting the document lays it out. For a nested type, that layout includes its body, and the semicolon behind its closing brace goes or stays as FMT-STRUCT-031 decides. A nested type that keeps its code keeps its semicolon. The opening sentence "Each member keeps its own code ..." gains the qualifier "and unless FMT-PIPE-035 does not let it keep its code (below)". The column-only converse (defect 2) and the unconditional "is removed" (defect 1) are gone. The Why now says "which FMT-STRUCT-031 removes or keeps". The new example's caption and closing sentence now name the trigger by reference, and the closing sentence says that `K` holds no case-3 line break. The example code is unchanged.
- RH5404-004 — changed wording only: "keeps its code with its semicolon unless FMT-PIPE-035 does not let it keep its code (RH5404-003)".
- Change doc `sdd/changes/2026-12/rh5404-nested-type-semicolon.md`:
  - *What*, *Why*, and *Decisions* now refer to FMT-PIPE-035 (both triggers) and FMT-STRUCT-031 (*Another build* included).
  - *Why* records the two drifts that the skeptic's probes showed: the case-3 trigger with lines right of the column, and a laid-out nested type that keeps its semicolon by *Another build*.
  - A third decision, "refer instead of restate", is added, and so is a rejected alternative, "restate both triggers and the exception".
  - `Status: Accepted`, as the lead instructed. *Visible output changes* is still None.
- No new IDs, no ledger change, no `Uses` change (FMT-PIPE-035 and FMT-STRUCT-031 were already listed). The rule page is untouched.

## Examples for the tests

- RH5404-003, the nested-type example (`H`/`J`). The skeptic's matrix in 02-skeptic.md (p01, the `J` side, b1/b2, d1, p03, and the trivia cells) is the source for the further tests. d1 and p03 are the cells that pin the two references this amendment adds.

## Examples checked

- RH5404-003 nested-type example: `scripts/apply-fix.sh RH5404 /tmp/sa2274b/in` gave `fixed` under LF and CRLF in 2 iterations. The diff matches the example's output exactly. Compilation was checked in 01-spec-author.md and the code is unchanged.
- `scripts/test.sh --project architecture`: 302 passed.

## Output questions

_None._

## Internal choices

- RH5404-003 names both FMT-PIPE-035 triggers by their section names, in a parenthesis. A bare "FMT-PIPE-035" was the alternative. I named them so that a reader sees that case 3 counts, the way FMT-PIPE-037 names them.
- `00-lead.md` row 1 already carries the refined wording. I did not edit it.

## Follow-up candidates

_None._ The RH5107/RH5109 restatement is already in the lead's register (row 5).
