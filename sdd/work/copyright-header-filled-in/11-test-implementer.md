Role: test implementer
Commit: 455fba69
Verdict: tests written

Repair round 1. Test files, both under `tests/Reihitsu.Analyzer.Test/`: `Analyzer/RH0001ConfigurationFileMustBeValidAnalyzerTests.cs` (RH0001) and `Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests.cs` (RH8402). The focused run on the production code of 455fba69: 532 tests, 503 passed, 29 failed. All 29 failures are new or changed rows for RH8402-010 and RH0001-006; no other test of the two classes fails.

`10-spec-author.md` holds a note for the implementer on how `{fileName}` must not be filled in. No test follows from it; the expected value for that input comes from RH8402-010's example.

## Retagged and changed existing tests

- RH8402-005 became RH8402-009 on the six tests `09-spec-author.md` names; `FixIsWithheldForAFileNameInsideAPlaceholderValue` also gained RH8402-010.
- `FixWritesTheHeaderForAFileNameWithBraces` gained RH8402-010.
- RH0001 `PlaceholderInsideAPlaceholderValueIsFilledInInTheOrderOfTheSettings` became `PlaceholderInsideAPlaceholderValueIsFilledInInAnyOrderOfTheSettings`: both orders are now reported (batch 3).

No assertion of any other existing test changed. The body of `VerifySpecificationFileFix` moved to `VerifySpecificationFileFixForConfiguration`, which takes a whole configuration.

## Tests

Every row with settings runs with them in the given and in the reversed order. The RH8402 rows of `VerifyHeaderInAnyOrderOfTheSettings` also run with LF and CRLF; each checks the diagnostic, the text the fix writes, and that the result is not reported. A test stops at its first failing combination, so the later ones of a failing row were not seen.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH0001 `PlaceholderInsideAPlaceholderValueIsFilledInInAnyOrderOfTheSettings` (3) | RH0001-006 | `VerifyConfigurationInAnyOrderOfTheSettings` | 3 fail: 0 diagnostics instead of 1 |
| RH0001 `HeaderThatIsACommentOnceThePlaceholdersInsideItsValuesAreFilledInIsValid` (4) | RH0001-006 | same | 1 fails (`{a}` with `b=// X`): 1 instead of 0; 3 pass |
| RH0001 `ValueThatNoWrittenOutPlaceholderNamesDoesNotCount` (3) | RH0001-006, RH8402-010 | same | 3 fail: 1 instead of 0 |
| RH0001 `PlaceholderWhoseNameHoldsASpaceIsFilledIn` | RH0001-006, RH8402-010 | `VerifyConfiguration` | pass |
| RH8402 `PlaceholderInsideAPlaceholderValueIsFilledIn` (7) | RH8402-002, RH8402-010 | `VerifyHeaderInAnyOrderOfTheSettings` | 6 fail: the header keeps the inner placeholder, such as `// {b}` for `// X`; "Comment inside a value" gives no RH8402 diagnostic. "File name inside a value" passes |
| RH8402 `PlaceholderInsideItsOwnValueOrWithoutASettingStaysAsWritten` (8) | RH8402-010 | same | 5 fail: `// {a} {b}` for `// {a} X`, `// {b}` for `// {a}` (2), `// 1{b}` for `// 12{a}`, `// 12{a} 2{a}` for `// 12{a} 21{b}`. "No setting", "Own value", "Own value behind another value" pass |
| RH8402 `TextThatOnlyBecomesAPlaceholderOnceAnotherOneIsFilledInStaysAsItIs` (7) | RH8402-010 | same | 6 fail: the formed text is filled in, such as `// X` for `// {b}` and `// C.cs` for `// {fileName}`. "Braces around a placeholder, no setting" passes |
| RH8402 `NameOfAPlaceholderHoldsNoBrace` (4) | RH8402-010 | same | 3 fail: `// X` for `// {Y}`, `// Y}`, and `// {{my key}}`. "Setting named my key" passes |
| RH8402 `FileWithTheHeaderOfTheOtherReadingIsReported` (2) | RH8402-010 | `VerifySpecificationFile` | 2 fail: 0 diagnostics instead of 1 |
| RH8402 `PlaceholderInTheNameOfTheFileStaysAsItIs` (3) | RH8402-010 | `VerifySpecificationFileFix`, LF and CRLF | pass |

Rows beyond the examples, each from the requirement's sentences: a chain of three settings, a setting named in a value and in the text, a loop that does not reach the first setting, an empty value inside a name (`{a{b}}`), an opening brace from a value (`{a}c}`), a name with one brace (`a}`), and a file named `{fileName}.cs`.

## Not covered, and why

- Rows of changes 5 to 7: all covered. Third and fourth row of change 6 and the two error rows of change 5 are in RH0001, where the values break the header.
- An error withholding RH8402's report: `ConfigurationWithProblem`.
- White space from a value at the end of a line: `WhitespaceOfAPlaceholderValueAtTheEndOfAHeaderLineIsNotCompared`; a file name that breaks the header through a value: `FixIsWithheldForAFileNameInsideAPlaceholderValue`.
- FC-046: a very long chain of settings, and settings that all name each other, where the header RH8402-010 demands itself grows faster than exponentially with their number. Not tested: nobody writes such a configuration, and no example gives an expected value.
- Existing tests elsewhere: the only other one that configures `copyrightText`, `CodeFixRunCommandConfigurationTests`, has no placeholder inside a value and no nested braces.
- FC-003, FC-015, and FC-016 are covered by the rows above on both surfaces. The formatter, trivia, rename, and unsupported-shape classes cannot reach the change: no code is formatted, and no token is removed or moved. No matrix of *Matrices for every change* applies.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH0001ConfigurationFile|FullyQualifiedName~RH8402FileMust"`
- `scripts/test.sh --project architecture`: 368 passed; RH8402-009 and RH8402-010 now count as covered.

## Follow-up candidates

_None._
