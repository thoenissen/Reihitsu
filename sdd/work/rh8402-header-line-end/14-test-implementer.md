Role: test implementer
Commit: cd2db14
Verdict: reproduced

Repair round 2, decision 10. `04-test-implementer.md` and `11-test-implementer.md` still hold for everything not named here. Decision 10 names an intended fix; the expected values come from RH0001-006 and the line terminators of C#, not from it.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Analyzer/RH0001ConfigurationFileMustBeValidAnalyzerTests.cs`. 13 new cases: 3 fail, 10 pass; the 228 existing cases of the class pass.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `HeaderLineWithoutCommentBehindALineTerminatorIsReported` (U+0085, U+2028, U+2029) | RH0001-006 | `VerifyConfiguration` | fail |
| the same (`\n`, `\r`, `\r\n`) | RH0001-006 | `VerifyConfiguration` | pass |
| `HeaderLineWithCommentBehindALineTerminatorIsValid` (`\r`, `\r\n`, U+0085, U+2028, U+2029) | RH0001-006 | `VerifyConfiguration` | pass |
| `CharacterThatIsNoLineTerminatorDoesNotStartAHeaderLine` (U+000B, U+000C) | RH0001-006 | `VerifyConfiguration` | pass |

The three failures are "expected 1 diagnostic, actual 0".

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `copyrightText` is `// a`, U+0085, U+2028, or U+2029, `b` | not applicable | RH0001 | reproduced | no diagnostic; expected the comment-header problem on the `copyright` section |
| `// a`, U+2028, `b`, with a file `namespace N;` | LF, CRLF | RH8402 code fix, `scripts/apply-fix.sh` | reproduced | the fix writes `// a`, then `b` as code; the script reports `invalid-result` for both |

## Not covered, and why

- A line behind `\n` that starts with `//`: pinned by `ValidCopyrightConfiguration`.
- A header that ends in a line terminator stays valid: pinned for U+2028 by `FixWritesOneDetectedLineBreakForAHeaderEndingInAUnicodeLineTerminator` in the RH8402 test class, which needs an accepted configuration.
- A `/* */` header of several lines, which needs no `//`: pinned by the RH8402 tests with `* Copyright` lines.
- RH8402 with a header RH0001 reports: no new test. From reading, not run: the RH8402 analyzer registers nothing when the configuration has errors, so the second scenario then has no diagnostic to fix.
- The other failure classes: the change reads one configuration string; no syntax, trivia, or formatter code is reached.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH0001Conf"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8402"
scripts/test.sh --project architecture
```

Architecture tests: 368 passed. The RH8402 class was not run again; this pass changes neither it nor production code.

## Follow-up candidates

_None._
