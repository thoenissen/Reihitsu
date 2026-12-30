Role: test implementer
Commit: f193818f1cc9e84f2c73ae9078a51243a7dfebb1
Verdict: tests written

Slice B, `tests/Reihitsu.Analyzer.Test/Formatting/`: a refactoring of existing tests, all green.

- Methods above 10 data rows (parser count): 62 in 42 files before, 0 after.
- Executed tests in the changed classes and the classes derived from the two changed base classes: 3841 before, 3841 after, all passed.

## Tests

Each part keeps every `[Requirement]` tag of the method it comes from. `12: 9+3` means that a method with 12 rows became parts of 9 and 3. A body that the parts would repeat moved unchanged into a private helper of the class.

| Test | Change | Requirement / failure class | Helper | Expected now |
|---|---|---|---|---|
| `IndexerParameterListGapTestsBase{TAnalyzer,TCodeFix}.cs` | 12: 9+3 | tags unchanged | – | pass |
| `IndexerParameterListTestsBase{TAnalyzer,TCodeFix}.cs` | 13: 7+3+3 | tags unchanged | – | pass |
| `RH3202ExpressionStyleMethodsShouldNotBeUsedChainedMemberTests.cs` | 12: `[DynamicData]` | tags unchanged | – | pass |
| `RH3209GetOnlyPropertiesShouldUseAnExpressionBodyAnalyzerTests.cs` | 12: `[DynamicData]` | tags unchanged | – | pass |
| `RH5022OpeningBraceMustNotBeFollowedByBlankLineCommentBehindBraceTests.cs` | 18: 7+5+6 | tags unchanged | – | pass |
| `RH5022OpeningBraceMustNotBeFollowedByBlankLineKeptBlankLineTests.cs` | 11: 7+4 | tags unchanged | – | pass |
| `RH5038ChainAnchorAnalyzerTests.cs` | 23: 8+7+4+4; 31: 10+7+9+5; 12: 5+7 | tags unchanged | – | pass |
| `RH5038NestedConstructDelimiterAnalyzerTests.cs` | 27: 10+4+10+3; 21: 8+6+4+3 | tags unchanged | – | pass |
| `RH5049TypeTestAndConversionAnalyzerTests.cs` | 14: 4+5+5 | tags unchanged | – | pass |
| `RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests.cs` | 12: 4+8 | tags unchanged | – | pass |
| `RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests.cs` | 28: 7+8+4+9; 25: 10+5+10 | tags unchanged | – | pass |
| `RH5104CommentsMustBeOnTheirOwnLineDirectiveTests.cs` | 13: 5+8 | tags unchanged | – | pass |
| `RH5104CommentsMustBeOnTheirOwnLineTouchingTokensTests.cs` | 12: 4+6+2; 11: 4+4+3 | tags unchanged | – | pass |
| `RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzerTests.cs` | 12: 6+6 | tags unchanged | – | pass |
| `RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzerTests.cs` | 12: 6+6 | tags unchanged | – | pass |
| `RH5108ParameterListMustFollowDeclarationAnalyzerTests.cs` | 12: 6+6 | tags unchanged | – | pass |
| `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineTextAroundTheSemicolonTests.cs` | 12: 6+4+2; 14: 8+6; 14: 10+4 | tags unchanged | – | pass |
| `RH5111AssignmentsMustHaveProperLineBreaksAssignmentExpressionFixGuardTests.cs` | 11: 7+4 | tags unchanged | – | pass |
| `RH5111AssignmentsMustHaveProperLineBreaksAssignmentExpressionTests.cs` | 13: 6+6+1; 51: 8+7+6+4+6+6+10+4; 12: 4+5+3 | tags unchanged | – | pass |
| `RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests.cs` | 13: 8+5 | tags unchanged | – | pass |
| `RH5111AssignmentsMustHaveProperLineBreaksTabFixGuardTests.cs` | 34: 9+5+5+7+2+6 | tags unchanged | – | pass |
| `RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests.cs` | 12: `[DynamicData]` | tags unchanged | – | pass |
| `RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzerTests.cs` | 29: 5+5+7+3+5+4 | tags unchanged | – | pass |
| `RH5302LogicalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests.cs` | 17: 6+3+8; 12: 8+4 | tags unchanged | – | pass |
| `RH5305CollectionExpressionsShouldBeFormattedCorrectlyCommentInFrontTests.cs` | 18: 10+8 | tags unchanged | – | pass |
| `RH5305CollectionExpressionsShouldBeFormattedCorrectlyWholeListTests.cs` | 18: 6+6+6 | tags unchanged | – | pass |
| `RH5306ListPatternsShouldBeFormattedCorrectlyWholeListTests.cs` | 18: 6+6+6 | tags unchanged | – | pass |
| `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyJoinedConstructTests.cs` | 16: 6+5+5 | tags unchanged | – | pass |
| `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests.cs` | 24: 4+8+3+9; 12: 8+4 | tags unchanged | – | pass |
| `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyParenthesizedBranchTests.cs` | 11: 5+6 | tags unchanged | – | pass |
| `RH5403StatementMustNotBeOnSingleLineHeaderTests.cs` | 12: 4+8; 14: 10+4 | tags unchanged | – | pass |
| `RH5408SimpleAutoPropertiesShouldBeSingleLinedWrappedHeadTests.cs` | 12: 6+6; 12: 6+6 | tags unchanged | – | pass |
| `RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.cs` | 12: `[DynamicData]` | tags unchanged | – | pass |
| `RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests.cs` | 14: 8+6 | tags unchanged | – | pass |
| `RH5601UseTabsCorrectlyAnalyzerTests.cs` | 20: 9+5+6 | tags unchanged | – | pass |
| `RH6025CommentsMustNotTouchCodeTokenTests.cs` | 20: 7+5+8; 19: 8+4+7; 16: 10+6; 18: 10+8; 31: 8+6+8+9; 16: 5+6+5 | tags unchanged | – | pass |
| `RH7101DoNotCombineFieldsCommentAndDirectiveTests.cs` | 13: 7+6 | tags unchanged | – | pass |
| `RH7101DoNotCombineFieldsTypeShapeTests.cs` | 11: 8+3 | tags unchanged | – | pass |
| `RH7302RegionsShouldStartWithAUpperCaseLetterPrescribedNameTests.cs` | 12: 6+6 | tags unchanged | – | pass |
| `RH7303DoNotPlaceRegionsWithinElementsPlacementTests.cs` | 40: 7+10+6+5+7+5; 17: 7+7+3; 11: 6+5 | tags unchanged | – | pass |
| `RH7303DoNotPlaceRegionsWithinElementsTopLevelStatementsTests.cs` | 23: 8+5+10 | tags unchanged | – | pass |
| `RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineKeptBlankLineTests.cs` | 15: 7+8 | tags unchanged | – | pass |
| `ChainedFixRows.cs` | new: every order of three fixes under LF and CRLF, for the four `[DynamicData]` methods | none (test data) | – | – |

## Case-set proof

- **Syntax:** a throwaway Roslyn program listed, for every test method of the folder, each data row (arguments and display name), the requirement tags, the other attributes, the parameters, and the body the case reaches (a private helper called with the method's own parameters is replaced by its body). Base (13,453 entries) and result differ only in the 48 rows of the four methods that now use `[DynamicData]`; tags, parameters, and bodies of those four are the same.
- **Execution:** the TRX files of both runs hold the same multiset of class and case (arguments or display name, without the method name), the 48 `[DynamicData]` cases included.

## Not covered, and why

No reproduction and no matrix: the slice changes no behavior.

## Commands

- `scripts/build.sh`: Release, 0 warnings, 0 errors
- `scripts/test.sh --project architecture`: 368 passed
- `scripts/test.sh --project analyzer --filter "<one FullyQualifiedName term per class in the table>|FullyQualifiedName~IndexerParameterList|<the RH5105 to RH5109 IndexerTests classes>"`: 3841 passed

## Follow-up candidates

_None._
