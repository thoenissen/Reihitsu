Role: implementer
Commit: 96eaf35d77b580912b9c9acf1a3418ffad57988a
Verdict: test disputed

Every handed-over test passes except one (2 rows), whose fixture the test library refuses. Two further existing tests, which the test handover does not name, still assert the old output for region text. All are under *Disputed tests or scope*.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxTriviaUtilities.cs` | New `GetDirectiveLayoutTrivia`: the whitespace trivia next to a directive's tokens and, for a directive whose keyword is `region` or `endregion`, the text behind it | RH5601-001, RH5601-002, FMT-TAB-002 |
| `src/Reihitsu.Core/FormattingTextAnalysisUtilities.cs` | `GetReportedTabs` looks at that trivia of a directive only, instead of at the whole directive; this reaches the analyzer, its fix, and the check that withholds the other fixes | RH5601-001, RH5601-002, SHARED-FIX-015 |
| `src/Reihitsu.Formatter/Pipeline/TabReplacement/TabReplacementPhase.cs` | The directive pass replaces the tabs in that trivia, so also those in a region's text, which the compiler keeps as a message or, when it starts with `//`, as a comment | FMT-TAB-002, FMT-PIPE-019 |

An `#endregion` that no `#region` opens is a `BadDirectiveTrivia` for the compiler. It is recognized by its keyword, so RH5601 reports every tab on its line, as before. The compiler gave an error for each such line in a small probe, also in a branch not compiled, so the formatter skips the file.

## Policy owners

`rg -n "GetDirectiveLayoutTrivia|HasWhitespaceTab" src -g '*.cs'` and `rg -n "'\\\\t'" src -g '*.cs'`: which tab on a directive's line is layout has one owner, `SyntaxTriviaUtilities.GetDirectiveLayoutTrivia`, with two callers, `GetReportedTabs` and `TabReplacementPhase`. Before, each decided it on its own. No other private copy found.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 3 files changed, 87 insertions(+), 24 deletions(-). No new type; one new public method in `Reihitsu.Core`.

## Deleted special cases

_N/A._

## Tests run

All in Debug. Before the change, the results matched the test handover: Analyzer 61 failed and 206 passed, Formatter 7 failed and 101 passed, cost class 3 failed and 6 passed.

After the change (the filters include the handover's commands, plus neighbouring classes):

| Command | Result |
|---|---|
| `scripts/test.sh --configuration Debug --project analyzer --filter` RH5601UseTabsCorrectly, RH5103…TabTests, RH5602CodeMust, RH5202, RH5111 | 984 passed, 2 failed (disputed test 1) |
| the same with RH7303, RH7309, RH7310, ReihitsuCodeFixProviderBase, RH5601UseTabsCorrectly, RH5602CodeMust | 721 passed, 2 failed (the same two rows) |
| `--project formatter --filter` TabReplacement, ReihitsuFormatterNodeRegionTests, PhaseColumnOwnershipTests, ObservedPipelineTests, FormattingPipelineTests, DirectiveLineEndWhitespaceTests, RegionLineFormTests, Region | 530 passed, 2 failed (disputed test 2) |
| `--project formatter --filter` InactiveDirective, DirectiveLineEndWhitespaceTests, FormattingPipeline | 114 passed |
| `--project core --filter` FormattingTextAnalysis, SyntaxTriviaUtilities | 103 passed |
| `--project cost --filter FullyQualifiedName~ReportedTabCheckCostTests`, run on its own | 9 passed |
| `--project architecture` | 368 passed |

No test measures the phase's cost for many region directives, so I timed `reihitsu-format --check` once per file, Debug build: 1000 regions with a tab 1.2 s (four spaces instead: 0.9 s), 4000 regions 2.5 s (2.3 s).

## Disputed tests or scope

1. `RH5601UseTabsCorrectlyDirectiveTests.OnlyATabDirectlyBehindTheMarkerIsReportedAtTheTopOfAFileBasedProgram`, LF and CRLF. The expected diagnostics are right and are met. The test then fails in the test library's own suppression check ("Verifying exclusions in '#pragma warning disable' code"), which puts a `#pragma` line in front of the source: `(2,1): error CS9378: '#!' must be the first characters on the first line of the file`. Before the change the test stopped earlier, at the diagnostic count, so this did not show. No production change can make it pass. With `TestBehaviors.SkipSuppressionCheck` set for a trial, both rows passed; I reverted that edit.
2. `TabReplacementPhaseWholeFileTests.ReplacesTheTabsAroundAndInsideTheDirectivesOfALargeFile` and `.ReplacesTheTabsInsideTheDirectivesOfALargeFileWithoutTabsInTheCode` (`tests/Reihitsu.Formatter.Test/Unit/TabReplacement/`). `GenerateFileWithDirectives` writes a fixed tab into `#region Part1→of the file` and `#endregion // Part1→of the file`, in the input and in the expected text, and the first test's summary says these tabs are kept. FMT-TAB-002 now says each becomes four spaces, which is what the phase writes. The first assertion that fails is on exactly this tab; it stops there, so the rest of the comparison is not shown. Both passed before the change and are not in the test handover.
3. Scope: `GetDirectiveLayoutTrivia` is a new public member of `Reihitsu.Core`. The assembly is shared, and the analyzer side and the formatter need the same answer.

## Architecture findings

_None._

## Follow-up candidates

_None._

## Prompt

The prompt carried no intended fix, suspected cause, or hoped-for verdict.
