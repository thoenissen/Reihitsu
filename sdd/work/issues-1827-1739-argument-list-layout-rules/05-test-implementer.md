Role: test implementer
Commit: a0936ac
Verdict: #1827: tests written; #1739: tests written

The Analyzer test project does not compile on this commit: the two analyzers and the two code fix providers do not exist. The architecture project references it, so it does not build either. The names are those of *Code owners* in the specs.

## thoenissen/Reihitsu#1827

### Tests

Classes: **A** = `RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzerTests`, **F** = the matching `...FormatterTests`, **CF** = the matching `...CodeFixCostTests`, **W** = `WrappedListAnalysisCostTests`, **J** = `AttributeArgumentListLineStartTests`, **U** = `UnsupportedAttributeArgumentListCommentTests`, **P** = `UnsupportedAttachedPartCommentTests`, **S** = `OpeningBracketSpacingTests`. Code fix tests run under LF and CRLF, formatter tests under both with a second pass.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `SpecExampleParenthesisBelowTheCodeInFrontOfItIsReportedForEveryOwner` | RH5124-001, RH5124-003 | `Verify` | red |
| A `SpecExampleParenthesisOnItsLineAndParenthesesOfOtherConstructsAreNotReported`, `OpeningParenthesisOfEveryOtherConstructIsNotReported` | RH5124-001 | `Verify` | does not compile; guards the other side |
| A `SpecExampleParenthesisInAFileWithASyntaxErrorIsNotReported` | RH5124-001, SHARED-JOIN-002 | `Verify` | red |
| A `SpecExampleCommentOrDirectiveInFrontOfTheParenthesisIsReportedWithoutFix` | RH5124-002, RH5124-006, SHARED-COMMENT-012 | `VerifyNoCodeFixIsOffered` | red |
| A `ConditionalDirectiveInTheGapIsJudgedInTheBuildThatDefinesTheSymbol` | RH5124-002, RH5124-006, SHARED-DIAG-008 | `VerifyNoCodeFixIsOffered` | red |
| A `EveryKindOfTriviaInFrontOfTheParenthesisIsReportedWithoutFix` (15 rows), `DocumentationCommentInFrontOfTheParenthesisIsReportedWithoutFixInEveryDocumentationMode` (6 rows, 3 modes); each for a call and an attribute | RH5124-002, RH5124-006; *Trivia in a gap* | `VerifyNoCodeFixIsOffered` | red |
| A `ParenthesisThatNoLineBreakOutsideACommentSeparatesFromItsNameIsNotReported` (10 rows) | RH5124-001, RH5124-002, SHARED-COMMENT-012; FC-003 | `VerifyInEveryDocumentationMode` | does not compile; other side |
| A `SpecExampleTwoArgumentListsOfOneExpressionAreReportedAndJoined` | RH5124-003, RH5124-004 | fix, Fix All | red |
| A `SpecExampleFixLaysOutTheArgumentList`, `SpecExampleFixLaysOutAnAttributeAnInitializerAndABaseType`, `SpecExampleListInsideAChainItIsNotAnAttachedPartOfIsLaidOutAlone`, `FixLaysOutTheListOfEveryOwner`, `FixJoinsAListInEveryKindOfParent`, `FixKeepsTheValueOfStringLiterals`, `ObjectCreationThatIsNotTheRootOfAChainIsLaidOutAlone` | RH5124-004; FC-016, FC-022, FC-027 | fix, Fix All | red |
| A `FixJoinsTheListOfTheAttributeOfEveryOwner`, `FixJoinsTheListOfAnAttributeWithAGenericOrQualifiedName` | RH5124-001, RH5124-004; FC-027 | fix, Fix All | red |
| A `SpecExampleArgumentThatSpansLinesMovesOrIsFormatted`, `ArgumentKeepsItsCodeWhenItsBraceLandsInTheColumnOfTheStatement`, `ArgumentIsFormattedWhenItsBraceLandsLeftOfTheStatement` | RH5124-004, FMT-PIPE-035; FC-003 | fix | red |
| A `SpecExampleListInAForHeaderAndATupleStandsOnOneLine` | RH5124-004, FMT-BREAK-099, FMT-BREAK-100 | fix | red |
| A `FixKeepsTheCodeAroundTheList`, `FixOfANestedListLeavesTheOuterListAsWritten` | RH5124-004, SHARED-FIX-006; FC-030 | fix | red |
| A `FixOfTheOuterListAlsoJoinsANestedList` | RH5124-003, RH5124-004, FMT-PIPE-035; FC-008 | fix, one application for two diagnostics | red |
| A `SpecExampleFixLaysOutTheChain`, `SpecExampleFixLaysOutTheChainBehindAnObjectCreation`, `OneApplicationCorrectsEveryListOfAChain` | RH5124-005; FC-008 | fix, Fix All | red |
| A `FixLaysOutAChainWithOtherLinksAndAttachedPartsInEveryPlace` | RH5124-005, FMT-BREAK-099 | fix, Fix All | red |
| A `SpecExampleCommentOrDirectiveBetweenTheArgumentsWithholdsTheFix`, `CommentOrDirectiveInEveryGapOfTheListWithholdsTheFix` (10 rows, call and attribute) | RH5124-007 | `VerifyNoCodeFixIsOffered` | red |
| A `SpecExampleCommentInsideAnArgumentAndInAChainKeepsTheFix` | RH5124-007 | fix | red |
| A `SpecExampleCommentOnALineTheFixChangesWithholdsTheFix`, `CommentOnALineTheFixOfAChainChangesWithholdsTheFix` | RH5124-007, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | red |
| A `CodeTheFormatterRefusesWithholdsTheFix` | RH5124-007, SHARED-FIX-010; FC-043 | `VerifyNoCodeFixIsOffered` | red |
| A `FixLeavesNothingForTheOtherArgumentListRules` | RH5124-004, SHARED-FIX-004; FC-007 | fix, then RH5101, RH5102, RH5118, RH5125, RH5203 | red |
| A `FixAllKeepsTheListsWhoseFixIsWithheld` | RH5124-004, RH5124-006, SHARED-FIX-002 | Fix All with withheld rest | red |
| A `GetFixAllScenario` | – | `BatchCodeFixTestsBase` | red |
| F `VerifyFormatterJoinsTheOpeningParenthesis` | RH5124-001, FMT-BREAK-039, FMT-BREAK-107, SHARED-DIAG-010; FC-013, FC-014 | `VerifyFormatter` | red |
| CF `ApplyingTheFixGrowsLinearlyWithTheNumberOfArguments`; W `ManyArgumentListsBelowTheirNamesAreAnalyzedInLinearTime`, `NestedArgumentListsWithTheirParenthesesInPlaceAreAnalyzedInLinearTime` | FC-046 | `LinearCostVerifier`, `AnalysisCostVerifier` | does not compile |
| J `SpecExampleArgumentListOfAnAttributeJoinsTheLineOfItsName`, `ArgumentListJoinsWhateverDeclarationOwnsTheAttribute`, `ArgumentListOfAnAttributeInsideAMethodAndBehindEveryFormOfNameJoins`, `ArgumentsOfAJoinedListAreAlignedBehindItsParenthesis` | FMT-BREAK-107 | `AssertRuleResult` | green (existing join) |
| J `SpecExampleCommentInTheGapIsUnsupported` | FMT-BREAK-107, FMT-UNSUP-014 | `AssertUnsupportedFor` | red |
| U `SpecExampleCommentInFrontOfTheArgumentListIsUnsupported`, `EveryKindOfTriviaInTheGapIsUnsupported` (16 rows, `Parse` and `Diagnose`), `ConditionalGroupThatChoosesTheArgumentListIsUnsupportedInEveryBuild`, `CommentIsUnsupportedWhateverOwnsTheAttribute` (14 rows) | FMT-UNSUP-014 | `AssertUnsupportedFor` | red; the comment that spans lines and the region directive are red on the reason only |
| U `CommentOutsideTheGapIsSupported` (8 rows) | FMT-UNSUP-014 | `AssertSupported` | green, other side |
| U `FieldDeclarationKeepsItsOwnReasons` | FMT-UNSUP-004, FMT-UNSUP-010, FMT-UNSUP-014 | `AssertUnsupportedFor` | red on the field with one declarator |
| U `EveryEntryPointRefusesATargetThatHoldsTheGap` | FMT-UNSUP-002, FMT-UNSUP-014 | every entry point | red |
| U `ArgumentListAloneAndNameAloneDoNotHoldTheShape` | FMT-UNSUP-003, FMT-UNSUP-014; FC-041 | `FindUnsupportedSyntax`, `FormatNode` | red |
| U `OutputOfAJoinedArgumentListIsNotUnsupported` (6 rows) | FMT-UNSUP-005, FMT-UNSUP-014; FC-038 | two passes | green |
| S `SpecExampleCommentInFrontOfACallingConventionListKeepsItsPlace` | FMT-SPACE-043, FMT-SPACE-013 | `AssertRuleResult` | green |
| `VerifyNoFixIsOfferedForACommentInFrontOfAnAttributesArgumentList` in the main test classes of RH3202, RH3203, and RH3208; `NoFixIsOfferedForACommentInFrontOfAnAttributesArgumentListInTheChain` in that of RH5201 | SHARED-FIX-010, FMT-UNSUP-014 | `VerifyNoCodeFixIsOffered` | red |
| `CliHiddenCodeEndToEndTests.CommentOrDirectiveInFrontOfAnAttachedPartIsReportedAsUnsupported`, new row | FMT-UNSUP-014 | `Program.Main` | red |

