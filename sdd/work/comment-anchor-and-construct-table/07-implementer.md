Role: implementer
Commit: b6ccda0
Verdict: tests pass

## thoenissen/Reihitsu#1097

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/FluentChainAnalysisHelper.cs` | Content replaced: `IsAnchoredLink(token)` decides whether the token starts a link operator and an earlier link stands in the same chain. The old `IsLaterChainLink` and its four helpers had no other caller and are gone | SHARED-COMMENT-009 |
| `src/Reihitsu.Core/FluentChainUtilities.cs` | `GetInvokedLinkOperator` takes only a null-forgiving `!` as part of the link operator, no longer a `++` or `--`; its only production caller is `IsAnchoredLink` | SHARED-COMMENT-009 |
| `src/Reihitsu.Analyzer/Core/CommentPositionUtilities.cs` | `IsBinaryOperator` excludes `is` and `as`; new `IsTypeTestOrConversion`; `IsValidInsideRegion` asks `IsAnchoredLink` | SHARED-COMMENT-007, -008, -009 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5049…Analyzer.cs` | Also reports behind `is` and `as` | RH5049-001 |

### Policy owners

- `rg "IsBinaryOperator\(|IsValidInsideRegion\(" src`: `CommentPositionUtilities` owns both; callers are RH5049 and `CommentRegionAnalyzerBase`.
- `rg "GetInvokedLinkOperator" src`: one owner in `Reihitsu.Core`, one caller.
- `FluentChain` (SHARED-CHAIN-001) is a different model on purpose, as the change doc states, and is unchanged.

### Cost of the unguarded case

A comment in front of **every** link of a long chain got **better**, but is still more than linear. RH5038, Debug, measured with a temporary cost test on both trees (not committed), smallest wall-clock times under LF:

| Input | Before | After |
|---|---|---|
| 1000 / 8000 links `.B()` | 617 ms / 5777 ms, growth 75 | 37 ms / 183 ms, growth 40 |
| 100 / 800 links `?.B()` | 10 ms / 72 ms, growth 55 | within the bound of 20 |

The old code collected the links of the whole chain for each comment. What remains is the walk up the ancestors of each comment.

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

- Cleanup: `FluentChainUtilities.GetInvokedLinkOperator` now serves links that are no calls, so "Invoked" in its name is too narrow. Not renamed, because `FluentChainUtilitiesTests` and a `cref` in `RH5201MethodChainsShouldBeAlignedFormatterTests` use the name.

## thoenissen/Reihitsu#1098

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | `GetConstructDelimiters` is the one table of constructs and delimiters. New `StandsBetweenDelimiters` is the narrow question; `IsOwningConstruct` derives the wide one of FMT-INDENT-013 from the same table; `GetBraces` is split out of `TryGetEnclosingBraces`, which keeps its results | SHARED-COMMENT-006, FMT-INDENT-013 |
| `src/Reihitsu.Analyzer/Core/CommentPositionUtilities.cs` | `IsOwnedByNestedConstruct` asks the narrow question | SHARED-COMMENT-006 |
| `src/Reihitsu.Formatter/…/ListElementInteriorUtilities.cs` | `StandsInsideConstruct` replaces `FindOwningConstruct` and also counts the element or root itself; `LiesInListElement` asks it about the root's first token | FMT-BREAK-015, FMT-PIPE-024 |
| `src/Reihitsu.Formatter/…/ListElementInteriorJoinRewriter.cs` | Narrow boundary; only the gap in front of a string over several lines is kept, not the one behind it; `IsBraceOfAnotherOwner` keeps the braces other rewriters place | FMT-BREAK-015, FMT-BREAK-046 |
| `ArrayInitializerBraceLineBreakRewriter.cs`, `RootConstruct.cs`, `ListElementAligner.cs`, `CommentRegionAnalyzerBase.cs` | Documentation comments only | - |

Row 8 of *Decisions taken*: the join takes the brace of an array initializer onto the line in front of it without judging whether the initializer is on one line, and `ArrayInitializerBraceLineBreakRewriter`, unchanged, judges it on the final lines and moves the brace of a multi-line one back. No line of code there was needed. The one exception is a brace with a line break directly behind it: it already spans several lines, and joining and breaking it again would drop its indentation when the phase runs alone on finished output (FMT-PIPE-027). No new type.

Row 9: one table, both questions derived from it.

### Policy owners

- `rg "StandsBetweenDelimiters\(|IsOwningConstruct\(|GetConstructDelimiters\(" src`: the table is in `SyntaxIndentationUtilities` only. The narrow question is read by `CommentPositionUtilities` and `ListElementInteriorUtilities`, the wide one by `LineStartOwners`.
- `rg "StandsInsideConstruct\(|LiesInListElement\(" src`: `ListElementInteriorUtilities`, read by the join and by `ReihitsuFormatterHelpers.CaptureRootConstruct`.
- `GetIndentingScopeRange` also lists brace scopes. It answers another question (which scopes indent their children) and is unchanged.

### Checked beyond the tests

Generated statements, formatted with `Reihitsu.Cli` of this commit and of the state before it; the generators are not committed. LF only.

- 578 statements for each of 4 forms of a line break in front of an array initializer's brace: the result equals what the old formatter gives when the brace is written on the line, in one pass, for all of them.
- All other shapes (about 6,500 statements with `switch`, patterns, strings, initializers, comments, and the 7 brace forms in 14 to 21 contexts): a second run changes nothing.
- One side effect in line with FMT-INDENT-034: when `from i in new[]⏎{ 1 } select i⏎switch …` stands in an argument, the `switch` line, which stays, is indented from the line the join leaves and so gets another column.

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

### Production diff size

 11 files changed, 276 insertions(+), 225 deletions(-) (against the merge base `dedcf31`, documentation comments included). No new type, no new dependency. One new public member in `Reihitsu.Core`: `SyntaxIndentationUtilities.StandsBetweenDelimiters`.

### Deleted special cases

_N/A._

### Tests run

Debug. The first two filters are those of `06-test-implementer.md`; before the change they gave 112 and 69 failures, as it says.

| Run | Result |
|---|---|
| analyzer, filter of `06` | 966 passed |
| formatter, filter of `06` | 298 passed |
| cost, `CommentPositionAnalyzerBaseCostTests` and `LongExpressionCostTests` | 8 and 37 passed |
| analyzer, RH5035, RH5043, RH5044, RH5046, RH5047, RH5048, RH5204 | 216 passed |
| core, `SyntaxIndentationUtilitiesTests` and `FluentChain` | 81 passed |
| architecture | 367 passed |
| formatter, `LineBreaks`, `Indentation`, `ReihitsuFormatterNode`, `Pipeline`, `Pattern`, `Switch` | 5785 passed; run before the last edit, which touched only `FluentChainAnalysisHelper` and `FluentChainUtilities` and the layout of one file |
| analyzer, RH5106, RH5108, RH5111, RH5201, RH5205 | passed, in a run of 882 at the same state as the line above |

Not run: the Release build and the default run (cleaner, validator).
