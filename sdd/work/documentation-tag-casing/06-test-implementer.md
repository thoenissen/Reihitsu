Role: test implementer
Commit: 9fdf865
Verdict: tests written

The disputed test is corrected. The Release build fails on production code, which is for the implementer (*Findings*).

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixIsOneActionWithItsTitle` | RH8205-008 | `GetCodeFixActionsAsync` | passes; compares the title with `CodeFixResources.RH8205Title` instead of a literal |

No other test changed.

## Findings
- `src/Reihitsu.Analyzer/Rules/Documentation/RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer.cs` line 239, the `foreach` in `PushElements`: `error S3267: Loops should be simplified using the "Where" LINQ method`. It fails every Release build that includes the analyzer, so `scripts/test.sh` fails with its default configuration. Debug builds pass, and the implementer's handover lists only Debug runs.

## Not covered, and why
The test no longer pins the wording of the title, because `ResourceTextLiteralTests.TestSourcesQuoteNoResourceText` forbids quoting it. The resource value was compared by eye with the change doc and is the same text.

## Commands
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH8205"`: 82 passed, 0 failed (includes the corrected test)
- `scripts/test.sh --configuration Debug --project architecture`: 368 passed, 0 failed
- Both without `--configuration Debug`: the build fails as above, no test ran

## Follow-up candidates
_None._
