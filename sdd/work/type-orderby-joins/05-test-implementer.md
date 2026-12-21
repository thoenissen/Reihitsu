Role: test implementer
Commit: 545a4ef
Verdict: tests written

Production code is unchanged and equals `main` (6890905). Counts are test rows. New: 257 fail, 47 pass. Changed: 2 tests fail, the others pass. A new test that passes pins a side the change must keep.

## thoenissen/Reihitsu#2105

### Tests

`Regression/LineBreaks/OrderByClauseLayoutTests` (new, 64 fail, 10 pass; LF, CRLF, second pass, and each phase alone, through `AssertRuleResult`):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleOrderingsThatFitOnOneLineEachAreJoined`, `SpecExampleTheLengthOfTheJoinedLineDoesNotMatter` | FMT-BREAK-073 | `AssertRuleResult` | fail |
| `SpecExampleAnOrderingOverSeveralLinesWrapsTheClause`, `SpecExampleACommentOrADirectiveThatKeepsALineBreakWrapsTheClause`, `SpecExampleADocumentationCommentBehindACommaWrapsTheClause` | FMT-BREAK-073, FMT-INDENT-041 | `AssertRuleResult` | fail |
| `SpecExampleAQueryInsideAnArgumentIsJoined` | FMT-BREAK-073, FMT-BREAK-063 | `AssertRuleResult` | fail |
| `SpecExampleLaterOrderingsAlignUnderTheFirst` | FMT-INDENT-041 | `AssertRuleResult` | fail |
| `ClauseWhoseOrderingsFitOnOneLineEachIsJoined` (11 rows) | FMT-BREAK-073, FMT-BREAK-063 | `AssertRuleResult` | fail |
| `ClauseWithNothingToJoinOrWrapIsUnchanged` (4 rows) | FMT-BREAK-073; FC-003 | `AssertRuleResult` | pass |
| `OrderingOverSeveralLinesWrapsTheClause` (17 rows) | FMT-BREAK-073, FMT-INDENT-041; FC-022, FC-027 | `AssertRuleResult` | fail |
| `GapsBehindTheCommasOfAWrappedClause` (9 rows) | FMT-BREAK-073, FMT-INDENT-041; FC-004, FC-005, FC-019 to FC-021 | `AssertRuleResult` | fail |
| `OrderingInsideAnActiveConditionalGroupAlignsLikeTheOthers` | FMT-BREAK-073, FMT-INDENT-041; FC-020 | `AssertRuleResult` | fail |
| `DocumentationCommentBehindACommaDependsOnTheDocumentationMode` (4 rows) | FMT-BREAK-073 | `AssertRuleResult` | 3 fail; the delimited comment in mode `None` passes |
| `CommentOrDirectiveInFrontOfACommaOnALaterLineIsUnsupported` (3 rows) | FMT-BREAK-073, FMT-UNSUP-009 | `AssertUnsupportedFor` | pass |
| `ClauseIsJoinedWhereverTheQueryStands` (11 rows) | FMT-BREAK-073, FMT-BREAK-063 | `AssertRuleResult` | fail |
| `LaterOrderingsAlignUnderTheFirstWhereverTheQueryStands` (5 rows: argument, each kind of hole) | FMT-INDENT-041 | `AssertRuleResult` | fail |
| `ClauseInAHoleThatCannotHoldALineBreakIsUnchanged` (2 rows, C# 10) | FMT-BREAK-044 | `AssertRuleResult` | pass |

Other new tests:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5403…HeaderTests.VerifyFixJoinsAnOrderByClauseInTheHeader` | FMT-BREAK-073 | `VerifyCodeFixWithEndOfLine` | fail (LF, CRLF) |
| `RH5403…HeaderTests.VerifyFixAlignsTheOrderingsOfAWrappedOrderByClauseInTheHeader` | FMT-BREAK-073, FMT-INDENT-041 | `VerifyCodeFixWithEndOfLine` | fail (LF, CRLF) |
| `RH5102….VerifyFixKeepsAnArgumentListOnOneLineWhoseOrderByClauseIsJoined` | FMT-BREAK-073, FMT-BREAK-063 | `VerifyCodeFixWithEndOfLine` | fail (LF, CRLF) |
| `RH3202….VerifyFixJoinsAnOrderByClauseAndAPartOfTheReturnType` | FMT-BREAK-073, FMT-BREAK-074 | `VerifyCodeFixWithEndOfLine` | fail (LF, CRLF) |
| `LongExpressionCostTests.OrderByClauseWithOneOrderingPerLineGrowsLinearly`, `.NestedOrderByClausesCostAboutAsMuchAsNestedWhereClauses` | FC-046 | the class's cost assertions | pass; they guard the cost of the change |

