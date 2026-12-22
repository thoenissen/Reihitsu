Role: test implementer
Commit: b6d1cc4
Verdict: tests written

Every test below passes on the unchanged production code: no output changes in this run, so all of them are characterization tests and none was red first.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ProgramTests.ParseArgumentsLangVersionInvalidValueReturnsArgumentError` (`foo`, `99`, empty, `--check`, `{0}`) — was two fragment checks, now the whole message by equality; replaces `ParseArgumentsLangVersionUnknownNumberReturnsArgumentError` | CLI-002, FC-017 | `Program.ParseArguments` | pass |
| `ProgramTests.ParseArgumentsLangVersionInvalidValueIsReportedAlikeUnderTurkishCulture` | CLI-002 | `Program.ParseArguments` | pass |
| `ProgramTests.ParseArgumentsValidLangVersionAfterInvalidOneKeepsArgumentError` | CLI-002 | `Program.ParseArguments` | pass |
| `ProgramTests.ParseArgumentsLangVersionUpperCasePreviewIsClampedAndKeptAsWritten` | CLI-004 | `Program.ParseArguments` | pass |
| `CliEndToEndTests.MainLangVersionInvalidValueReturnsErrorAndLeavesFileUntouched` — was fragment checks for `foo`, now `99` with the whole standard error (message, then the text `--help` prints), empty standard output, exit code 2, file untouched | CLI-002, CLI-004 (both tags were there), FC-017 | `ConsoleCapture` | pass |
| `PipelineTraceCommandLanguageVersionTests.ExecuteAsyncInvalidLangVersionArgumentsReturnError` — new rows: `{0}`; a repetition before an invalid value and before a missing one | no requirement, FC-003 | `RunAsync` | pass |
| `PipelineTraceCommandLanguageVersionTests.ExecuteAsyncInvalidLangVersionIsReportedAlikeUnderTurkishCulture` | no requirement | `RunAsync` | pass |
| `PipelineTraceCommandLanguageVersionTests.ExecuteAsyncPreviewWarnsAndTracesAsWithoutTheOption` — new row `PREVIEW` | no requirement | `RunAsync` | pass |
| `CodeFixRunCommandLanguageVersionTests.ExecuteAsyncInvalidLangVersionArgumentsReturnError` — new rows: a repetition before an invalid value and before a missing one | no requirement, FC-003 | `ExecuteAsync` | pass |
| `CodeFixRunCommandLanguageVersionTests.ExecuteAsyncPreviewWarnsAndRunsAsWithoutTheOption` — new row `PREVIEW` | no requirement | `RunAsync` | pass |
| `CompileFixtureCommandArgumentTests.ExecuteAsyncLowersPreviewToTheNewestVersionWithAWarning` — new row `PREVIEW`; the whole line without trimming | no requirement, FC-017 | `RunAsync` | pass |
| `CompileFixtureCommandArgumentTests.ExecuteAsyncRejectsAnInvalidLangVersion`, `…RejectsAMissingLangVersionValue`, `…RejectsARepeatedLangVersion` — were fragment checks that a doubled tool name would pass, now the whole standard error by equality | no requirement, FC-017 | `RunAsync` | pass |

Both culture tests first assert that the runtime applies the Turkish casing rules, so they cannot pass in a culture-invariant runtime without checking anything.

`ParseArgumentsLangVersionInvalidValueReturnsArgumentError` lost its CLI-004 tag: it verifies the message of CLI-002 only.

## Scenarios (bug fix)

_N/A._ Not a bug.

## Not covered, and why

Pinned by existing tests, so no new one:

- The missing value: `ParseArgumentsLangVersionWithoutValueReturnsArgumentError` and `MainLangVersionWithoutValueReturnsError` for `reihitsu-format`, the error rows named above for the tools.
- The last value wins and the too-new mark is reset: `ParseArgumentsRepeatedLangVersionUsesLastValue`.
- `99`, an empty value, and an option-like value for `trace` and `apply-fix`: the existing rows of `ExecuteAsyncInvalidLangVersionArgumentsReturnError`.
- `default`, `latest`, concrete versions: `ProgramTests`, `ExecuteAsyncFromCSharp11…` of each tool.

Left out:

- An empty value, an option-like value, and the two repetition orders for `compile-fixture`: `rg -n "TryParseLanguageVersion\(" src/Reihitsu.Tooling` shows it and `apply-fix` calling the one `CodeFixRunCommand.TryParseLanguageVersion`, and the change doc keeps one definition for the tools. Its tool name and its own warning are pinned above.
- The Turkish culture for `apply-fix` and `compile-fixture`, and `{0}` for them: `02-skeptic.md` asks for one tool, and the change doc gives the tools one definition.
- FC-015 and FC-016 (a surviving copy) and FC-031 (stale comments): not visible to a behavior test; for the review of the diff.
- The remaining failure classes and every matrix: no syntax node, token, trivia, formatter phase, analyzer, or code fix is touched.

## Commands

```shell
scripts/test.sh --project cli --filter "FullyQualifiedName~ProgramTests|FullyQualifiedName~PipelineTraceCommandLanguageVersionTests|FullyQualifiedName~CliEndToEndTests.MainLangVersion"
scripts/test.sh --project tooling --filter "FullyQualifiedName~CodeFixRunCommandLanguageVersionTests|FullyQualifiedName~CompileFixtureCommandArgumentTests"
scripts/test.sh --project architecture
```

Results: 122, 42, and 331 passed, 0 failed.

## Follow-up candidates

_None._
