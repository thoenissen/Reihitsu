Role: spec author
Commit: a8d81c4
Verdict: change doc written

Repair round 1, auditor finding 3 (`10-auditor.md`). My prompt carried no intended fix, suspected cause, or hoped-for verdict. I treated the auditor's suggestion as a suggestion only. I produced every cell's output myself, on `main` (47eb0e4, temporary worktree since removed) and on the head.

## Changed requirements
_None._ No spec text changes. The amendment is to the change doc `sdd/changes/2026-12/parenthesized-conditionals-and-case-patterns.md` only:
- *What*, second bullet: names the accessor list whose accessor attribute holds a nested conditional (FMT-BREAK-024) among the containers brought to their layout in one pass.
- *Visible output changes*, *A list that holds such a conditional*: a new block for the accessor-list cell, with both forms (`Q` parenthesized, `R` bare). It shows `main`'s first pass as *before* and the head's first pass as *after*.
- *Visible output changes*: a new section, *A container that keeps the author's layout of its elements*. It covers the tuple, the array initializer (braces per FMT-BREAK-046), and one-line switch-expression arms (the Non-goal tracked in thoenissen/Reihitsu#956).
- *Decisions*, *A list that holds a newly spread conditional*: adds the accessor attribute and FMT-BREAK-024.

Status stays `Accepted`. The amendment adds visible output changes, so under `repairs.md` the lead decides whether to ask about them. Each one is demanded by an unchanged requirement (FMT-BREAK-024/-027, FMT-BREAK-046, the line-breaks *Non-goals*) together with answer 2A. The auditor (check 10) and I found no undecided output, so I recommend not asking.

## Examples for the tests
FMT-BREAK-018, FMT-BREAK-024, and FMT-PIPE-004 for the accessor cells. FMT-BREAK-018 and FMT-BREAK-046 for the tuple and array cell. All of these are already pinned by the tests in `11-test-implementer.md`, and the outputs here equal their expected values. The one-line switch-arm cell is pinned only in its multi-line-arm form (`ParenthesizedNestedConditionalIsSpreadInAWhenClauseAndASwitchExpressionArm`). The lead may add a one-line-arm test, but it is not required: the arms' layout is a Non-goal.

## Examples checked
- Accessor cells and container cells, in one fixture (`/tmp/sa12/in/Cells.cs`). I ran `scripts/format.sh` twice on the head: the second pass changed nothing, and the output matches the *after* blocks. I ran `scripts/format.sh` on `main`: the first pass matches the *before* blocks. On `main`'s second pass, only `R` changed, and it changed to the head's layout. `scripts/compile-fixture.sh` compiles the input, the head output, and the main output.
- Claim "the bare form already gives this layout on `main`" for the tuple, array, and switch cells: `main` gives the layout in one pass, it is stable, and it is identical to the head's output.
- I verified the spec references against `sdd/specs/formatter/line-breaks.md`: the *Non-goals* (tuples and switch arms keep the author's line breaks, #956), FMT-BREAK-024's second sentence, FMT-BREAK-027 (accessor attribute lists), and FMT-BREAK-046.

## Output questions
_None._

## Internal choices
- I placed the accessor cell inside the existing list section, because it belongs to the decision-6 class. The three keep-the-layout containers went into a section of their own, named by the class they share, rather than as three loose notes. The alternative was a single class sentence without examples; I rejected it because the change doc lists visible changes as before/after C#.

## Follow-up candidates
_None._
