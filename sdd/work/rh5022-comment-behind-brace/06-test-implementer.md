Role: test implementer
Commit: e9359a1
Verdict: tests written

No prompt or handover carried an intended fix that I used. The expected values come from the spec examples and requirements.

On this commit, 108 test cases fail and wait for the change: 82 of 530 in the focused analyzer run, 26 of 172 in the focused formatter run. Every failure is the specified difference: a missing or surplus RH5022 or RH5031 diagnostic, or exactly the blank line below the brace's line (checked on every failing output that shows a text).

Where a test stops at the missing diagnostic, its expected text was checked separately: for the RH5022 and RH5031 fixes, it is the input with only the blank lines removed or inserted; for the formatter parity tests, today's formatter output differs from it only in blank lines.

## Tests

`A/` is `tests/Reihitsu.Analyzer.Test/Formatting/`, `AF/` is `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/`, `F/` is `tests/Reihitsu.Formatter.Test/Regression/BlankLines/`. Rows are those of `02-skeptic.md` (1 to 20) and `04-skeptic.md` (22 to 38). Every test covers LF and CRLF unless noted.

New class `A/RH5022OpeningBraceMustNotBeFollowedByBlankLineCommentBehindBraceTests`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyBlankLineBelowCommentBehindBraceIsReportedAndDeleted` (18 comments; the reported shape is `// note`; rows 2 to 6, 8) | RH5022-001, RH5022-003, RH5022-004, SHARED-BLANK-010 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyDocumentationModeDoesNotChangeTheReportedLine` (4 comments, `None` and `Parse`, in front of code and of a region; rows 8, 27; LF) | RH5022-001, RH5022-004, SHARED-BLANK-010 | `Verify` | fails |
| `VerifyBlankLineNotDirectlyBelowTheBraceLineIsNotReported` (three modes; rows 7, 9, 10, 12, 24, 27) | RH5022-001, SHARED-BLANK-010 | `Verify` | passes |
| `VerifyBlankLineIsReportedAndDeletedWhateverFollows` (rows 11, 13, 18) | RH5022-001, RH5022-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyBlankLineBetweenCommentBehindBraceAndRegionDirectiveIsReportedAndDeleted` (row 22) | RH5022-001, RH5022-004, SHARED-BLANK-010 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyBlankLineBetweenBraceAndRegionOrEndRegionDirectiveIsReportedAndDeleted` (rows 17, 22) | RH5022-001, RH5022-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `VerifyRunOfBlankLinesBelowCommentBehindBraceIsDeletedInOneApplication` (rows 19, 23) | RH5022-003, RH5022-004, SHARED-FIX-001 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyWhitespaceOnlyLineBelowCommentBehindBraceIsReportedAndDeleted` (row 3) | RH5022-001, RH5022-004 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyBlankLineBelowCommentIsReportedWhateverTheBraceOpens` (8 kinds of brace, Fix All) | RH5022-001, RH5022-004, SHARED-BLANK-010 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `VerifyBraceWithCommentInStringCommentOrDisabledCodeIsNotConsidered` (FC-022; one line ending) | RH5022-002 | `Verify` | passes |
| `GetFixAllScenario` (row 20) | FC-008, no tag | `BatchCodeFixTestsBase` | fails |

