Role: test implementer
Commit: 3c34feb9
Verdict: tests written

Test files, both under `tests/Reihitsu.Analyzer.Test/`: `Analyzer/RH0001ConfigurationFileMustBeValidAnalyzerTests.cs` (RH0001) and `Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests.cs` (RH8402). The focused run on the unchanged production code: 491 tests, 455 passed, 36 failed, and all 36 are new.

## Tests

"Expected now" is the result on the unchanged code; every test must pass after the change. A number in brackets counts data rows.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH0001 `HeaderLineOfAPlaceholderValueWithoutLineCommentIsReported` (7) | RH0001-006 | `VerifyConfiguration` | 7 fail: 0 diagnostics instead of 1 |
| RH0001 `HeaderThatIsACommentOnceItsPlaceholderIsFilledInIsValid` (8) | RH0001-006 | `VerifyConfiguration` | 3 fail (`{company}` with `// A` and with `// {fileName}`; `/* {company}`): 1 diagnostic instead of 0; 5 pass |
| RH0001 `DelimitedHeaderWithAPlaceholderValueThatEndsItsCommentIsReported` (2) | RH0001-006 | `VerifyConfiguration` | 2 fail: 0 instead of 1 |
| RH0001 `PlaceholderValueWithoutCommentAsTheHeaderIsReported` (2) | RH0001-006 | `VerifyConfiguration` | pass |
| RH0001 `DelimitedHeaderHoldingMoreThanCommentsIsReported` (11) | RH0001-006 | `VerifyConfiguration` | 11 fail: 0 instead of 1 |
| RH0001 `DelimitedHeaderHoldingOnlyCommentsIsValid` (10) | RH0001-006 | `VerifyConfiguration` | pass |
| RH0001 `HeaderOfCommentsInNeitherFormIsReported` (4) | RH0001-006 | `VerifyConfiguration` | pass |
| RH0001 `HeaderOfLineCommentsBehindWhiteSpaceIsValid` (4) | RH0001-006 | `VerifyConfiguration` | pass |
| RH0001 `HeaderBehindAByteOrderMarkIsReported` | RH0001-006 | `VerifyConfiguration` | pass |
| RH0001 `PlaceholderValueInFrontOfTheCopyrightTextIsFilledIn` | RH0001-006 | `VerifyConfiguration` | fail: 0 instead of 1 |
| RH0001 `PlaceholderInsideAPlaceholderValueIsFilledInInTheOrderOfTheSettings` | RH0001-006 | `VerifyConfiguration` | fail: 0 instead of 1 |
| RH0001 `PlaceholderWithoutAStringSettingIsNoCommentHeader` | RH0001-006 | `VerifyConfiguration` | pass |
| RH8402 `FixIsWithheldForAFileNameThatEndsALineCommentOfTheHeader` (5) | RH8402-005 | `VerifyFixIsWithheldForFileName` | 5 fail: 1 registered code action instead of 0 |
| RH8402 `FixIsWithheldForAFileNameThatGivesTheHeaderAnEmptyLine` | RH8402-005 | same | fail: 1 instead of 0 |
| RH8402 `FixIsWithheldForAFileNameInsideAPlaceholderValue` | RH8402-005 | same | fail: 1 instead of 0 |
| RH8402 `FixIsWithheldForAFileNameThatBreaksTheHeaderInFrontOfAnOldHeader` | RH8402-005 | same | fail: 1 instead of 0 |
| RH8402 `FixIsWithheldForAFileNameThatBreaksTheHeaderBehindTheShebangLine` | RH8402-005, RH8402-008 | same | fail: 1 instead of 0 |
| RH8402 `FixWritesADelimitedHeaderForAFileNameWithALineTerminator` | RH8402-005 | `VerifySpecificationFileFix`, LF and CRLF | pass |
| RH8402 `FixWritesTheHeaderForAFileNameWithBraces` | RH8402-002, RH8402-005 | `VerifySpecificationFileFix`, LF and CRLF | pass |
| RH8402 `FixWritesAHeaderThatIsACommentOnlyOnceItsPlaceholderIsFilledIn` (2) | RH8402-002, RH8402-005 | `VerifySpecificationFileFix`, LF and CRLF | 2 fail: no RH8402 diagnostic |

`VerifyFixIsWithheldForFileName` is new. For LF and for CRLF it checks that the provider registers no code action for the file, and then, with the existing `VerifyFixIsWithheld`, that Fix All corrects a second file and leaves the first one as written and reported. The existing helpers of the class gained optional parameters for the file path and the value of `{company}`; no existing assertion changed.

The nine withheld-fix rows stop at the first check today, so their Fix All part was not seen failing. That the helper can pass was checked in a throwaway worktree, since removed, whose provider registered nothing for a path with a line terminator: 9 of 9 passed. No expected value comes from it.

## Not covered, and why

- Existing tests that assert a changed output: none. `rg "copyrightText"` over `tests/` and the configured headers of both classes show no header that changes its answer. The only rejected ones stay rejected.
- Written directly, a `//` header with a line without `//` behind each line terminator, and its valid counterpart: pinned by `HeaderLineWithoutCommentBehindALineTerminatorIsReported` and `HeaderLineWithCommentBehindALineTerminatorIsValid`. A header without any comment: `CopyrightTextMustBeCommentHeader`.
- `{fileName}` left as written inside a valid header: `ValidCopyrightConfiguration`.
- RH8402 reports no file while the configuration has a problem: `ConfigurationWithProblem`. `reihitsu-format` stops on a problem of the same loader: `FormatCommandHandlerConfigurationCheckTests` (CLI-027). Neither reads which problem it is.
- `{fileName}` with an ordinary name: `SpecificationHeaderWithPlaceholders` and the other tests of the specification header.
- FC-001, FC-003, FC-009, FC-015, FC-016, and FC-017 are covered by the rows above; both surfaces have cases that only the filled-in header decides. FC-046: the header is read once per configuration or file, no walk over nodes is added. The formatter, trivia, rename, and unsupported-shape classes cannot reach the change: no code is formatted, and no token is removed or moved. No matrix of *Matrices for every change* applies.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH0001ConfigurationFile|FullyQualifiedName~RH8402FileMust"`
- `scripts/test.sh --project architecture`: 368 passed.

Two lines of the timing log are runs of the throwaway worktree: 19:14:09Z and 19:15:57Z, 9 tests each.

## Follow-up candidates

_None._