Changed:

| Test | Requirement / failure class | Change | Expected now |
|---|---|---|---|
| `QueryClauseKeywordJoinTests.GapsNextToNoKeywordOfTheirClauseKeepTheirLineBreak` | FMT-BREAK-048 | the two `orderby` rows removed (their output is the new class's) | pass |
| `QueryClauseAlignmentTests.LinesInsideAClauseAreContinuationLinesOfTheClause` | FMT-INDENT-034, FMT-INDENT-035, FMT-INDENT-041 | a comment keeps the `orderby` break; the ordering aligns under the first | fail |

### Not covered, and why

- A `#region` behind an ordering's comma: refused by FMT-UNSUP-023, pinned by `UnsupportedRegionInsideMemberTests`.
- The kinds of ordering over several lines are not each tested as first, middle, and last: the binary wrap is, each other kind stands in one or two positions. FMT-BREAK-073 states one condition for every ordering.
- A comment next to `ascending` or `descending`: FMT-UNSUP-017, pinned by `UnsupportedUnownedGapCommentTests` and its neighbours.
- FC-013: no analyzer judges the layout of orderings.

## thoenissen/Reihitsu#2106

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TypePartJoinTests.SpecExampleThePartsOfATypeJoinTheTokenInFrontOfThem` | FMT-BREAK-074 | `AssertRuleResult` | fail |
| `TypePartJoinTests.SpecExampleTheSameTokensOfOtherNodesAreNotJoined`, `.SameTokenOfAnotherNodeKeepsItsLineBreak` (3 rows) | FMT-BREAK-074; FC-003 | `AssertRuleResult`, `AssertLineBreakIsKept` | pass |
| `TypePartJoinTests.PartOfATypeInsideAMethodJoins` (36 rows) | FMT-BREAK-074; FC-016, FC-027 | `AssertRuleResult` | 31 fail; the 5 rows inside a list element pass |
| `TypePartJoinTests.PartOfATypeInADeclarationJoins` (9 rows) | FMT-BREAK-074 | `AssertRuleResult` | 6 fail; attribute name, parameters, constraint pass |
| `TypePartJoinTests.GenericNameOfAUsingDirectiveJoins` | FMT-BREAK-074; FC-010 | `AssertRuleResult` | fail |
| `TypePartJoinTests.PartOfATypeInsideADocumentationCommentIsUnchanged` | FMT-BREAK-074 | `AssertRuleResult` | pass |
| `UnsupportedTypePartCommentTests`: spec example, each comment and directive in each gap, each documentation mode, conditional groups in both builds, places in and outside a method | FMT-UNSUP-017; FC-038 to FC-040 | `AssertUnsupportedFor` | fail |
| `UnsupportedTypePartCommentTests.FormatDocumentAsyncRefusesTheShape`, `.NodeLevelEntryPointsRefuseATargetThatHoldsTheShape` | FMT-UNSUP-017 | public entry points | fail |
| `UnsupportedTypePartCommentTests.NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape`, `.FindUnsupportedSyntaxAnswersForABuiltNode` | FMT-UNSUP-003, FMT-UNSUP-017; FC-041 | `FindUnsupportedSyntax` | fail |
| `UnsupportedTypePartCommentTests.CommentInsideADeclarationsTypeKeepsTheReasonOfThatRequirement` (8 rows) | FMT-UNSUP-017, FMT-UNSUP-004, FMT-UNSUP-010, FMT-UNSUP-024 | `AssertUnsupportedFor` | pass |
| `UnsupportedTypePartCommentTests.SpecExampleCommentsNextToThePartsOfATypeAreSupported`, `.CommentOutsideTheThreeGapsIsSupported` (8 rows) | FMT-UNSUP-017 | `AssertRuleResult`, `AssertSupported` | pass |
| `UnsupportedTypePartCommentTests.OutputOfTheJoinsIsNotUnsupported` (4 rows) | FMT-UNSUP-005, FMT-UNSUP-017; FC-038 | `AssertSupported` | pass |
| `CliTypePartCommentEndToEndTests` | FMT-UNSUP-017 | `Program.Main` | 3 rows fail; the `--check` test passes |
| `RH5401….VerifyFixJoinsALineBreakInFrontOfTheTypeArgumentList` | RH5401-003, RH5401-004, FMT-BREAK-074 | `VerifyCodeFixWithEndOfLine` | fail (LF, CRLF) |
| `RH5419….VerifySpecificationExampleLineBreakInFrontOfAPartOfATypeDoesNotWithholdTheFix` | RH5419-004, FMT-BREAK-074 | `VerifyCodeFixWithEndOfLine` | fail (LF, CRLF) |
| `RH5404….VerifyFixJoinsThePartsOfTheTypesOfTheMembers` | FMT-BREAK-074 | `VerifyCodeFixWithEndOfLine` | fail (LF, CRLF) |
| `RH5403…HeaderTests.VerifyNoFixIsOfferedForACommentInFrontOfATypeArgumentList` | SHARED-FIX-010, FMT-UNSUP-017; FC-043 | `VerifyNoCodeFixIsOffered` | fail (LF, CRLF) |

Changed. The tests were found with a Roslyn scan of every string literal of the test projects for a line break or trivia in the three gaps or next to an ordering's comma; the last two are not in the skeptic's list:

| Test | Requirement / failure class | Change | Expected now |
|---|---|---|---|
| `HorizontalSpacingTests.BlockCommentBeforeGenericBracketOnSameLineIsGluedToBracket` | FMT-SPACE-005, FMT-SPACE-013 | moved to a type parameter list's `<`, where the comment stays supported | pass |
| `HorizontalSpacingTests.BlockCommentBeforeGenericBracketOnContinuationLineKeepsGapUntouched` | FMT-SPACE-001 | the same | pass |
| `UnsupportedOmittedTypeArgumentCommentTests.CommentOutsideAListOfOmittedTypeArgumentsIsSupported` | FMT-UNSUP-018 | the row in front of the `<` removed; the new class refuses it | pass |
| `UnsupportedDeclarationTypeCommentTests.CommentInsideATypeThatIsNoDeclarationsTypeIsSupported` | FMT-UNSUP-024 | the stackalloc row held a comment in front of a `?`; it now stands inside a type argument list | pass |
| `RH6011…FormatterTests.VerifyWrappedOpeningGenericBracketIsJoinedAndStaysAnalyzerClean` (renamed) | FC-013; no tag | asserted that `List⏎<int> Method()` stays; now expects the join | fail |

`FormatterTestsBase` has three new reason constants.

### Not covered, and why

- RH6015 parity: `RH6015…FormatterTests.VerifyWrappedNullableTypeSymbolIsJoinedAndStaysAnalyzerClean` pins it; `ListElementInteriorJoinTests` pins `M(int⏎? value)`.
- RH6011 and RH6015 analyzer fixtures with a comment or a break in a gap stay: the analyzers and their fixes do not change. The same holds for the RH3103 fixtures, whose fix formats nothing.
- FC-006, FC-018, FC-036, FC-045: the change removes line breaks and touches no token, name, or type.
- Fix All: no fix changes its Fix All behavior; each class's `GetFixAllScenario` pins it.

## Whole run

- Expected values come from the spec, change-doc examples, and requirements. Check on the unchanged formatter: every expected output of the `DataRow` layout tests parses and, formatted, stays as it is, apart from the column of the later orderings of a wrapped clause and the lines that follow them, which is FMT-INDENT-041's change. Every refused fixture parses with and without `X`.
- Failures are the specified differences: a layout mismatch, a missing refusal, or a fix offered or missing. None is a compile or parse error.
- Architecture tests: 331 passed; the three new requirements are covered.
- Output questions: _None._ Architecture findings: _None._ Nothing wrong found in the spec.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~OrderByClauseLayoutTests|FullyQualifiedName~TypePartJoinTests|FullyQualifiedName~UnsupportedTypePartCommentTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~QueryClauseKeywordJoinTests|FullyQualifiedName~QueryClauseAlignmentTests|FullyQualifiedName~HorizontalSpacingTests|FullyQualifiedName~UnsupportedDeclarationTypeCommentTests|FullyQualifiedName~UnsupportedOmittedTypeArgumentCommentTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineHeaderTests|FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineAnalyzerTests|FullyQualifiedName~RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests|FullyQualifiedName~RH5401Exp|FullyQualifiedName~RH5419Exp|FullyQualifiedName~RH6011|FullyQualifiedName~RH6015"
scripts/test.sh --project cli --filter "FullyQualifiedName~CliTypePartComment"
scripts/test.sh --project cost --filter "Name~OrderByClause"
```

### Follow-up candidates

_None._
