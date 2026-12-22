Role: test implementer
Commit: 0776620 (production code as on `main` at 1787428)
Verdict: #960: tests written; #1579: tests written

Abbreviations: DLE = `Formatter.Test/Regression/Cleanup/DirectiveLineEndWhitespaceTests`, NODE = `Formatter.Test/Unit/ReihitsuFormatterNodeDirectiveLineEndTests`, COST = `Formatter.Test/Unit/Cleanup/CleanupPhaseDirectiveLineEndCostTests`, 5404 = `Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests`. Every test runs under LF and CRLF unless the table says otherwise; `AssertRuleResult` also checks the second pass and the stability of every phase alone.

"Fails" means: on the whitespace at the end of directive lines and on nothing else. I compared expected and observed text of the logged failures for that. A data-row test stops at its first mismatch, so its later whitespace variants (tab, mix) and CRLF have not been observed yet.

## thoenissen/Reihitsu#960

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| DLE `WhitespaceBehindDirectivesAndTheirMessageIsRemoved` (spec example 1, both issues) | FMT-CLEAN-011 | `AssertRuleResult` | fails |
| DLE `WhitespaceAtTheEndOfACommentIsRemovedOnADirectiveLineOnly` (spec example 2) | FMT-CLEAN-004, FMT-CLEAN-011 | `AssertRuleResult` | fails |
| DLE `WhitespaceInsideTheTextOfADirectivesTokenStaysAndTheMessageBehindAShebangLosesIt` (spec example 4) | FMT-CLEAN-011 | `AssertRuleResult` | fails |
| DLE `WhitespaceInsideAStringThatIsNotClosedStays` (3 rows) | FMT-CLEAN-011 | `AssertRuleResult` | passes |
| DLE `WhitespaceAtTheEndOfEveryActiveDirectiveIsRemoved` (21 rows, each with spaces, a tab, and both) | FMT-CLEAN-011 | `AssertRuleResult` | fails |
| DLE `WhitespaceBehindEveryDirectiveOfNestedConditionalGroupsIsRemoved` | FMT-CLEAN-004, FMT-CLEAN-011; FC-027 | `AssertRuleResult` | fails |
| DLE `EveryWhitespaceCharacterAtTheEndOfADirectiveLineIsRemoved` (6 rows, each behind a token, a message, a comment, and skipped text) | FMT-CLEAN-011 | `AssertRuleResult` | fails |
| DLE `WhitespaceBehindADirectiveThatEndsTheFileWithoutALineBreakIsRemoved` (4 rows) | FMT-CLEAN-011 | `AssertRuleResult` | fails |
| DLE `DirectiveThatEndsTheFileLosesItsWhitespaceAndKeepsItsLineBreak` | FMT-CLEAN-007, FMT-CLEAN-011 | `AssertRuleResult` | fails |
| DLE `FileOfDirectivesOnlyLosesTheWhitespaceBehindEachDirective` | FMT-CLEAN-007, FMT-CLEAN-011 | `AssertRuleResult` | fails |
| DLE `BlankLinesBehindTheLastDirectiveOfAFileOfDirectivesOnlyAreRemoved` | FMT-CLEAN-007 | `AssertRuleResult` | passes |
| DLE `LinesThatOnlyLookLikeDirectivesKeepTheirWhitespace` | FMT-CLEAN-004, FMT-CLEAN-011 | `AssertRuleResult` | passes |
| DLE `EveryPhaseInFrontOfTheCleanupPhaseKeepsTheWhitespace` | FMT-CLEAN-011, FMT-TAB-002 | `ObservedPipeline` | fails, for the output of `CleanupPhase` only |
| `EndOfFileWhitespaceTests.WhitespaceBehindAnEndIfThatEndsTheFileIsRemoved` (was `...IsKept`, asserted the old output) | FMT-CLEAN-004, FMT-CLEAN-011 | `AssertRuleResult` | fails |
| NODE `FormatNodeInDocumentAsyncCleansTheDirectiveLinesInsideTheTargetOnly`, `FormatNodeInDocumentWithContextAsyncCleansTheDirectiveLinesInsideTheTargetOnly` | FMT-CLEAN-011, FMT-PIPE-018, FMT-PIPE-028; FC-028 | entry point, two passes | fail |
| NODE `FormatNodeCleansTheDirectiveLinesInsideTheTarget` | FMT-CLEAN-011, FMT-PIPE-028; FC-028 | entry point, two passes | fails |
| NODE `FormatDocumentAsyncCleansEveryDirectiveLine` | FMT-CLEAN-011 | entry point, two passes | fails |
| COST `ManyDirectivesInFrontOfOneTokenAreCleanedWithinBudget`, `ManyDirectivesInFrontOfAMemberEachAreCleanedWithinBudget` (20,000 directives, 5 s for the phase alone; LF only) | FMT-CLEAN-011; FC-046 | `CleanupPhase.Execute` | fail on the output, before the time is asserted |
| 5404 `FixRemovesTheWhitespaceAtTheEndOfPragmaLinesAboveMembersAndKeepsItOnARegionLine` (spec example) | FMT-CLEAN-011, FMT-PIPE-028, FMT-PIPE-037, SHARED-FIX-003 | `VerifyCodeFixWithEndOfLine` | fails |
| 5404 `FixRemovesTheWhitespaceAtTheEndOfDirectiveLinesAboveMembersAndKeepsItAroundTheDeclaration` | FMT-CLEAN-011, FMT-PIPE-018, FMT-PIPE-037 | `VerifyCodeFixWithEndOfLine` | fails |
| 5404 `FixRemovesTheWhitespaceAtTheEndOfDirectiveLinesInsideAMember` | FMT-CLEAN-011, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | fails |
| `RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests.FixRemovesTheWhitespaceAtTheEndOfTheDirectiveLinesInTheLambdaBody` (change doc example, `NEVER` for `DEBUG`) | FMT-CLEAN-011 | `VerifyCodeFixWithEndOfLine` | fails |
| `RH5602CodeMustNotContainTrailingWhitespaceFormatterTests.VerifyFormatterRemovesWhitespaceAtTheEndOfDirectiveLines` | FMT-CLEAN-011, RH5602-001; FC-013 | `VerifyFormatter` | fails |
| `RH5602CodeMustNotContainTrailingWhitespaceAnalyzerTests.VerifyWhitespaceAtTheEndOfEveryDirectiveLineIsDetectedAndFixed` (spec example) | RH5602-001 | `Verify` | passes |
| The same class, `VerifyWhitespaceAtTheEndOfAnInactiveDirectiveLineIsDetectedAndFixed` (LF only) | RH5602-001 | `Verify` | passes |
| The same class, `VerifyIssueIsDetectedAndFixedForTrailingWhitespaceInPragmaDirective` (existing, tag added) | RH5602-001 | `Verify` | passes |

