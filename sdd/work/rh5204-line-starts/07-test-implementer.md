Role: test implementer
Commit: e0bae32
Verdict: tests written

Decisions 10 and 11 of `00-lead.md`. No production file is changed. Three new tests, all green on the head.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LongRunsOfCommentLinesAreAnalyzedInLinearTime` in `RH5204IndentationMustUseFourSpacesPerScopeLevelLineStartTests` | FC-046 (no tag) | `AssertAnalysisGrowsLinearlyAsync` | green; red before 7da4a6b |
| `BeginsPartAtScopeLevelRecognizesEveryLabelOfASwitchSection` in `SyntaxIndentationUtilitiesTests` | FMT-INDENT-034, RH5204-001 | direct call | green |
| `BeginsPartAtScopeLevelLeavesOutTheAttributeListsOfTheFile` in `SyntaxIndentationUtilitiesTests` | none (contract of the shared member, decision 6) | direct call | green |

**Cost test (decision 10).** One input holds a run of comment lines above a type (a path `main` has) and one at the end of the file (the new path), 1,000 and 8,000 lines each. The bound for the ratio is 20. Measured in a throwaway worktree, Debug, LF, processor time of the large input:

| Code | Large input | Ratio | Result |
|---|---|---|---|
| Head | 48 ms | 4.8 | passes, also under CRLF (7.0) |
| `src` of the commit before 7da4a6b | 2,766 ms | 61 | fails on the ratio |
| Head without the early answer in `StartsLineAtLeadingTriviaIndex` | 5,527 ms | 62 | fails on the ratio |

The two red runs stop at the LF assertion, so CRLF was not measured there.

**Shared predicate (decision 11).** To find what no test pins, I changed one condition of the predicate at a time in the same worktree and ran the RH5204 tests, and where they stayed green the formatter tests for `FMT-INDENT` and `Indentation`:

| Changed condition | Result |
|---|---|
| `else`; section and label together; every brace accepted; every attribute list accepted; the body of a lambda refused | caught by an RH5204 test |
| `catch`; `finally` | caught by formatter tests alone, such as `TryCatchFinallyBracesAreMovedToNewLines` |
| Switch label alone | caught by none: only a second label of a section shows it. New test, which catches it |
| Attribute lists of the file accepted | caught by none, because no user's output differs. New test, which catches it |
| Switch section alone | caught by none, and cannot be: a section always starts with a label |
| A brace of a scope whose other brace is missing | caught by none; no test added, see below |

## Scenarios (bug fix)
_Not a bug fix._

## Not covered, and why
- **The other conditions of the predicate** (statement, member, accessor, `using`, extern alias, the `while` of a `do`, the attribute lists it accepts, the token behind them, the `;` behind a type's closing brace): I did not change these one by one. By reading, the tests of 05 mark or exclude each as a line of its own, for example `WhileOfADoStatementAndTheCommentAboveItAreReportedAndFixed` and `SemicolonBehindTheClosingBraceOfATypeIsNotReported`.
- **Missing brace:** a syntax error. The predicate asks `IsIndentingScope`, whose answer `GetChildIndentLevelAddsNoLevelWhenABraceIsMissing` pins.
- **Results of `StartsLineAtLeadingTriviaIndex`:** unchanged by 7da4a6b; the existing tests in `TokenGapAnalysisTests` pin them.
- **A cost test per consumer of `StartsLineAtLeadingTriviaIndex`:** they call the one shared method.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5204"
scripts/test.sh --project core --filter "FullyQualifiedName~SyntaxIndentationUtilitiesTests|FullyQualifiedName~TokenGapAnalysisTests"
scripts/test.sh --project architecture
```

Results on the head: 161, 49, and 368 passed, none failed.

## Follow-up candidates
_None._
