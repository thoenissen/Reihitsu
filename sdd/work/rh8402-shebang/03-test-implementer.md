Role: test implementer
Commit: 3f282da (production code as on `main`)
Verdict: tests written

Every new test is in `tests/Reihitsu.Analyzer.Test/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests.cs`. 31 new test cases: 28 fail on the unchanged code, 3 pass. The 154 cases that existed before pass. Source, exact fixed text, no compile error in both, and no second report are checked by `Verify`; "LF, CRLF" marks tests that run both.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixWritesHeaderBehindTheShebangLine` (9 rows; LF, CRLF): code; white space at the end of the `#!` line; blank line, then code; blank line, then header; old header; old header, then blank line; header with a further character; comment, then `#:property`; `#:property`, then header | RH8402-008; FC-003, FC-004 | `Verify` | red |
| `FixWithHeaderEndingInLineBreakWritesOneLineBreakBehindTheHeaderBehindTheShebangLine` (3 rows; LF, CRLF) | RH8402-008 | `Verify` | red |
| `HeaderBehindTheShebangLineIsNotReported` (2 rows; LF, CRLF) | RH8402-008 | `Verify`, analyzer only | red |
| `FixIsWithheldForAnOldHeaderOnTheLineOfTheCodeBehindTheShebangLine` (LF, CRLF) | RH8402-008, SHARED-FIX-017; FC-005 | `Verify` | red |
| `FixKeepsTheLineBreakOfTheShebangLineInAFileWithMixedLineEndings` (3 rows: LF in CRLF, CRLF in LF, tie) | RH8402-008; FC-007 | `Verify` | red |
| `FixWritesHeaderBehindTheLineTerminatorOfTheShebangLine` (4 rows; other breaks LF, CRLF) | RH8402-008 | `Verify` | red |
| `FixPutsALineBreakBehindAShebangLineThatEndsTheFile` (2 rows: header without and with a line break at its end) | RH8402-008 | `Verify` | red |
| `FixWritesHeaderAtTheEndOfAFileThatHoldsOnlyAShebangLine` (LF, CRLF) | RH8402-008 | `Verify` | red |
| `DocumentationCommentBehindOldHeaderBehindTheShebangLineIsKept` (`Parse`, `None`) | RH8402-008 | `Verify` | red |
| `FixWritesHeaderBehindTheShebangLineInAProjectThatIsNoFileBasedProgram` | RH8402-008 | `Verify`, compiler errors ignored | red |
| `FixInsertsHeaderInFrontOfAShebangLineThatDoesNotStartTheFile` (blank line, white space) | RH8402-008; FC-002 | `Verify`, compiler errors ignored | green |
| `FixInsertsHeaderInFrontOfAFileBasedProgramDirective` (LF, CRLF) | RH8402-008; FC-002 | `Verify` | green |

- Each red fix test fails because the fix writes the header in front of `#!`; the two red analyzer rows fail because RH8402 is reported. No failure is a compile error.
- The verifier compares the fix before it analyzes the fixed text, so a red test does not reach the expected text. In a temporary run (not committed), every expected text that starts with `#!` was analyzed alone: the only diagnostic was today's RH8402, so the expected texts compile.
- Files with top-level statements are compiled as a console application with the feature `FileBasedProgram`; files without a statement as a library with that feature.
- No existing assertion changed: no existing test has an input with `#!`. `VerifySpecificationFileFix` and `VerifyFixIsWithheld` only gained optional parameters.

## Scenarios (bug fix)

_None: behavior change._

## Not covered, and why

- Header in front of `#!` is not reported: checked as the fixed state of `FixInsertsHeaderInFrontOfAShebangLineThatDoesNotStartTheFile`.
- `#pragma` as the first line of the file: pinned by `FixInsertsHeaderInFrontOfDirective`.
- `#pragma`, `#if`, and `/* */` behind `#!`: one test per kind of arm is enough. `ScanLeadingTrivia` in the fix is the only code that reads the trivia: every trivia that is no white space, line break, or ordinary comment reaches its one final `break`, and `//` and `/* */` share one condition.
- Fix All over several files: unchanged `BatchFixer`, pinned by `GetFixAllScenario`; two files with top-level statements do not compile together. Fix All on one `#!` file runs in every fix test.
- Diagnostic location and message: checked by every fix test at (1,1).
- Formatter and CLI: the fix calls no formatter entry point, so the formatter classes FC-010 to FC-014, FC-028, FC-029, and FC-038 to FC-043 cannot apply. FC-006, FC-018, and FC-022 to FC-027 do not apply: no token or node is rewritten or renamed. FC-046: the change has no loop over the input that a test could bound.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8402"
scripts/test.sh --project architecture
```

Architecture: 368 passed, `EveryRequirementOfAnEnforcedSpecIsCovered` included.

## Follow-up candidates

_None._
