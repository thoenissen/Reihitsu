Role: test implementer
Commit: 2fa3981fa839fd053b45e669e202679e3c18df37
Verdict: tests written

Narrow follow-up to `05-test-implementer.md` for thoenissen/Reihitsu#1083: the two disputed tests of `06-implementer.md` are repaired (decisions 8 and 9), and no other existing test was found that pins the old output. The rest of the matrix stands.

## Tests

Paths are under `tests/`. *Expected now* is the result on this head, with the production change of 96eaf35. All of them failed on the parent of 96eaf35, for the reason given.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Reihitsu.Analyzer.Test/Formatting/RH5601UseTabsCorrectlyDirectiveTests.OnlyATabDirectlyBehindTheMarkerIsReportedAtTheTopOfAFileBasedProgram` (LF, CRLF) | RH5601-001, RH5601-002 | Verify with the parser feature FileBasedProgram | green; before the change 5 diagnostics instead of 2 |
| `Reihitsu.Formatter.Test/Unit/TabReplacement/TabReplacementPhaseWholeFileTests.ReplacesTheTabsAroundAndInsideTheDirectivesOfALargeFile` | FMT-TAB-001, FMT-TAB-002, FMT-TAB-003 | AssertReplacesUnderEveryLineEnding (LF, CRLF) | green; before the change the tab in the text of `#region` and `#endregion` was kept |
| `TabReplacementPhaseWholeFileTests.ReplacesTheTabsInsideTheDirectivesOfALargeFileWithoutTabsInTheCode` | FMT-TAB-002 | the same | green; the same reason |

What changed:

- **File-based program.** The fixture and its two expected diagnostics are unchanged; RH5601-001 and RH5601-002 give them (only a tab directly behind `#!` or `#:`). `TestBehaviors.SkipSuppressionCheck` is set, with a comment that states why: the check puts a `#pragma` line in front of `#!`. The other checks of the helper still run.
- **Whole file.** `GenerateFileWithDirectives` writes the whitespace it is given between the words of the text of `#region` and `#endregion`, instead of a fixed tab, so the input holds a tab and the expected text four spaces there, as FMT-TAB-002 states. The summaries that said these tabs are kept are corrected. The tabs in disabled text are still expected to stay (FMT-TAB-003).

## Scenarios (bug fix)

_N/A._ The lane is a behavior change.

## Search for other tests that pin the old output

The earlier search looked for a tab next to a directive in one string; the two whole-file tests build the line from fragments, so it missed them. This search does not depend on the line: every `.cs` file under `tests/` that holds a tab in any written form (`\t`, a real tab, `→`, `»`, `\u0009`, `\x9`) and, anywhere in it, a directive in a string. It finds both whole-file tests. No file with a tab builds the `#` of a directive separately.

- Every class it named in the Analyzer and Formatter test projects was run and passes, except `ReportedTabCheckCostTests`, which this pass did not change or run; `06-implementer.md` reports it green after the change.
- In `Reihitsu.Cli.Test`, the one hit, `PipelineTraceCommandTests`, passes. The hits in the Playground, self-hosting, and architecture test projects were judged by reading: their tabs stand in code or in the test's own code, not in a directive's text.
- Limit: a fixture whose tab comes from a helper in another file is found only if its own file also writes a tab. A test that passes although its summary describes the old behavior would not show in the run either; the test summaries that mention a tab and a directive were read for this, and none does.

## Not covered, and why

- **A kept tab in the text of another directive, in the large file:** not added; `TabReplacementPhaseTests.TabsInRegionTextAreReplacedAndTabInsideWarningMessageIsKept` and the row tables of `RH5601UseTabsCorrectlyFormatterTests` pin it.
- Everything else as in `05-test-implementer.md`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5601UseTabsCorrectlyDirectiveTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~TabReplacement"
scripts/test.sh --project architecture
```

Results in Debug on this head:

| Run | Result |
|---|---|
| Analyzer, every class of the search | 6501 passed |
| Formatter, every class of the search and TabReplacement | 2898 passed |
| Cli, PipelineTraceCommandTests | 26 passed |
| Core, FormattingTextAnalysis, SyntaxTriviaUtilities, DocumentationCommentUtilities | 210 passed |
| Architecture | 368 passed |

The run on the parent of 96eaf35 with the two repaired files: Formatter whole-file class 2 failed and 7 passed, the file-based-program test 2 of 2 rows failed.

## Follow-up candidates

_None._

## Prompt

The prompt carried no intended fix, suspected cause, or hoped-for verdict for the production code; that the two tests change is decided by decisions 8 and 9, and their expected values were taken from the specs.
