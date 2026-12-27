Role: test implementer
Commit: 4be457b
Verdict: tests written

Repair round 2, finding 1 of `10-auditor.md`, plus the member the lead added from `12-spec-author.md`. `04-test-implementer.md` still holds for everything not named here. `10-auditor.md` and decision 7 name an intended fix; no expected value rests on it.

## Tests

All in `tests/Reihitsu.Analyzer.Test/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests.cs`. 17 new cases: 16 fail, 1 passes; the 126 existing cases pass. "Both" means LF and CRLF in one case.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixKeepsTheLineTerminatorBehindAContinuedHeader` (U+0085, U+2028, U+2029) | RH8402-006 | `VerifySpecificationFileFixInBothLineEndings` | fail |
| the same, lone `\r`: the other side of the condition | RH8402-006 | `VerifySpecificationFileFixInBothLineEndings` | pass |
| `FixKeepsTheUnicodeLineTerminatorBehindAnOldHeader` (3) | RH8402-006 | `VerifySpecificationFileFixInBothLineEndings` | fail |
| `FixKeepsOneBlankLineOfUnicodeLineTerminatorsBehindAContinuedHeader` | RH8402-006 | `VerifySpecificationFileFixInBothLineEndings` | fail |
| `FixKeepsTheUnicodeLineTerminatorBehindACommentOnTheLineOfADelimitedHeader` (2) | RH8402-006 | `VerifySpecificationFileFix` | fail |
| `FixInsertsHeaderInFrontOfAUnicodeLineTerminatorAndAComment` (3): the added member | RH8402-005 | `VerifySpecificationFileFixInBothLineEndings` | fail |
| `FixWritesOneDetectedLineBreakForAHeaderEndingInAUnicodeLineTerminator` (4) | RH8402-005, RH8402-006 | `VerifySpecificationFileFixInBothLineEndings` | fail |

- The first 12 failing cases differ from the expected text only by the superfluous line break.
- The last test fails because the written header keeps its U+2028; in the case with U+2028 behind the old line, superfluous line breaks come on top. See *Open*.
- Expected value of the added member: a comment without the word `copyright` starts the file, so the header is inserted at its start (RH8402-005, first bullet); the text behind it starts with a line terminator RH8402-003 names, so no line break is added. `<U+2028>// File note` becomes the header, U+2028, `// File note`.

## Open

`FixWritesOneDetectedLineBreakForAHeaderEndingInAUnicodeLineTerminator` conflicts with decision 8. RH8402-005 has every line break of the written header in the detected line ending, so a configured header ending in U+2028 must be written with `\n` or `\r\n`. `CopyrightHeaderTemplateResolver.NormalizeLineEndings` leaves the character, and decision 8 leaves that method alone.

Measured in a throwaway worktree, since deleted: with only the code fix's two checks widened, these 4 cases still fail and the other 139 pass; with that method widened as well, all 143 pass.

The test is alone in commit 4be457b. The lead either takes the method into this round, or reverts that commit and keeps decision 8. In the second case the output differs from RH8402-005 in the character of the line break, and no test covers these rows of the finding.

## Not covered, and why

- A header that ends with `\n` in front of the three terminators: `10-auditor.md` ran it and it holds; the tests with `SpecificationCopyrightTextEndingInLineBreak` pin that the header's own line break replaces the run's.
- A configured header ending in U+0085 or U+2029: only U+2028 is tested; `LineTerminatorBehindTheHeaderIsNotReported` pins the analyzer for all six terminators.
- LF and CRLF behind the run: pinned by `TextBehindTheHeaderOnItsLastLineIsReportedAndReplaced`.
- CRLF for the delimited-header test: its only line break is the tested terminator.
- Fix All: unchanged, see `04-test-implementer.md`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8402"
scripts/test.sh --project architecture
```

Architecture tests: 368 passed.

## Follow-up candidates

_None._
