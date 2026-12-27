Role: test implementer
Commit: dc6e4d2
Verdict: tests written

Repair round 3, decision 12. `04-test-implementer.md` and `11-test-implementer.md` still hold for everything else. The prompt says the tests are expected to pass; the expected values come from RH8402-002 and change 6, and none was adjusted.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests.cs`. 11 new cases, all pass; the 143 existing cases pass.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ConfiguredUnicodeLineTerminatorBetweenHeaderLinesIsComparedAsTheFirstLineBreakOfTheFile` (U+0085, U+2028, U+2029, white space in front of U+2028), each with `\n`, `\r\n`, and the character itself as the file's line break | RH8402-002 | `VerifySpecificationFileIsNotReported` | pass |
| `FixWritesAUnicodeLineTerminatorBetweenHeaderLinesInTheDetectedLineEnding` (the same 4), LF and CRLF | RH8402-002, RH8402-005 | `VerifySpecificationFileFixInBothLineEndings` | pass |
| `HeaderRepeatingAConfiguredUnicodeLineTerminatorIsReportedWhenTheFirstLineBreakIsAnotherOne` (3), LF and CRLF: decision 11 | RH8402-002, RH8402-006 | `VerifySpecificationFileFixInBothLineEndings` | pass |

The white-space rows cover RH8402-002's "end of every line" for the line breaks it now names. The tests were not run against `main`; `18-spec-author.md` ran the U+2028 inputs there and saw the old output.

## Not covered, and why

- The character at the end of the header: pinned by `FixWritesOneDetectedLineBreakForAHeaderEndingInAUnicodeLineTerminator`.
- A line behind the character that is not a comment (RH0001-006): pinned by the tests of cd2db14.
- Fix All: unchanged, see `04-test-implementer.md`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8402"
scripts/test.sh --project architecture
```

RH8402: 154 passed. Architecture tests: 368 passed.

## Follow-up candidates

_None._