Existing tests changed, because 10A changes the output they pinned:

- P `SpecExampleCommentsOutsideTheGapsAreSupported`: the attribute's comment stands inside the parentheses, as in the spec.
- P `CommentInFrontOfAMemberTokenThatStartsNoSuchPartIsSupported`: the row "Attribute argument list" is gone (now refused in U); the other row is `CommentBetweenTwoAttributeListsIsSupported`.
- S `SpecExampleCommentInFrontOfAnAttributesArgumentListKeepsItsPlace`: replaced by the new spec example.
- S `SpaceBehindTheLastCommentOfTheGapIsRemoved`: the rows "No space in front of the comment" and "Two comments" use a calling-convention list in a cast.
- S `GapThatKeepsALineBreakIsLeftAsWritten`: the five attribute rows are gone (now refused in U); the fixed-size buffer stays.
- `RH6025CommentsMustNotTouchCodeFormatterTests.VerifyFormatterFixesViolationInFrontOfAnOpeningParenthesis`: the row "Attribute arguments" is gone.

Existing tests left, found by a search of every test project for an attribute name with a comment or directive in front of its `(`:

- `RH6025CommentsMustNotTouchCodeTokenTests` row "Attribute arguments", and the RH3107 tests with `[A /* a */ ()]`: their fixes do not format the attribute; both classes pass with the refusal in place.
- `RH5118…AnalyzerTests.CommentInsideAnAttributeArgumentListWithholdsTheFix`: RH5118-004 withholds the fix there as before.

