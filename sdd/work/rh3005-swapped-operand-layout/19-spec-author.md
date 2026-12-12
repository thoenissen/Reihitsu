Role: spec author
Commit: fe0764f (statements derived from it)
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the finding itself. This handover works from `00-lead.md` (decision 17), `12-spec-author.md`, `17-auditor.md` (finding #4), and `sdd/specs/analyzer/RH3005.md`.

## Changed requirements

- RH3005-011 — Two operands that span lines withhold the fix — clarified (text only, auditor finding #4). The closing sentence now names the example it means: "as `b3` of the first example of RH3005-009 shows, and where only the left one does, as `b4` of that example shows." In that first example (*an operand on one line keeps its spacing …*), `b3` (`1 < Get(x,⏎_a)`) has only the right operand spanning lines and `b4` (`(Max⏎+ Two) < x`) has only the left one, which is what the sentence claims. The second example's `b3` (left operand only) is no longer reachable by the reference.

No other place in `sdd/specs/` or `documentation/rules/RH3005.md` refers to an RH3005 example by its variable name (`rg "of RH3005-0|there shows"`). No requirement ID, `Uses` row, or code owner changed, so the architecture tests were not rerun. The rule page is unchanged.

## Examples for the tests

_None._ No example changed; no test is affected.

## Examples checked

None needed: no example block changed. The two cited examples were read in the spec (lines 160 and 162) to confirm which operand spans lines in each.

## Output questions

_None._

## Internal choices

- Wording "the first example of RH3005-009" as the auditor suggested, rather than renaming the variables of either example, which would touch the test files another agent is editing.

## Follow-up candidates

_None._