In existing classes:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `A/RH5031…AnalyzerTests.VerifyCommentBehindBraceKeepsExemptionAndCommentOnItsOwnLineDoesNot` (replaces `VerifyTrailingBraceCommentRemovesExemptionAndDisabledDirectivesAreNotReported`; rows 25, 26; one line ending) | RH5031-001, SHARED-BLANK-005, SHARED-BLANK-010 | `Verify` | fails |
| `…VerifyDirectivesInSkippedBranchAreNotReported` (second half of the replaced test; one line ending) | RH5031-001, SHARED-BLANK-005, SHARED-BLANK-007 | `Verify` | passes |
| `…VerifyDirectiveDirectlyBelowBraceWithCommentIsNotReported` (7 comments, region and end-region; row 25) | RH5031-001, SHARED-BLANK-005, SHARED-BLANK-010 | `Verify` | fails |
| `…VerifySecondDocumentationLineBelowBraceRemovesExemptionInEveryDocumentationMode` (row 27; one line ending) | RH5031-001, SHARED-BLANK-005, SHARED-BLANK-010 | `Verify` | fails |
| `…VerifyFixInsertsEmptyLineOnlyWhereCodeStandsBehindCommentOnBraceLine` (row 26, Fix All) | RH5031-001, RH5031-003, SHARED-BLANK-005, SHARED-BLANK-010 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `…VerifyFixInsertsEmptyLineAboveDirective` (changed: input is now the RH5031-003 example; row 26; one line ending) | RH5031-003, SHARED-REGION-002 | `Verify` | passes |
| `A/RH8302…AnalyzerTests.VerifyBlankLineBetweenCommentBehindBraceAndRegionDirectiveDoesNotProduceDiagnostics` (one line ending) | RH8302-001, RH8302-002 | `Verify` | passes |
| `A/RH7303…VerifyFixRemovesBlankLineLeftBelowBraceWithCommentThatSpansLines` (7 comments; row 38) | SHARED-FIX-007, SHARED-BLANK-010 | `Verify` | fails |
| `A/RH7303…VerifyFixKeepsBlankLineThatIsNotDirectlyBelowTheBraceLine` (row 38) | SHARED-FIX-007, SHARED-BLANK-010 | `Verify` | passes |
| `A/RH7310…CodeFixRemovesTheBlankLineLeftBelowABraceWithACommentThatSpansLines` (7 comments; row 38) | SHARED-FIX-007, SHARED-BLANK-010 | `VerifyCodeFixWithEndOfLine` | fails |
| `A/RH7310…CodeFixKeepsTheBlankLineBelowACommentOnItsOwnLineBelowTheBrace` (row 38) | SHARED-FIX-007, SHARED-BLANK-010 | `VerifyCodeFixWithEndOfLine` | passes |
| `A/RH5404…AnalyzerTests.VerifyFixLeavesNoBlankLineBetweenCommentBehindBraceAndRegionDirective` (row 37) | SHARED-FIX-007, SHARED-BLANK-005, FMT-BLANK-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `A/RH5404…AnalyzerTests.VerifyFixKeepsLinesBelowCommentBehindBraceOfNestedType` (row 37) | RH5404-003 | `VerifyCodeFixWithEndOfLine` | passes |
| `A/RH5301…AnalyzerTests.VerifyFixRemovesBlankLineBelowOrdinaryCommentThatFollowsDocumentationCommentBehindBrace` (change doc) | SHARED-FIX-007, FMT-BLANK-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `AF/RH5022…FormatterTests.VerifyFormatterRemovesBlankLineBelowOrdinaryCommentThatFollowsDocumentationComment` (5 comments in 5 contexts; row 28) | FMT-BLANK-007, SHARED-BLANK-010 | `VerifyFormatter` | fails |
| `AF/RH5022…FormatterTests.VerifyFormatterRemovesBlankLineBetweenCommentBehindBraceAndRegionDirective` (FMT-BLANK-007 example) | FMT-BLANK-007, SHARED-BLANK-005, SHARED-BLANK-010 | `VerifyFormatter` | fails |
| `AF/RH5024…FormatterTests.VerifyFormatterRemovesOnlyBlankLineInBracesBelowCommentsBehindOpeningBrace` (row 29) | FMT-BLANK-007 | `VerifyFormatter` | fails |
| `AF/RH5031…FormatterTests.VerifyFormatterKeepsRegionDirectlyBelowCommentBehindBrace` (row 31, analyzer side) | FMT-BLANK-013, SHARED-BLANK-005, SHARED-BLANK-010 | `VerifyFormatter` | fails |
| `F/RegionDirectlyAfterOpeningBraceTests.EmptyRegionBelowBraceWithTrailingCommentGetsNoBlankLine` (renamed, new value) | SHARED-BLANK-005 | `AssertRuleResult` | fails |
| `F/BlankLineRegionTests.NoBlankLineInsertedBeforeRegionAfterOpenBraceWithTrailingComment` (renamed, new value, tagged) | SHARED-BLANK-005, SHARED-BLANK-010 | `AssertRuleResult` | fails |