`CleanupPhaseWholeFileTests.KeepsDisabledTextAndLiteralsWhileCleaningTheCodeAroundThem`: only its summary changed, which said that directives stay as written; its assertion is unchanged and passes.

### Not covered, and why

- **Region lines in a whole document**: pinned by `RegionLineFormTests`; NODE `FormatDocumentAsyncCleansEveryDirectiveLine` holds them once next to the others. A tab behind a region line at node level: `ReihitsuFormatterNodeRegionTests.FormatNodeInDocumentAsyncReplacesTabBehindBareRegionKeywords`.
- **`#:` and `#!` active, active `#error`**: syntax errors, the CLI skips the file.
- **Fix All**: no code fix changes and the results change only through the cleanup phase; `BatchCodeFixTestsBase` covers each provider.
- **Other fixes that format through the same entry points** (RH2001, RH3202, RH5111, RH5408, RH5412 and its siblings): same call sites as RH5404 (with parts) and RH5205 (whole construct).
- **FMT-CLEAN-001, -005, -010, FMT-PIPE-002, -015**: references or permissions only; no value of their own.
- **Gap matrices, FC-004, FC-038 to FC-043**: no token or trivia moves, and no shape is declared unsupported.

## thoenissen/Reihitsu#1579

### Tests

The message text is a row or a line of the tests above: `Message`, `Message that holds slashes`, and `Warning without a message` of the active rows, the message of the character, end-of-file, phase, node-level, and code-fix tests. In addition:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| DLE `WhitespaceBehindSkippedTextAndInactiveDirectivesIsRemovedAndDisabledTextKeepsIt` (spec example 3) | FMT-CLEAN-004, FMT-CLEAN-011 | `AssertRuleResult` | fails |
| DLE `WhitespaceAtTheEndOfEveryInactiveDirectiveIsRemoved` (12 rows, `#error` with and without a message among them) | FMT-CLEAN-011 | `AssertRuleResult` | fails |

### Not covered, and why

The same as for #960.

## Whole run

### Observations

- The compiler reads U+001A and U+FEFF as whitespace between two tokens (`SyntaxFacts.IsWhitespace`), while `char.IsWhiteSpace` does not; both were checked with Roslyn 5.13.0 and are rows of `EveryWhitespaceCharacterAtTheEndOfADirectiveLineIsRemoved`, as the second sentence of FMT-CLEAN-011 requires.
- Existing outputs: I searched the test projects for a directive line with whitespace at its end, written literally, as an escape, or with a marker. Only the `#endif` test above asserted a changed output.
- Focused runs: Formatter 58 failed, 34 passed; Analyzer 9 failed (four fix tests under two line endings, and the parity test), 226 passed. One of those four, `...InsideAMember`, first tripped over unrelated layout as well; I changed its fixture, and it now fails on the whitespace alone.
- `scripts/test.sh --project architecture`: 367 passed.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DirectiveLineEnd|FullyQualifiedName~EndOfFileWhitespaceTests|FullyQualifiedName~CleanupPhaseWholeFileTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5602|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests|FullyQualifiedName~RH5205"
scripts/test.sh --project architecture
```

### Follow-up candidates

_None._