### Not covered, and why

- Existing `ArgumentListLineStartTests` pin the join and the refusal for the call constructs (FMT-BREAK-039, FMT-UNSUP-014).
- Tab in front of a moved line (SHARED-FIX-015): checked by the shared code fix base, which the change does not touch.
- RH7101 and RH5506 on such an attribute: no fix before or after.
- FMT-UNSUP-014 in the mode `None`: no caller reaches the formatter with it. The analyzers are covered in all three modes.
- FC-006, FC-018, FC-023 to FC-025, FC-029, FC-036, FC-045: no node is built, no name or type is read.
- FC-010 to FC-012, FC-028: no formatter phase changes its output; the formatter tests run a second pass.
- FC-042: no guard served this gap alone (change doc, *Special cases*), so nothing to rewrite.
- *Picking the last element*: RH5124 picks no element by position.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1739

### Tests

Classes: **A** = `RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzerTests`, **F**, **CF**, **W** as above.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `SpecExampleCommaBelowItsArgumentIsReportedForEveryOwner` | RH5125-001, RH5125-003 | `Verify` | red |
| A `SpecExampleCommasOfOtherConstructsAreNotReported`, `CommaOfEveryOtherListIsNotReported` | RH5125-001 | `Verify` | does not compile; other side |
| A `SpecExampleCommaInAFileWithASyntaxErrorIsNotReported` | RH5125-001, SHARED-JOIN-002 | `Verify` | red |
| A `SpecExampleCommentOrDirectiveInFrontOfTheCommaIsReportedWithoutFix` | RH5125-002, RH5125-005, SHARED-COMMENT-012 | `VerifyNoCodeFixIsOffered` | red |
| A `ConditionalDirectiveInTheGapIsJudgedInTheBuildThatDefinesTheSymbol` | RH5125-002, RH5125-005, SHARED-DIAG-008 | `VerifyNoCodeFixIsOffered` | red |
| A `EveryKindOfTriviaInFrontOfTheCommaIsReportedWithoutFix` (15 rows), `DocumentationCommentInFrontOfTheCommaIsReportedWithoutFixInEveryDocumentationMode` (6 rows, 3 modes); call and attribute | RH5125-002, RH5125-005; *Trivia in a gap* | `VerifyNoCodeFixIsOffered` | red |
| A `CommaThatNoLineBreakOutsideACommentSeparatesFromItsArgumentIsNotReported` (10 rows) | RH5125-001, RH5125-002, SHARED-COMMENT-012; FC-003 | `VerifyInEveryDocumentationMode` | does not compile; other side |
| A `SpecExampleFixLaysOutTheArgumentList`, `SpecExampleFixLaysOutAnAttributeArgumentList`, `FixLaysOutTheListOfEveryOwner`, `FixLaysOutAListInAnInterpolation`, `FixKeepsTheValueOfStringLiterals` | RH5125-004; FC-022, FC-027 | fix, Fix All | red |
| A `SpecExampleListInAForHeaderAndATupleStandsOnOneLine` | RH5125-004, FMT-BREAK-099, FMT-BREAK-100 | fix | red |
| A `SpecExampleArgumentThatSpansLinesMovesOrIsFormatted`, `ArgumentBehindTheCommaKeepsItsCodeAndItsOffset`, `ArgumentBehindTheCommaIsFormattedWhenItsBraceLandsLeftOfTheStatement` | RH5125-004, FMT-PIPE-035; FC-003 | fix | red |
| A `BlankLineInFrontOfTheCommaGoesAndOneBehindItStays` | RH5125-004, FMT-BREAK-012 | fix | red |
| A `OneApplicationToAnyCommaCorrectsEveryComma` (5 rows, four arguments) | RH5125-003, RH5125-004; *Picking the last element*, FC-026 | one application | red |
| A `EveryCommaOfNestedListsIsCorrected` | RH5125-003, RH5125-004; FC-008 | fix, Fix All | red |
| A `FixOfANestedListLeavesTheOuterListAsWritten`, `FixInsideAChainLeavesTheChainAsWritten`, `FixKeepsTheCodeAroundTheList` | RH5125-004, SHARED-FIX-006; FC-030 | fix | red |
| A `SpecExampleCommentOrDirectiveBetweenTheArgumentsWithholdsTheFix`, `CommentOrDirectiveInEveryOtherGapOfTheListWithholdsTheFix` (8 rows, call and attribute) | RH5125-005 | `VerifyNoCodeFixIsOffered` | red |
| A `SpecExampleCommentsAndADirectiveInsideAnArgumentKeepTheFix`, `SpecExampleCommentBehindTheInvokedNameKeepsTheFix` | RH5125-005 | fix | red |
| A `SpecExampleCommentOnALineTheFixChangesWithholdsTheFix` | RH5125-005, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | red |
| A `ArgumentTheFormatterRefusesWithholdsTheFix` | RH5125-005, SHARED-FIX-010; FC-043 | `VerifyNoCodeFixIsOffered` | red |
| A `FixAllKeepsTheListsWhoseFixIsWithheld` | RH5125-004, RH5125-005, SHARED-FIX-002 | Fix All with withheld rest | red |
| A `FixLeavesNothingForTheOtherArgumentListRules` | RH5125-004, SHARED-FIX-004; FC-007 | fix, then RH5101, RH5102, RH5118, RH5203 | red |
| A `GetFixAllScenario` | – | `BatchCodeFixTestsBase` | red |
| F `VerifyFormatterMovesTheCommaBehindTheArgument` | RH5125-001, FMT-BREAK-012, SHARED-DIAG-010; FC-013 | `VerifyFormatter` | red |
| CF `ApplyingTheFixGrowsLinearlyWithTheNumberOfArguments`; W `ManyCommasBelowTheirArgumentsAreAnalyzedInLinearTime`, `NestedArgumentListsWithTheirCommasInPlaceAreAnalyzedInLinearTime` | FC-046 | `LinearCostVerifier`, `AnalysisCostVerifier` | does not compile |
| `RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzerTests.FixPutsTheListOfALambdaInATupleAndAForHeaderOnOneLine` | RH5107-003, FMT-BREAK-099, FMT-BREAK-100 | fix, Fix All | green once the project compiles |

