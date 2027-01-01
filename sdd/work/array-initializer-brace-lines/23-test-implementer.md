Role: test implementer
Commit: c43ca85efe2a280c6108a20eb7a7dd71d5e73c99
Verdict: tests written

Repair of finding 3 in `21-auditor.md`: one test renamed in `tests/Reihitsu.Analyzer.Test/Formatting/RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzerTests.cs`. Its input, assertion, summary, and requirement tags are unchanged.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `OpeningOrClosingBraceIsReportedForASingleLineBreakInsideTheBraces` (was `OpeningBraceIsReportedForEveryLineBreakInsideTheBraces`) | RH5310-001, RH5310-002, RH5310-003 | `VerifyDiagnostics` | passes, not run |

## Not covered, and why

- No build, no test, and no `scripts/format.sh` (it builds the CLI) ran here: the implementer builds in the same tree at the same time. The cleaner and the validator run the class afterwards. The diff is one identifier on one line.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzerTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
