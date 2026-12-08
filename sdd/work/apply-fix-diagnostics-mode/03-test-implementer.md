Role: test implementer
Commit: see the commit that adds this handover (one commit with the test change)
Verdict: tests written

Follow-up round: `Reihitsu.ArchitectureTests` `ResourceTextLiteralTests.TestSourcesQuoteNoResourceText` reported six literals in `tests/Reihitsu.Tooling.Test/Unit/CodeFixRunCommandDiagnosticsOnlyTests.cs` that quoted the RH7101 and RH8011 message texts. My prompt carried no intended fix or suspected cause.

## Change

- The expected diagnostic lines now read the message from the analyzer's own descriptor: `GetMessage(analyzer, id)` takes `SupportedDiagnostics.Single(d => d.Id == id).MessageFormat.ToString(CultureInfo.InvariantCulture)` (the culture the command renders messages in) and asserts it holds no `{0}` placeholder, so the format is the reported text. Two static fields hold the RH7101 and RH8011 messages; the six lines are interpolated strings over them. `AnalyzerResources` is internal to `Reihitsu.Analyzer`, so the descriptor is the public route to the resource text.
- Nothing asserted is weaker: every line is still compared whole (path, 1-based span with exclusive end column, ID, message), in the same counts and positions. Only the message fragment now follows the resource instead of a copy of it.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CodeFixRunCommandDiagnosticsOnlyTests.ExecuteAsyncListsTheDiagnosticsOfARuleWithoutCodeFix` (2 rows) | tooling, no spec | `CodeFixRunCommand.ExecuteAsync` | pass |
| `...ExecuteAsyncListsTheDiagnosticsOfARuleWithCodeFixWithoutFixing` | same | same | pass |
| `...ExecuteAsyncListsEveryDiagnosticOfAFixtureInSourceOrder` | same | same | pass |
| `...ExecuteAsyncReportsNoDiagnosticNextToAReportingFixtureAndSummarizes` | same | same | pass |
| `ResourceTextLiteralTests.TestSourcesQuoteNoResourceText` | test convention | architecture scan | pass |

## Scenarios (bug fix)
Not a bug fix.

## Not covered, and why
No new behavior; the round only changes how four existing tests spell an expected value.

## Commands
```shell
scripts/test.sh --project tooling                     # 306 passed
scripts/test.sh --project architecture                # 282 passed
scripts/test.sh --project architecture --filter "FullyQualifiedName~ResourceTextLiteralTests"
```

## Follow-up candidates
_None._