### Not covered, and why

- The refusal of trivia in front of a comma by the formatter: pinned by the FMT-UNSUP-009 tests.
- Commas of a parameter list: RH5107's tests; `VerifyLeadingCommaOfArgumentListIsNotReported` there stays true.
- The other failure classes: as for thoenissen/Reihitsu#1827.

### Follow-up candidates

_None._

## Whole run

How the tests were checked:

- On the unchanged production code of this tree, the formatter and CLI tests gave the results in the column *Expected now*.
- The Analyzer tests were run in a scratch worktree, now deleted, with throwaway rules. With analyzers that report nothing and without the extended refusal, every test marked red failed on the missing diagnostic or on a fix that was offered; the tests of the other side passed. With throwaway rules that report and fix, all of them passed, and so did the architecture project (375).
- Every expected value came from a spec example or a requirement before that run (FC-035). That run led to corrections of fixtures only: the two formatter parity fixtures, whose collection expression FMT-BREAK-022 splits and whose nested column was miscounted, an empty class the formatter rewrites, and the order of the lists in the two `FixAllKeeps…` tests, whose helper applies the first diagnostic.
- `ManyCommasBelowTheirArgumentsAreAnalyzedInLinearTime` failed for one throwaway analyzer, which looked up the token in front of each comma from the comma, and passed for another, so it can fail and can be met.

The `W` tests measure a syntax-node action (`AssertNodeAnalysisGrowsLinearlyAsync`), as the RH5118 tests do.

`CostTestCategoryTests` lists the two new cost classes.

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5124|FullyQualifiedName~RH5125|FullyQualifiedName~AttributesArgumentList|FullyQualifiedName~RH5107Comma|FullyQualifiedName~RH6025"
scripts/test.sh --project formatter --filter "FullyQualifiedName~UnsupportedAtt|FullyQualifiedName~OpeningBracketSpacing|FullyQualifiedName~AttributeArgumentListLineStart|FullyQualifiedName~ArgumentListLineStart"
scripts/test.sh --project cli --filter "FullyQualifiedName~CommentOrDirectiveInFrontOfAnAttachedPart"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5124|FullyQualifiedName~RH5125|FullyQualifiedName~WrappedListAnalysisCostTests"
scripts/test.sh --project architecture
```
