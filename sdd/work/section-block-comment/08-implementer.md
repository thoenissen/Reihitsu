Role: implementer
Commit: 47dbfa6
Verdict: tests pass

The change of 159cbbc is replaced. All 39 `SwitchSectionBlockBehindCommentTests` pass, the 10 red cases included, and outside the gap of FMT-BREAK-103 the comparison below finds no difference from `origin/main` in the first or the second run.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakBlockRewriter.cs` | `VisitSwitchSection` calls `NormalizeContainedBlock` as on `main`, but has the opening brace placed by `EnsureTokenStartsLine`, which places every other first statement | FMT-BREAK-103, FMT-BREAK-008 |
| same | `VisitBlock` leaves the opening brace of a section's first-statement block to the section. Otherwise it still inserts a blank line above `/** a */ {` | FMT-BREAK-103, FMT-BREAK-030 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/BracePlacer.cs` | `NormalizeContainedBlock` has an overload that takes the placement of the opening brace. The existing one passes `NormalizeGapBeforeToken`, which makes the same edit as the code it replaces | FMT-BREAK-103 |

`EnsureLabelsAndFirstStatementStartOnSeparateLines` has the code of `main` again; only its summary names the new owner.

## Policy owners
`rg -n "EnsureTokenStartsLine|StartLineOfToken|HasLineBreakBetween" src/Reihitsu.Formatter`: `TokenGapNormalizer.StartLineOfToken` owns where a line starts outside a comment's text; it is reused. `NormalizeContainedBlock` has 6 callers: the section, and 5 in `LineBreakContainedBlockRewriter`, which use the unchanged overload.

## Production diff size
`2 files changed, 35 insertions(+), 12 deletions(-)`, no new type. Against 159cbbc: `2 files changed, 40 insertions(+), 18 deletions(-)`.

## Deleted special cases
_N/A._

## Comparison with `origin/main`
15608 files, two runs of `scripts/format.sh --force` with each formatter (`main` at c0c1e29 in a worktree, since removed). The fixtures are in LF and CRLF.

| Set | Files | Differences, the same in both runs |
|---|---|---|
| Gap with a multi-line comment that starts on the label's line and the brace behind its `*/` (7 gaps; 15 blocks; 32 constructs around the switch, a block behind `;` in 14 forms among them; 5 further label forms) | 2394 | all 2394: the brace starts its own line. In 342 of them, the gap has tabs, and the comment also keeps four spaces behind the colon where `main` writes one (decision 7) |
| Every other gap (27 gaps, same blocks, constructs, and labels) | 9234 | none |
| Same constructs around 22 other contents: `if`, `while`, sections without a block or with a later block, nested blocks, a switch expression, `[X] { }` | 1408 | none |
| `src/` and `tests/` (`.cs`, without the new test class) | 2572 | none |

- The combinations are not a full product: every gap and construct with 3 blocks, and every gap and block with 5 constructs.
- 596 files change in the second run, the same files with both formatters. The ones with a section block all hold `; { if (x == 1) { A(); } }` in that block; the others hold a block behind `;` as well.

## Tests run
Debug, `scripts/test.sh`:
- formatter, `SwitchSectionBlockBehindCommentTests`: 39 passed
- formatter, `Switch|BlockSt|ContainedBlock|Brace|LineBreaks|LineBreakPhase|Comment`: 10751 passed
- analyzer, `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests`: 158 passed
- architecture: 368 passed

## Disputed tests or scope
- A second production file, `BracePlacer.cs`, is changed. Its new overload has one caller, the section.

## Architecture findings
_None new._ The finding of `06-implementer.md` stands as decision 9 records it: whether the `{` behind `;` moves still depends on whether the block's content was rebuilt. For a section's block this is as on `main`, because `NormalizeContainedBlock` always rebuilds the section. The cleanup of decision 9 therefore has to keep the new tests' `; {` cases in view.

## Follow-up candidates
_None new._
