Role: auditor
Commit: dc15f694c857cb17b2f36aab64645685d98375d6
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This handover works from thoenissen/Reihitsu#2253, `00-lead.md` (decision 17), `17-auditor.md`, handovers 18 to 21, `sdd/specs/analyzer/RH3005.md` (RH3005-009, RH3005-011), and the repair diff `34132a7..dc15f69`.

## Scope

- Head `dc15f69` (checked out, clean tree). Base `origin/main` = `dc12bb47fd8f7da771dcc70b43f6e20be6e02db9`, as in the prompt (`git fetch` agrees). It is an ancestor of the head, so it is merged.
- Repair delta against `34132a7` (the tree `17-auditor.md` audited). The scope did not grow: the repair changes one sentence of RH3005-011 and adds two tests to `RH3005UseReadableConditionsOperandLayoutTests.cs`. No production file changes (`git diff 34132a7..HEAD -- src` is empty), so compiled behavior is byte-identical to the audited tree, and all evidence of `17-auditor.md` and `11-auditor.md` is reused.
- The diff matches handovers 18 to 21. `scripts/lane-check.sh bug-fix`: `confirmed`.

## Previous findings

| # | Status | Why |
|---|---|---|
| 1 | closed | Closed in `17-auditor.md`; production code is unchanged since. |
| 2 | closed | Closed in `17-auditor.md`; unchanged since. |
| 3 | closed | Both members the finding named now have an exact test, tagged RH3005-009, under LF and CRLF: r1 (`(Max  +Two) < Get(⏎x,⏎_a)`, a join moves `_a` left of the statement) in `FixKeepsTheSpacingOfALeftOperandOnOneLineBehindARightOperandLaidOutAsFormattingWhereAJoinMovesALaterLine`, and r2 (`(Max  +Two) < list.FirstOrDefault()?.⏎ToString().Length`, case 3) in `FixKeepsTheSpacingOfALeftOperandOnOneLineBehindARightOperandLaidOutAsFormattingWhereALineBreakBehindAConditionalAccessIsRemoved`. The counterpart side (a right operand that keeps its code behind a left operand in the other mode) was already pinned by `Get(x,  _a)` in the cast-join test. |
| 4 | closed | RH3005-011 now cites "`b3` of the first example of RH3005-009" and "`b4` of that example". In the first example (spec lines 160 and 162), `b3` = `1 < Get(x,⏎_a)` has only the right operand spanning lines and `b4` = `(Max⏎+ Two) < x` only the left one, which is what the sentence claims. The second example's `b3` is no longer reachable by the reference. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding: the repair adds tests and one spec sentence, both correct, and no production code._

## Guard scope

_N/A — the repair adds or changes no predicate, guard, or exemption; the guard table of `17-auditor.md` holds for the unchanged production code._

## Policy ownership

_N/A — the repair changes no policy; the ownership table of `17-auditor.md` holds._

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Layout.`FixKeepsTheSpacingOfALeftOperandOnOneLineBehindARightOperandLaidOutAsFormattingWhereAJoinMovesALaterLine` | Behind a right operand the formatter lays out itself (via a join that moves a later line left of the statement), the left operand on one line keeps its non-formatter spacing `(Max  +Two)` | Any byte differs, in particular `(Max + Two)` written instead | `VerifyCodeFixWithEndOfLine` (exact) | Adequate. I checked the columns: `Get` at 31 moves to 17 (shift −14); `x` at 45 and `_a` at 29 are both right of the shift, so RH3005-010 does not withhold; the expected `_a` stands in column 21 under `x`, the formatter's layout, not the first-token shift (15), so the input reaches the other mode. Exact comparison is required because the left operand's spacing is not the formatter's. 18 shows the test fails when the expected left operand is changed to `(Max + Two)`. |
| Layout.`FixKeepsTheSpacingOfALeftOperandOnOneLineBehindARightOperandLaidOutAsFormattingWhereALineBreakBehindAConditionalAccessIsRemoved` | Same invariant, other mode reached through case 3 (line break behind `?.` removed) | Any byte differs, in particular a changed left operand spacing | `VerifyCodeFixWithEndOfLine` (exact) | Adequate; same mutation evidence in 18. |

## Failure classes dismissed

Only what the repair moved; the rest is as dismissed in `11-auditor.md` and `17-auditor.md`.

- Every FC that needs production code (FC-001 to FC-016, FC-027, FC-030, FC-044, FC-046, and the rest of the catalog): no production file changed, so nothing new reaches them.
- FC-017: the two new tests are exact and isolate the clause (see *Assertion adequacy*).
- FC-031: the two new test summaries describe what each test checks; no production comment changed. No `TODO`, no tracker reference.
- FC-042: no shape is declared.
- Check 10, *Visible output is decided*: the new expected values are the formatter's own layout of the right operand under answer OQ2 (A), and a one-line left operand kept as written under answer OQ1 (A) and RH3005-009. The rule page is unchanged.
- Check 11: no production code.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None_ beyond those already recorded in `00-lead.md`.
