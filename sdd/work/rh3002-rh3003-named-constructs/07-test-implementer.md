Role: test implementer
Commit: 9a59d4a
Verdict: tests written

Repair round 3, worklist item `00-lead.md` decision 6 (the test disputed in `06-implementer.md`). My prompt carried a decision on the test's input, which the lead recorded as decision 6; I took the input change from that decision and the implementer's measurements, and chose the `>` chain's operands myself (see below). Both tests are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.cs` and use the existing `AssertAnalyzedWithinBoundAsync` (30 s bound, exact list of diagnostic IDs). Release configuration throughout.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ParenthesesAroundTheOperandAtTheDeepEndOfALessThanChainAreReported` (changed: `var s = (a) < 1 < 1 < …;`, 20000 operands; `Item` now declares `<(Item, int)` and `>(Item, int)` so the input stays valid) | RH3002-002; FC-016 | `AssertAnalyzedWithinBoundAsync`, one RH3002 (unchanged) | Passes at 9a59d4a. Fails the bound at c58a297 (the code before 2b6fafb) |
| `ParenthesesAroundTheOperandAtTheDeepEndOfAGreaterThanChainAreReported` (new: `var s = (a) > (Item)a > (Item)a > …;`, 20000 operands) | RH3002-002; FC-016 | `AssertAnalyzedWithinBoundAsync`, one RH3002 | Passes at 9a59d4a. Fails the bound at c58a297 |

The `>` chain's operands: with `(a)` operands, as in the implementer's function-level measurement, every operand pair is reported (201 diagnostics at 200 operands, measured), so a 20000-operand test would measure the per-pair re-parse of the decision-4 follow-up, not the scan. A cast operand keeps a `(` behind every `>` — the condition under which the old per-level scan ran — without being a pair the rule reports, so the deep-end pair is the only diagnostic.

## Scenarios (bug fix)
_N/A (repair round)._

## Not covered, and why
- `(a) > (a) > …` with parenthesized operands at depth: every operand pair is reported, so its time is the per-pair re-parse cost already recorded as a follow-up candidate (decision 4); a bound there would fail for that reason, not for the scan.
- A full analyzer project run on c58a297: not run; the focused run there fails both tests at the 30 s bound, which is the decisive observation.

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~DeepEndOfAGreaterThanChain|FullyQualifiedName~DeepEndOfALessThanChain"`
  - At 9a59d4a: `Passed: 2`, Duration 753 ms.
  - At c58a297 (throwaway worktree with this test file copied in, since removed): `Failed: 2`, both "The analysis did not finish within the bound." at 30 s.
- `scripts/test.sh --project analyzer` at 9a59d4a with these tests: `Failed: 0, Passed: 13305, Total: 13305`, Duration 5 m 31 s (4 cores).
- `scripts/format.sh` on the test file changed nothing.

## Follow-up candidates
_None._ (The `(a) > (a) > …` cost belongs to the existing decision-4 follow-up.)
