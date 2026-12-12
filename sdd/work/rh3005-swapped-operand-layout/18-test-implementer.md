Role: test implementer
Commit: 40fcd82
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This handover works from `00-lead.md` (decision 17), `13-test-implementer.md`, `17-auditor.md` (finding #3 only), and `sdd/specs/analyzer/RH3005.md` (RH3005-009). It does not touch the spec, which the spec author edits in parallel (b3cd989).

## Files

| File | Change |
|---|---|
| `tests/Reihitsu.Analyzer.Test/Clarity/RH3005UseReadableConditionsOperandLayoutTests.cs` | Two RH3005-009 tests added after `FixLaysOutARightOperandAsFormattingWhereALineBreakBehindAConditionalAccessIsRemoved` (now 2206 lines, under the RH2111 test limit of 3000) |

`scripts/format.sh` changed nothing.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Layout.`FixKeepsTheSpacingOfALeftOperandOnOneLineBehindARightOperandLaidOutAsFormattingWhereAJoinMovesALaterLine` (auditor r1: `(Max  +Two) < Get(⏎x,⏎_a)` with `x` in column 45 and `_a` in column 29 → `Get(x,⏎_a) > (Max  +Two);`, with `_a` under `x` in column 21) | RH3005-009 (FC-017) | `VerifyCodeFixWithEndOfLine` (exact) | passes |
| Layout.`FixKeepsTheSpacingOfALeftOperandOnOneLineBehindARightOperandLaidOutAsFormattingWhereALineBreakBehindAConditionalAccessIsRemoved` (auditor r2: `(Max  +Two) < list.FirstOrDefault()?.⏎ToString().Length` → `list.FirstOrDefault()?.ToString().Length > (Max  +Two);`) | RH3005-009 (FC-017) | `VerifyCodeFixWithEndOfLine` (exact) | passes |

Both run under LF and CRLF (4 runs). The expected values come from RH3005-009. The right operand is laid out as formatting lays it out: the same layout as the `0`-left-operand tests next to them, which `VerifyCodeFixLaysOutAsFormatter` checks against the formatter. The left operand on one line keeps `(Max  +Two)` as written. The comparison is exact because the left operand's spacing is not the formatter's spacing, as the auditor advised.

In r1, the input still exercises the "a join moves a later line left of the statement" cell. The right operand shifts by −14 (column 31 → 17). As written, `_a` would land in column 15, at or right of the indentation (8), so RH3005-010 does not withhold. The join moves `x` back 10 columns, so after the shift `_a` would fall at column 5, left of the indentation. The formatter therefore lays the right operand out itself.

**Behavior holds, so the tests pass on the current head.** To show they can fail on the clause, I temporarily changed both expected values to the formatter's spacing `(Max + Two)`. All 4 runs failed, and each diff showed only the left operand's spacing (`(Max + Two)` expected, `(Max  +Two)` actual). I then restored the file. All RH3005 tests pass (203), and `scripts/test.sh --project architecture` passes (295).

## Scenarios (bug fix)

Not applicable: the reproduction stands from 03.

## Not covered, and why

- Changing spec example b1/b2 so it carries such a left operand (the auditor's alternative) was not done, because the spec is being edited by another agent in this round. The two single-cell tests pin the clause without it.
- The other side of the clause (a right operand on one line that keeps its code behind a left operand in the other mode) is already pinned by `FixLaysOutALeftOperandAsFormattingWhereACastJoinMovesItsLaterLineAndKeepsTheRightOperand` (`Get(x,  _a)`).
- No other failure class is reached: this round adds tests only, and no production code changes.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005UseReadableConditionsOperandLayoutTests.FixKeepsTheSpacingOfALeftOperand"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005"
```

## Follow-up candidates

_None._
