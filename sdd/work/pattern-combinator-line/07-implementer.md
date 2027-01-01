Role: implementer
Commit: c411b58
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5309…Analyzer.cs` | New. Runs once per outermost binary pattern and checks the chains inside it, so the joined-construct question is asked once | RH5309-001 to RH5309-005 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5309…CodeFixProvider.cs` | New. Formats the chain through `FormatNodeInDocumentWithContextAsync`, with the `is` expression (or the chain itself) as the context; asks `FindUnsupportedSyntax` for the same pair; withheld when the `is` is not on the first line of its tested expression. Fix All runs through `DocumentOrderFixAllProvider` | RH5309-006 to RH5309-008, SHARED-FIX-002 |
| `src/Reihitsu.Core/PatternLineStartUtilities.cs` | Moved from the formatter (same type name). Takes the case-label fact and the "on different lines" question as parameters instead of `RootConstructs` and the formatter's trivia helper; `StartsOwnLineBehindCombinator` added | FMT-BREAK-022, RH5309-003 |
| `src/Reihitsu.Core/PatternChainUtilities.cs` | New type; the chain and the two causes that wrap it, moved out of `BinaryOperatorLineBreakRewriter`. Collecting a chain no longer recurses | FMT-BREAK-017, RH5309-004 |
| `src/Reihitsu.Core/JoinedConstructScopeUtilities.cs` | New type; `IsTuple`, `IsBetweenBraces`, `HoldsCodeBetweenBraces` moved out of the formatter's `JoinedConstructUtilities`, and `IsInJoinedConstruct` added | FMT-PIPE-024, RH5309-004 |
| `BinaryOperatorLineBreakRewriter`, `ContinuationJoinRewriter`, `LineBreakInitializerRewriter`, `JoinedConstructUtilities`, `WidthConstructSurroundings`, `WidthWrapper`, `ReihitsuFormatterHelpers` (`src/Reihitsu.Formatter`) | Read the three Core types; `CaptureRootConstruct` takes the joined-construct fact from `IsInJoinedConstruct`. No intended change of output | FMT-BREAK-017, FMT-BREAK-022, FMT-PIPE-024 |
| `AnalyzerResources.resx`, `CodeFixResources.resx`, `CodeFixResources.cs`, `.editorconfig`, `Reihitsu.sln` | Texts, severity, and rule page of RH5309 | change doc, *Texts* |
| `sdd/specs/README.md`, `line-breaks-lists-expressions.md`, `line-breaks-joins.md` | *Code owners* gain `PatternChainUtilities` and `JoinedConstructScopeUtilities` | - |
| `sdd/formatter-architecture.md` | The `LineBreakPhase` row names the new members | - |

The package README row and the rule page were already there.

## Policy owners
- Delimiter that starts its own line: `rg "StartsOwnLine|KeepsOpeningDelimiterOnItsLine|IsIntroducedByCaseLabel" src` — `PatternLineStartUtilities` (Core) alone; the other hits call it.
- Wrapped chain: `rg "IsMultiLineDelimitedPattern|NextToCombinator" src` — `PatternChainUtilities` alone.
- Joined construct: `rg "IsInJoinedConstruct|IsTuple\(|IsBetweenBraces\(|HoldsCodeBetweenBraces\(" src` — `JoinedConstructScopeUtilities`; `WidthConstructSurroundings` still hands the same predicates down its own walk for the wrap by width.
- Line start and column behind a comment: `CommentPositionUtilities.StartsLineInColumn`, reused.
- "On different lines" has two measurements on purpose: `LineBreakTriviaUtilities.SpansMultipleLines` reads the trivia of a tree being rewritten, the analyzer compares lines of the document, which keeps nested chains linear.

## Production diff size
`17 files changed, 736 insertions(+), 266 deletions(-)`. New types: the analyzer, the code fix, `PatternChainUtilities`, `JoinedConstructScopeUtilities`.

## Deleted special cases
_N/A._

## Tests run
All in Debug, with `--no-build` after `scripts/build.sh --configuration Debug` (0 errors, 0 warnings).

- Before the change, `--project analyzer --filter "FullyQualifiedName~RH5309"`: does not build, 8 errors, all for the two missing types, as the handover says.
- `--project analyzer`, filter RH5309, `Reihitsu.Analyzer.Test.SelfHosting`, `Resources`, `Metadata`, `RuleSeverity`: 230 passed, 0 failed.
- `--project cost --filter "FullyQualifiedName~RH5309"`: 5 passed, 0 failed.
- `--project formatter`, filter `BinaryOperator`, `LineBreak`, `Pattern`, `Joined`, `Tuple`, `ForHeader`, `WidthWrap`, `NodeInDocument`, `Slice`: 5174 passed, 0 failed.
- `--project architecture`: 375 passed, 0 failed, the spec checks of RH5309 included.
- `--project selfhosting --filter "Name~RH5309|Name~RH2008|Name~RH2111"`: 38 passed, 0 failed; RH5309 reports nothing in this repository.

Not run: a Release build, whole test projects.

## Disputed tests or scope
- No test is disputed.
- Scope: decision 4 names the FMT-BREAK-022 condition only. RH5309-004 also needs FMT-BREAK-017's "wrapped" and the joined-construct fact, which the formatter owned privately, so these moved to `Reihitsu.Core` too, as two new public types. Copies in the analyzer would have been second owners (FC-015). The moved code aside, this touches seven formatter files.
- The date is now January 2027 (UTC). The change doc lies under `sdd/changes/2026-12/` with the date `2026-12`; `02-spec-author.md` says it moves to `2027-01` when the merge falls into January. I left it.

## Architecture findings
_None._ The one decision 4 answers is resolved by the move.

## Follow-up candidates
_None._
