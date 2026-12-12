Role: test implementer
Commit: adfa9b9
Verdict: tests written

Merge of `origin/main` (8012980) into `claude/stoic-albattani-zmphp4`, with the conflict in `tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs` resolved (decision 18 of `00-lead.md`). No production code touched; no test added or changed beyond the resolution.

## Resolution

- The only conflict hunk was textual: main's new `PrepareFormatting` and this branch's `AssertLeadingCommasMoveAtLinearCost` were both inserted after `Measure`. Both are kept, `PrepareFormatting` first.
- Main's side (4432451) is taken unchanged: the split bounds `MaximumAllocationRatio` 16 / `MaximumTimeRatio` 32 and `MaximumControlAllocationRatio` 4 / `MaximumControlTimeRatio` 8, `Measure(Func<Action>, int)`, `PrepareFormatting`, `AssertGrowthWithinBounds`, `AssertCostWithinControlBounds`, `Spin`/`Allocate`, and its four known-cost tests.
- This branch's side is kept unchanged: `ParameterListWithLeadingCommasGrowsLinearly`, `ArgumentListWithLeadingCommasGrowsLinearly`, `ArrayInitializerWithLeadingCommasGrowsLinearly`, `CreateLeadingCommaList`, and `AssertLeadingCommasMoveAtLinearCost`. The helper still checks, per LF and CRLF, that the base input is not refused and that no output line starts with a comma, then calls `AssertCostGrowsLinearly(description, createDocument, BaseListLength)`, whose signature main kept; it now asserts through main's `AssertGrowthWithinBounds`.
- Assertion strength: the preconditions and the memory bound (16) are as before. The time bound for these three tests rises from 16 to 32 because main raised it for every growth test of the class; that is main's decision on the shared helper, not a weakening by this resolution, and a cost with the square of the length (about 64) still exceeds it.
- `git diff origin/main -- <file>` shows exactly this branch's additions. `scripts/format.sh` changed nothing.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ParameterListWithLeadingCommasGrowsLinearly` | unchanged by the merge | `AssertLeadingCommasMoveAtLinearCost` | pass |
| `ArgumentListWithLeadingCommasGrowsLinearly` | unchanged by the merge | `AssertLeadingCommasMoveAtLinearCost` | pass |
| `ArrayInitializerWithLeadingCommasGrowsLinearly` | unchanged by the merge | `AssertLeadingCommasMoveAtLinearCost` | pass |

## Scenarios (bug fix)
_Not applicable: merge resolution._

## Not covered, and why
_Nothing new to cover: the resolution adds no behavior._

## Commands
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~LongExpressionCostTests"` — 24 passed, 0 failed.
- `scripts/test.sh --project architecture` — 295 passed, 0 failed.

## Follow-up candidates
_None._
