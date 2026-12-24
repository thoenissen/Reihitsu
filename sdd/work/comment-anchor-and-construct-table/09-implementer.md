Role: implementer
Commit: 0b6f17e
Verdict: tests pass

Rows 18 and 19 of *Decisions taken*. No behavior changes; `07-implementer.md` stays valid except for the names below.

## thoenissen/Reihitsu#1097

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/FluentChainUtilities.cs` | `GetInvokedLinkOperator` is now `GetLinkOperator`; the body is unchanged | SHARED-COMMENT-009 |
| `src/Reihitsu.Analyzer/Core/FluentChainAnalysisHelper.cs` | The one production caller | - |
| `tests/Reihitsu.Core.Test/FluentChainUtilitiesTests.cs` | Two calls and the names of the two test methods; no input or assertion changed | - |
| `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5201MethodChainsShouldBeAlignedFormatterTests.cs` | One `cref` | - |

### Policy owners

`rg "GetInvokedLinkOperator" src tests`: none left. `rg "GetLinkOperator\(" src`: one owner, `FluentChainUtilities`, and one caller. `FluentChain.GetLinkOperatorTokens` is a different, existing method: it returns every operator token of a link of the SHARED-CHAIN model.

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1098

### Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/ConstructDelimiterUtilities.cs` | New type. Holds `StandsBetweenDelimiters`, `IsOwningConstruct`, `TryGetEnclosingBraces`, and the private `GetConstructDelimiters` and `GetBraces`, moved with unchanged bodies | SHARED-COMMENT-006, FMT-INDENT-013 |
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | Those five methods are gone; RH2111 no longer reports the class | - |
| `CommentPositionUtilities.cs`, `ListElementInteriorUtilities.cs`, `LineStartOwners.cs`, `ListElementAligner.cs`, `TargetAttributePlacementCodeFixProviderBase.cs` | Calls and `cref`s name the new type | - |
| `sdd/specs/shared/comment-placement.md`, `sdd/specs/README.md` | `ConstructDelimiterUtilities` added to *Code owners* and to the index row | - |

`TryGetEnclosingBraces` moved too, although it is not part of this run's change, because it reads `GetBraces`, the part of the table it shares with the other two questions. In the summary of `TryGetEnclosingBraces`, the `cref` to the private `GetIndentingScopeRange` now names the public `IsIndentingScope`, which asks the same question.

### Policy owners

`rg "GetConstructDelimiters\(|GetBraces\(" src`: the table is in `ConstructDelimiterUtilities` only.

### Disputed tests or scope

One new public type in `Reihitsu.Core`, allowed by row 19. It adds no new public method; the three public methods moved.

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

### Production diff size

This round: 9 files changed, 144 insertions(+), 127 deletions(-). The whole run against the merge base: 14 files changed, 338 insertions(+), 270 deletions(-). New type: `ConstructDelimiterUtilities`.

### Deleted special cases

_N/A._

### Release build

`scripts/build.sh --no-incremental`: the whole solution builds with 0 warnings and 0 errors. Nothing is left for another role to fix. `scripts/format.sh` over the 11 changed C# files changed none of them.

### Tests run

Release, with `--no-build` on that build.

| Run | Result |
|---|---|
| analyzer, filter of `06` plus RH5035, RH5043, RH5044, RH5046, RH5047, RH5048, RH5106, RH5108, RH5201, RH5204, RH5205, and RH55 (attribute placement, which calls `TryGetEnclosingBraces`) | 2504 passed |
| formatter, filter of `06` plus `LineBreaks`, `Indentation`, `ReihitsuFormatterNode`, `Pipeline`, `Pattern`, `Switch` | 5792 passed |
| core, `SyntaxIndentationUtilitiesTests` and `FluentChain` | 81 passed |
| cost, `CommentPositionAnalyzerBaseCostTests` and `LongExpressionCostTests` | 8 and 37 passed |
| architecture | 367 passed |

Not run: the default run (validator).
