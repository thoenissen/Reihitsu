Role: test implementer
Commit: 3f3596b
Verdict: tests written

Follow-up to `06`, for decisions 8 and 9 of `00-lead.md`. The production code (fd9e868) existed before these tests, so all of them are green and none was seen red; I changed no production code to make one fail. No intended fix or hoped-for verdict was in the prompt.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ReihitsuFormatterGeneratedMarkerTests.TreeStatedNotGeneratedIsFormatted` (`//` marker, `/* */` marker, no marker; LF, CRLF, second pass; `GetDocumentSkipReason` gives `None`) | FMT-PIPE-006 | `FormatterTestsBase`, `FormatSyntaxTree` | green |
| `…HeaderOfATreeStatedNotGeneratedIsTreatedAsOneWithoutAMarker` (longer header above usings; LF, CRLF) | FMT-PIPE-006 | same | green |
| `…TreeStatedNotGeneratedIsStillLeftUnchangedForAnotherReason` (syntax error, hidden code; same tree, nothing reported, `GetDocumentSkipReason` names the reason) | FMT-PIPE-006 | same | green |
| `…UnsupportedShapeIsReportedOnlyWhenTheTreeIsStatedNotGenerated` (with and without the statement) | FMT-PIPE-006, FMT-UNSUP-001 | same | green |
| `PipelineTraceCommandGeneratedCodeTests.ExecuteAsyncRejectsAFaultyConfigurationBeforeItSkipsAGeneratedName` (exit code 2 with the problem; with `--max-line-length` the file is skipped, exit code 0) | none (tool; `scripts/README.md`) | `PipelineTraceCommand.ExecuteAsync` | green |

The private helper `FormatTree` of the first class has a new optional parameter `isNotGenerated`; the existing assertions are unchanged.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
- **A marker without the statement**, for every marker form, and markers that do not count — pinned by `HeaderWithTheMarkerLeavesTheFileUnchanged` and the other tests of the same class.
- **The statement through the CLI** — pinned by `CliGeneratedCodeSettingEndToEndTests`.
- **The trace on an ordinary name below a faulty `reihitsu.json`** — pinned by `PipelineTraceCommandMaximumLineLengthTests.ExecuteAsyncRejectsALengthReihitsuFormatRejects`. The other problems RH0001 reports are found by the lookup shared with the CLI (`FileSettingsLookup.CheckAsync`) and need no trace test each.

## Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterGeneratedMarkerTests"
scripts/test.sh --project cli --filter "FullyQualifiedName~PipelineTraceCommandGeneratedCodeTests"
scripts/test.sh --project architecture
```

Results (red / green), Debug configuration: 0 / 35, 0 / 12, 0 / 368.

## Follow-up candidates
_None._
