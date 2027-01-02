Role: test implementer
Commit: c826bd2
Verdict: tests written

The test projects do not compile on this branch until `RH5126FirstAttributeArgumentShouldBeOnSameLineAnalyzer`, `RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer`, and their two `CodeFixProvider` types exist under the names of the specs' *Code owners* rows; the two architecture checks that load the test assemblies wait for the same.

How the tests were checked: expected values come from the spec examples and requirements. In a separate worktree, now deleted, the tests ran against two states:

- Analyzers that report nothing: 255 of 304 cases fail, each on the number of diagnostics (`expected "N" actual "0"`). The 49 that pass are the not-reported cases, the two "formatter keeps" tests, and the two "provides a Fix All provider" tests.
- A throwaway prototype of both rules: 304 of 304 pass, the cost tests named below pass, and `--project architecture` passes (375). No expectation that a requirement states had to change. Two expectations of mine were wrong, both about the formatter's layout of a `for` header around the list, which neither rule touches.

## Tests

Every fix test and every no-fix test runs under LF and CRLF. "Fails" in the last column means: with analyzers that report nothing.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| formatter RH5126 `VerifyFormatterMovesTheFirstArgument` | RH5126-001, FMT-BREAK-012, SHARED-DIAG-010 | `VerifyFormatter` | fails |
| formatter RH5126 `VerifyFormatterKeepsListsTheRuleDoesNotReport` | RH5126-001, RH5126-002, SHARED-DIAG-010 | `VerifyFormatter` | passes |
| formatter RH5127 `VerifyFormatterSeparatesTheArguments` | RH5127-001, FMT-BREAK-012, SHARED-DIAG-010 | `VerifyFormatter` | fails |
| formatter RH5127 `VerifyFormatterKeepsListsTheRuleDoesNotReport` | RH5127-001, RH5127-002, SHARED-DIAG-010 | `VerifyFormatter` | passes |
| RH5126 `FirstArgumentBelowTheOpeningParenthesisIsReported` | RH5126-001, RH5126-003 | `Verify` | fails |
| RH5126 `FirstArgumentIsReportedOnEveryTarget` | RH5126-001 | `Verify` | fails |
| RH5126 `WholeFirstArgumentIsReported` | RH5126-001, RH5126-003 | `Verify` | fails |
| RH5126 `LineBreakInsideTheFirstArgumentIsNotReported` | RH5126-001 | `Verify` | passes |
| RH5126 `FirstElementOfOtherListsIsNotReported` | RH5126-001 | `Verify` | passes |
| RH5126 `CommentOrDirectiveBehindTheOpeningParenthesisPreventsTheReport` | RH5126-002 | `Verify` | passes |
| RH5126 `EveryKindOfTriviaBehindTheOpeningParenthesisPreventsTheReport` | RH5126-002 | `VerifyInEveryDocumentationMode` | passes |
| RH5126 `FirstArgumentInsideAConditionalGroupIsNotReported` | RH5126-002 | `Verify` | passes |
| RH5126 `FixLaysOutTheArgumentList` | RH5126-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RH5126 `FixMovesAnArgumentThatSpansLinesAsOnePiece` | RH5126-004, FMT-PIPE-035 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RH5126 `FixKeepsThePlaceOfTheOpeningParenthesis` | RH5126-004 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5126 `FixPutsAListInAForHeaderOnOneLine` | RH5126-004, FMT-BREAK-099 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5126 `FixLaysOutAListInAForHeaderATupleAndAnInterpolation` | RH5126-004, FMT-BREAK-099, FMT-BREAK-100 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RH5126 `FixFormatsAnArgumentThatWouldLandLeftOfItsLine` | RH5126-004, FMT-PIPE-035 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RH5126 `FixKeepsTheValueOfStringLiterals` | RH5126-004, FMT-PIPE-035 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RH5126 `FixRemovesTheBlankLinesInFrontOfTheFirstArgument` | RH5126-004 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5126 `FixKeepsTheCodeAroundTheList` | RH5126-004, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5126 `AttributeBehindTheListKeepsTheColumnsOfItsLaterLines` | RH5126-004, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5126 `FixAllCorrectsTwoAttributesOfOneAttributeList` | RH5126-004, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RH5126 `FixLeavesNothingForTheOtherArgumentListRules` | RH5126-004, RH5127-004, SHARED-FIX-004 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5126 `CommentOrDirectiveBetweenTheArgumentsWithholdsTheFix` | RH5126-005, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| RH5126 `EveryKindOfTriviaInEveryGapOfTheListWithholdsTheFix` | RH5126-005 | `VerifyNoCodeFixIsOffered` | fails |
| RH5126 `CommentOrDirectiveInsideAnArgumentKeepsTheFix` | RH5126-005, FMT-PIPE-035 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RH5126 `EveryKindOfTriviaBetweenTheElementsOfAnArgumentKeepsTheFix` | RH5126-005, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5126 `CommentOnALineTheFixJoinsWithholdsTheFix` | RH5126-005, SHARED-FIX-010, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| RH5126 `CommentBehindAListWhoseLastLineTheFixKeepsDoesNotWithholdTheFix` | RH5126-005, SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5126 `FixAllKeepsTheListsWhoseFixIsWithheld` | RH5126-004, RH5126-005, SHARED-FIX-002 | `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` | fails |
| RH5126 `FileWithASyntaxErrorIsNotReported` | RH5126-006, SHARED-JOIN-002 | `Verify` | fails |
| RH5126 `FixAllCorrectsEveryDiagnostic` (scenario) | SHARED-FIX-001, SHARED-FIX-002 (tags of the base class) | `BatchCodeFixTestsBase` | fails |
| RH5127 `ArgumentsThatShareALineInAMultiLineListAreReported` | RH5127-001, RH5127-003 | `Verify` | fails |
| RH5127 `ListOnOneLineOrWithOneArgumentPerLineIsNotReported` | RH5127-001 | `Verify` | passes |
| RH5127 `ListIsReportedOnEveryTarget` | RH5127-001 | `Verify` | fails |
| RH5127 `ListWithALineBreakOnEitherSideOfEachCommaIsNotReported` | RH5127-001 | `Verify` | passes |
| RH5127 `OtherListsAreNotReported` | RH5127-001 | `Verify` | passes |
| RH5127 `SharedLineAtEveryPositionIsReportedAndFixed` | RH5127-001, RH5127-004 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5127 `CommentInTheListDoesNotKeepItFromBeingJudgedByItsLines` | RH5127-002, SHARED-COMMENT-012 | `Verify` | passes |
| RH5127 `ListWithACommentOrADirectiveIsReportedWithoutFix` | RH5127-002, RH5127-005 | `VerifyNoCodeFixIsOffered` | fails |
| RH5127 `ConditionalDirectiveIsJudgedInTheBuildBeingAnalyzed` | RH5127-002, RH5127-005, SHARED-DIAG-008 | `VerifyNoCodeFixIsOffered` | fails |
| RH5127 `LineBreakInACommentDoesNotCountInEveryDocumentationMode` | RH5127-001, RH5127-002, SHARED-BLANK-008, SHARED-COMMENT-012 | `VerifyInEveryDocumentationMode` | passes |
| RH5127 `SharedLineNextToACommentIsReportedWithoutFixInEveryDocumentationMode` | RH5127-001, RH5127-002, RH5127-005, SHARED-BLANK-008, SHARED-COMMENT-012 | `VerifyNoCodeFixIsOfferedInEveryDocumentationMode` | fails |
| RH5127 `DocumentationCommentInsideAnArgumentEndsALineInEveryDocumentationMode` | RH5127-001, RH5127-002, SHARED-BLANK-008 | `VerifyInEveryDocumentationMode` | fails |
| RH5127 `FixLaysOutTheArgumentList` | RH5127-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RH5127 `FixMovesAnArgumentThatSpansLinesAsOnePiece` | RH5127-004, FMT-PIPE-035 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RH5127 `FixFormatsAnArgumentThatWouldLandLeftOfItsLine` | RH5127-004, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5127 `FixPutsAListOnOneLineWhenFormattingJoinsItsLineBreaks` | RH5127-004, FMT-PIPE-035 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RH5127 `FixPutsAListInATupleOnOneLine` | RH5127-004, FMT-BREAK-100 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5127 `ArgumentWhoseLineBreakFormattingJoinsLeavesTheListOnOneLine` | RH5127-001, RH5127-004, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5127 `ArgumentThatKeepsItsLineBreakPutsEachArgumentOnItsOwnLine` | RH5127-001, RH5127-004, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5127 `FixMovesARawStringThatIsNotTheFirstArgument` | RH5127-004, FMT-PIPE-035 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RH5127 `FixKeepsThePlaceOfTheOpeningParenthesis` | RH5127-004 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5127 `FixLaysOutAListInAForHeaderATupleAndAnInterpolation` | RH5127-004, FMT-BREAK-099, FMT-BREAK-100 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RH5127 `FixKeepsTheCodeAroundTheList` | RH5127-004, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5127 `AttributeBehindTheListKeepsTheColumnsOfItsLaterLines` | RH5127-004, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5127 `FixAllCorrectsTwoAttributesOfOneAttributeList` | RH5127-004, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RH5127 `FixLeavesNothingForTheOtherArgumentListRules` | RH5126-004, RH5127-004, SHARED-FIX-004 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5127 `CommentOrDirectiveBetweenTheArgumentsWithholdsTheFix` | RH5127-005, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| RH5127 `EveryKindOfTriviaInEveryGapOfTheListWithholdsTheFix` | RH5127-002, RH5127-005 | `VerifyNoCodeFixIsOffered` | fails |
| RH5127 `CommentOrDirectiveInsideAnArgumentKeepsTheFix` | RH5127-005, FMT-PIPE-035 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| RH5127 `EveryKindOfTriviaBetweenTheElementsOfAnArgumentKeepsTheFix` | RH5127-005, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5127 `CommentOnALineTheFixKeepsDoesNotWithholdTheFix` | RH5127-005, SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5127 `CommentOnALineTheFixChangesWithholdsTheFix` | RH5127-005, SHARED-FIX-010, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| RH5127 `CommentBehindAListWhoseLastLineTheFixKeepsDoesNotWithholdTheFix` | RH5127-005, SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5127 `CommentBehindAListWhoseLastLineTheFixSplitsWithholdsTheFix` | RH5127-005, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | fails |
| RH5127 `FixAllKeepsTheListsWhoseFixIsWithheld` | RH5127-004, RH5127-005, SHARED-FIX-002 | `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` | fails |
| RH5127 `FileWithASyntaxErrorIsNotReported` | RH5127-006, SHARED-JOIN-002 | `Verify` | fails |
| RH5127 `FixAllCorrectsEveryDiagnostic` (scenario) | SHARED-FIX-001, SHARED-FIX-002 (tags of the base class) | `BatchCodeFixTestsBase` | fails |
| `WrappedListAnalysisCostTests.ManyAttributesWithTheirFirstArgumentBelowTheParenthesisAreAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | fails |
| `WrappedListAnalysisCostTests.AnAttributeArgumentListWithManyArgumentsOnOneLineIsAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | fails |
| `WrappedListAnalysisCostTests.AnAttributeArgumentListWithManyArgumentsOnTheirOwnLinesIsAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | passes |
| `WrappedListAnalysisCostTests.AnAttributeArgumentWithADeepNestingIsAnalyzedInLinearTime` | FC-046 | `AnalysisCostVerifier` | fails |
| `AttributeArgumentListLayoutCodeFixCostTests.ApplyingTheRH5126FixGrowsLinearlyWithTheNumberOfArguments` | FC-046 | `LinearCostVerifier` | does not compile without the provider |
| `AttributeArgumentListLayoutCodeFixCostTests.ApplyingTheRH5127FixGrowsLinearlyWithTheNumberOfArguments` | FC-046 | `LinearCostVerifier` | does not compile without the provider |

`AttributeArgumentListSources` holds the attribute declaration, the single-list source, and the 14 kinds of trivia that `InsertIntoGaps` writes into each gap; `EveryKindOfTriviaInEveryGapOfTheListWithholdsTheFix` therefore has 56 cases for RH5126 and 70 for RH5127. `CostTestCategoryTests` lists the new cost class. No existing test asserts an output this change alters: `rg` for both IDs in the test projects found none before this commit, and no formatter output changes.

Observed while checking: the analysis cost tests of RH5127 catch a list walk that is quadratic in the number of arguments (ratio 62 against the bound of 20).

## Scenarios (bug fix)

_N/A._

## Not covered, and why

- **Attribute argument lists nested in each other** (`03-skeptic.md`, *Cost*): no such list parses without a syntax error. Inside an attribute's arguments the parser reads `[` as a collection expression, on a lambda, a lambda's parameter, a local function, and a local function's parameter alike (`scripts/compile-fixture.sh`: CS1003, CS1525, CS1002), so RH5126-006 and RH5127-006 keep both rules silent. The deep end is covered by an argument with arrays nested in each other.
- **Title, message, rule page, README row, and resources** (output question 5): pinned by `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, and `CodeFixResourcesTests`.
- **RH5101, RH5102, RH5118, RH5124, RH5125 stay as they are**: pinned by their own test classes. That their shapes are clean after either new fix is covered for RH5118, RH5124, and RH5125.
- **Formatting every argument shape in full** (FMT-PIPE-035, FMT-BREAK-012, FMT-BREAK-013): pinned by the formatter's tests. The exact column at which an argument stops keeping its code is that entry point's; one input on each side is covered per rule.
- **Tabs, lone carriage returns, mixed line endings**: the fix delegates to the entry point that owns them; the rules decide no column.
- **FC-018, FC-023 to FC-025, FC-029, FC-036, FC-045**: no rename, identifier, member kind, key/value pair, or type is read. **FC-038 to FC-043**: no shape is declared unsupported. **FC-010 to FC-012, FC-028**: no formatter phase or entry point changes; the parity tests run a second pass. **FC-014**: FMT-BREAK-012 and FMT-BREAK-013 own the layout.
- *Documentation-comment ownership*, *Converted type and declared type*, *Tokens that touch once elastic trivia is removed*, *Both sides of a removed token*, *What stands in front of an anchor token*, *A directive in the span an ordering fix moves*: the change meets none of their conditions.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5126|FullyQualifiedName~RH5127"
scripts/test.sh --project cost --filter "FullyQualifiedName~WrappedListAnalysisCostTests|FullyQualifiedName~AttributeArgumentListLayoutCodeFixCostTests"
scripts/test.sh --project architecture
```

The runs above were made in the separate worktree without the timing variables, so `timing.log` holds no run of this stage.

## Follow-up candidates

_None._