New class `F/CommentBehindOpeningBraceTests`, all with `AssertRuleResult` (LF, CRLF, second pass):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoBlankLineStandsBetweenCommentBehindBraceAndRegionDirective` (6 comments x 0, 1, 2 blank lines; namespace, class, enum, end-region; rows 31, 32) | FMT-BLANK-007, SHARED-BLANK-005, SHARED-BLANK-010 | `AssertRuleResult` | fails |
| `BlankLineBetweenDelimitedDocumentationCommentBehindBraceAndRegionDirectiveIsRemoved` | FMT-BLANK-010, SHARED-BLANK-005, SHARED-BLANK-010 | `AssertRuleResult` | fails |
| `BlankLineBelowOrdinaryCommentBehindDocumentationCommentIsRemoved` | FMT-BLANK-007, SHARED-BLANK-010 | `AssertRuleResult` | fails |
| `NoBlankLineStandsBetweenCommentsBehindBraceAndOwnLineComment` (row 30) | FMT-BLANK-007, SHARED-BLANK-010 | `AssertRuleResult` | the case with a blank line fails, the other passes |
| `OneBlankLineStandsBetweenOwnLineCommentBelowBraceLineAndRegionDirective` (row 33) | SHARED-BLANK-005, SHARED-BLANK-010 | `AssertRuleResult` | passes |
| `BlankLineBelowOwnLineCommentStays` (change doc, unchanged block) | FMT-BLANK-007, SHARED-BLANK-005, SHARED-BLANK-010 | `AssertRuleResult` | passes |
| `RegionDirectiveBelowBraceMovedToItsOwnLineHasNoBlankLine` (row 34) | FMT-BLANK-007, SHARED-BLANK-005 | `AssertRuleResult` | fails |
| `DocumentationCommentMovedToItsOwnLineIsSeparatedFromRegionDirective` (row 35) | FMT-BLANK-010 | `AssertRuleResult` | passes |
| `DocumentationCommentThatStaysBehindBraceIsNotSeparatedFromRegionDirective` (row 36) | FMT-BLANK-010, SHARED-BLANK-005, SHARED-BLANK-010 | `AssertRuleResult` | fails in both cases |

A search of `tests/` for a comment behind `{` followed by a blank line or a region directive found no further test whose expected value changes. `ReihitsuFormatterNodeBlankLineTests` was run and stays green, `KeepsRegionDirectlyBelowCommentedOpeningBraceOfRewrittenFirstMember` included.

## Not covered, and why

- Row 1: pinned by `RH5022…AnalyzerTests.VerifyIssueIsDetectedAndFixed`.
- Rows 14 to 16 and 21: superseded by rows 22 to 27.
- The other code fixes the change doc names for `{ /** a */ // b` (RH3202, RH3208, RH5111, RH5201, RH5205, RH5206, RH5302, RH5404, RH7101): they get the result from the same formatter removal; RH5301 stands for them. This is an argument from the spec author's runs, not a static proof.
- F2 (`a++; /** d */ // b` in front of a blank line and `}`): deferred register. If the change closes it, it still needs a test.
- A direct test of the shared decision in `Reihitsu.Core`: it does not exist yet, so a test of it would not compile. All its callers are tested.
- Cost on the analyzer path (FC-046): no cost test. Whether the change adds a walk is not known before it exists; the auditor decides it on the diff.
- FC-016, FC-023 to FC-025, FC-036, FC-038 to FC-043, FC-045: the change handles one token kind, no identifier, type, rename, or unsupported shape.
- FC-006: the changed fixes and phase edit only blank lines.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5022|FullyQualifiedName~RH5024|FullyQualifiedName~RH5031|FullyQualifiedName~RH5301|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineAnalyzerTests|FullyQualifiedName~RH7303|FullyQualifiedName~RH7310|FullyQualifiedName~RH8302"
scripts/test.sh --project formatter --filter "FullyQualifiedName~CommentBehindOpeningBraceTests|FullyQualifiedName~BlankLineRegionTests|FullyQualifiedName~RegionDirectlyAfterOpeningBraceTests|FullyQualifiedName~ReihitsuFormatterNodeBlankLineTests"
scripts/test.sh --project architecture
```

The architecture tests pass (367 of 367), `EveryRequirementOfAnEnforcedSpecIsCovered` included. After that run, only the RH5301 test's diagnostic markup changed; the RH5301, RH5404, RH7303, and RH7310 classes were run again behind it.

## Follow-up candidates

_None._
