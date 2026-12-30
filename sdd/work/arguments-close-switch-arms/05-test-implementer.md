Role: test implementer
Commit: 9d9e13c
Verdict: tests written

How the tests were checked: neither rule exists, so `Reihitsu.Analyzer.Test` does not compile in this tree until all four types named by the specs' code owners exist. I ran the tests in a throwaway clone outside the repository (deleted) with stand-in rules. With analyzers that report nothing, the 103 of 116 test cases of the RH5117 and RH5118 classes that expect a diagnostic failed, all on the missing diagnostic; the other 13 cases expect none, or only check the Fix All provider. With stand-ins written from the spec (the fixes call `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`), all of them passed on the first run, which shows that the fixtures compile and can be met together. Every expected fix result and diagnostic was written from a spec block or a requirement before that run, and none was changed after it. One cost fixture, the nested argument lists, was changed (*Not covered, and why*).

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## thoenissen/Reihitsu#2145

### Tests

Unless a test pins a language version or build symbols, it runs under LF and CRLF.

`tests/Reihitsu.Analyzer.Test/Formatting/RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzerTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ArmOnTheLineOnWhichTheArmInFrontOfItEndsIsReported` | RH5117-001, RH5117-003 | `Verify` | does not compile until the rule exists |
| `EveryArmButTheFirstOfASwitchExpressionOnOneLineIsReported` | RH5117-001, RH5117-003 | `Verify` | does not compile until the rule exists |
| `ArmBehindTheOpeningBraceOrBehindALeadingCommaIsNotReported` | RH5117-001 | `Verify` | does not compile until the rule exists |
| `OnlyTheArmBehindAnotherArmOfALineThatALeadingCommaStartsIsReported` | RH5117-001 | `Verify` | does not compile until the rule exists |
| `SingleArmIsNotReported` | RH5117-001 | `Verify` | does not compile until the rule exists |
| `ReportedArmThatSpansLinesIsReportedToItsLastToken` | RH5117-001, RH5117-003 | `Verify` | does not compile until the rule exists |
| `ArmBehindACommentThatEndsOnALaterLineIsNotReported` | RH5117-001 | `Verify` | does not compile until the rule exists |
| `FirstArmOfANestedSwitchExpressionIsNotReported` | RH5117-001 | `Verify` | does not compile until the rule exists |
| `ArmsOnLinesOfTheirOwnAreNotReported` | RH5117-001 | `Verify` | does not compile until the rule exists |
| `OnlyTheArmsOfTheActiveBranchAreReported` | RH5117-001 | `VerifyWithPreprocessorSymbols` | does not compile until the rule exists |
| `ArmInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11` | RH5117-002 | `Verify` | does not compile until the rule exists |
| `ArmInsideANonVerbatimInterpolationIsReportedFromCSharp11` | RH5117-002 | `Verify` | does not compile until the rule exists |
| `ArmInsideAVerbatimInterpolationIsReportedInEveryLanguageVersion` | RH5117-002 | `Verify` | does not compile until the rule exists |
| `NonVerbatimInterpolationAroundOrInsideAVerbatimOneDecidesBeforeCSharp11` | RH5117-002 | `Verify` | does not compile until the rule exists |
| `FixKeepsTheCodeOfTheArmsAndOfTheGoverningExpression` | RH5117-004 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixPutsTheBracesOfASwitchExpressionOnOneLineOnLinesOfTheirOwn` | RH5117-004 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixMovesAnArmThatSpansLinesAsOnePiece` | RH5117-004 | `VerifyCodeFixWithEndOfLine` | does not compile until the rule exists |
| `FixFormatsAnArmThatWouldLandLeftOfItsStatement` | RH5117-004 | `VerifyCodeFixWithEndOfLine` | does not compile until the rule exists |
| `FixOfTheOuterSwitchExpressionLeavesTheInnerOneAsWritten` | RH5117-004 | `Verify`, `TryApplyCodeFixAtAsync` | does not compile until the rule exists |
| `FixAllLaysOutNestedSwitchExpressions` | RH5117-004 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixKeepsDirectivesBetweenArmsInFrontOfTheSameArm` | RH5117-004 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `NoFixIsOfferedForACommentOnTheLineTheFixSplits` | RH5117-004 | `VerifyNoCodeFixIsOffered` | does not compile until the rule exists |
| `CommentOnALineTheFixLeavesKeepsTheFix` | RH5117-004 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `CommentOnAChangedLineWithholdsTheFixWhereverItStands` | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | does not compile until the rule exists |
| `NoFixIsOfferedForASwitchExpressionTheFormatterRefuses` | SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | does not compile until the rule exists |
| `NoFixIsOfferedInAFileWithASyntaxError` | SHARED-FIX-011 | `VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded` | does not compile until the rule exists |
| `CommentsAndDirectivesOnUnchangedLinesStay` | RH5117-004 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `CommentLineAboveAnArmBehindASplitLineGetsABlankLineAboveIt` | RH5117-004, FMT-BLANK-011 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `CommentInAMultiLineInterpolationStaysBehindTheCommaOfItsLine` | RH5117-004, SHARED-FIX-017 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixMovesACommaThatStartsALineBehindTheArmInFrontOfIt` | RH5117-004 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixLaysOutTheSwitchExpressionInEveryPlaceAndKeepsTheCodeAroundIt` | RH5117-004, SHARED-FIX-006 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixPutsTheBracesUnderAGoverningExpressionThatSpansLines` | RH5117-004 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixAllLaysOutTwoSwitchExpressionsOnOneLine` | RH5117-004 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixAllLaysOutASwitchExpressionWhoseGoverningExpressionIsOne` | RH5117-004 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixOfAnArmWithASwitchExpressionInAnInterpolationKeepsTheLinesInsideTheString` | RH5117-004, FMT-PIPE-035 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `CommentTextInsideALiteralIsNoComment` | RH5117-004 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixIsTheSameForEveryReportedArm` | RH5117-004 | `TryApplyCodeFixAtAsync` | does not compile until the rule exists |

The base class's `FixAllCorrectsEveryDiagnostic` (SHARED-FIX-001, SHARED-FIX-002) and `CodeFixProvidesFixAllProvider` run as well, on the scenario of the class.

`tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesFormatterTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFormatterPutsEachArmOnALineOfItsOwn` | RH5117-001, FMT-BREAK-060 | `VerifyFormatter` | does not compile until the rule exists |
| `VerifyFormatterKeepsArmsOnLinesOfTheirOwn` | RH5117-001, FMT-BREAK-060 | `VerifyFormatter` | does not compile until the rule exists |

`tests/Reihitsu.Analyzer.Test/Formatting/WrappedListAnalysisCostTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ASwitchExpressionWithManyArmsIsAnalyzedInLinearTime` | FC-046 | `AssertNodeAnalysisGrowsLinearlyAsync` | does not compile until the rule exists |

### Scenarios (bug fix)

_N/A_ (new rule).

### Not covered, and why

- **Existing outputs that change:** none. The change adds a rule and changes no RH5206 or formatter output; `VerifyNoDiagnosticForArmsSharingALine` (RH5206) stays as it is.
- **Formatter phase (idempotency, CRLF, nesting, comments, C# 10):** no phase changes; `SwitchExpressionArmLineStartTests` pins it, and `VerifyFormatter` runs a second pass and both line endings.
- **Cost of one application of the fix, and of a Fix All:** the layout is the shared call that `RH5101FirstArgumentShouldBeOnSameLineCodeFixCostTests` measures; the quadratic Fix All is accepted (00-lead.md, decision 6).
- **Raw string literals, tabs, and columns left of the statement in further shapes:** decided in FMT-PIPE-035 and SHARED-FIX-015 inside the shared call; the RH5102 tests pin them. One test per rule covers the formatted part.
- **Title, message, rule page, README row:** `AnalyzerPackageMetadataTests`. The text of the code fix's action (`Place each arm on its own line`) is pinned by no test, as for the other rules; the change doc's table holds it.
- **FC-006, FC-018, FC-023 to FC-026, FC-029, FC-036, FC-038 to FC-045:** the fix moves only whitespace and line breaks, names nothing, reads no types, and declares no shape.

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5117"
scripts/test.sh --project cost --filter "FullyQualifiedName~WrappedListAnalysisCostTests"
```

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2144

### Tests

`tests/Reihitsu.Analyzer.Test/Formatting/RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzerTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ClosingParenthesisBelowTheLastArgumentIsReportedForEveryOwner` | RH5118-001, RH5118-002 | `Verify` | does not compile until the rule exists |
| `ClosingParenthesisOfAnAttributeArgumentListIsReported` | RH5118-001, RH5118-002 | `Verify` | does not compile until the rule exists |
| `ClosingParenthesisOfAWithElementIsReported` | RH5118-001, RH5118-002 | `Verify` | does not compile until the rule exists |
| `CommentOrDirectiveInFrontOfTheParenthesisKeepsItFromBeingReported` | RH5118-001 | `Verify` | does not compile until the rule exists |
| `ClosingParenthesisOfAParenthesizedExpressionAndOfTypeofIsNotReported` | RH5118-001 | `Verify` | does not compile until the rule exists |
| `EveryKindOfTriviaInFrontOfTheParenthesisKeepsItFromBeingReported` | RH5118-001, SHARED-JOIN-001 | `Verify` | does not compile until the rule exists |
| `TheOwnLinesOfTheListDoNotMatter` | RH5118-001, RH5118-002 | `Verify` | does not compile until the rule exists |
| `ClosingParenthesisOfNameofIsReported` | RH5118-001, RH5118-002 | `Verify` | does not compile until the rule exists |
| `ClosingTokensOfOtherConstructsAreNotReported` | RH5118-001 | `Verify` | does not compile until the rule exists |
| `ParenthesisInAFileWithASyntaxErrorIsNotReported` | SHARED-JOIN-002, RH5118-001 | `Verify` | does not compile until the rule exists |
| `FixLaysOutTheArgumentList` | RH5118-003 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixLaysOutAnAttributeArgumentList` | RH5118-003 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixKeepsTheCodeOfALastArgumentThatSpansLines` | RH5118-003 | `VerifyCodeFixWithEndOfLine` | does not compile until the rule exists |
| `FixFormatsAnArgumentThatWouldLandLeftOfItsStatement` | RH5118-003 | `VerifyCodeFixWithEndOfLine` | does not compile until the rule exists |
| `FixOfTheOuterListAlsoJoinsTheParenthesisOfANestedList` | RH5118-003 | `Verify`, `TryApplyCodeFixAtAsync` | does not compile until the rule exists |
| `FixAllLaysOutNestedLists` | RH5118-003 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `CommentOrDirectiveBetweenTheArgumentsWithholdsTheFix` | RH5118-004 | `VerifyNoCodeFixIsOffered` | does not compile until the rule exists |
| `CommentsAndADirectiveInsideAnArgumentKeepTheFix` | RH5118-004 | `VerifyCodeFixWithEndOfLine` | does not compile until the rule exists |
| `ArgumentThatIsFormattedKeepsACommentOnItsOwnLine` | RH5118-004, RH5118-003 | `Verify`, `VerifyNoCodeFixIsOffered`, `ApplyCodeFixAsync` | does not compile until the rule exists |
| `ArgumentTheFormatterRefusesWithholdsTheFix` | RH5118-004, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | does not compile until the rule exists |
| `CommentBehindTheInvokedNameKeepsTheFix` | RH5118-004 | `VerifyCodeFixWithEndOfLine` | does not compile until the rule exists |
| `CommentBehindTheClosingParenthesisWithholdsTheFix` | RH5118-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | does not compile until the rule exists |
| `CommentOrDirectiveInEveryGapOfTheListWithholdsTheFix` | RH5118-004 | `VerifyNoCodeFixIsOffered` | does not compile until the rule exists |
| `CommentInsideAnAttributeArgumentListWithholdsTheFix` | RH5118-004 | `VerifyNoCodeFixIsOffered` | does not compile until the rule exists |
| `DocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFix` | RH5118-004 | `VerifyNoCodeFixIsOffered` | does not compile until the rule exists |
| `CommentInAGapOfANestedListKeepsTheFixOfTheOuterList` | RH5118-004 | `VerifyCodeFixWithEndOfLine` | does not compile until the rule exists |
| `CommentsInsideAnArgumentMoveWithIt` | RH5118-004, RH5118-003, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | does not compile until the rule exists |
| `FixLaysOutTheListOfEveryOwner` | RH5118-003 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixPutsAPartlyWrappedListOnOneLinePerArgument` | RH5118-003 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixKeepsTheLineOfTheOpeningParenthesis` | RH5118-003, FMT-PIPE-017 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixAllLaysOutNestedListsThatStayWrapped` | RH5118-003 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixAllLaysOutAListBehindAParenthesisThatMoves` | RH5118-003 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixKeepsTheValueOfStringLiterals` | RH5118-003 | `VerifyFixAllInOneIterationWithEndOfLine` | does not compile until the rule exists |
| `FixKeepsTheCodeAroundTheList` | RH5118-003, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | does not compile until the rule exists |

The base class's `FixAllCorrectsEveryDiagnostic` (SHARED-FIX-001, SHARED-FIX-002) and `CodeFixProvidesFixAllProvider` run as well, on the scenario of the class.

`tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5118ClosingParenthesisMustBeOnLineOfLastArgumentFormatterTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFormatterMovesTheClosingParenthesisBehindTheLastArgument` | RH5118-001, FMT-BREAK-059 | `VerifyFormatter` | does not compile until the rule exists |
| `VerifyParenthesisThatACommentHoldsIsNotReported` | RH5118-001, FMT-BREAK-059 | `VerifyFormatter` | does not compile until the rule exists |

`tests/Reihitsu.Analyzer.Test/Formatting/RH5118ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixCostTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ApplyingTheFixGrowsLinearlyWithTheNumberOfArguments` | FC-046 | `AssertGrowsLinearlyAsync` | does not compile until the rule exists |

`tests/Reihitsu.Analyzer.Test/Formatting/WrappedListAnalysisCostTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AnArgumentListWithManyArgumentsIsAnalyzedInLinearTime` | FC-046 | `AssertNodeAnalysisGrowsLinearlyAsync` | does not compile until the rule exists |
| `NestedArgumentListsAreAnalyzedInLinearTime` | FC-046 | `AssertNodeAnalysisGrowsLinearlyAsync` | does not compile until the rule exists |

Characterization for the shared owner of the argument-list parts (00-lead.md, decision 3): RH5101 and RH5102 keep withholding their fix for a comment inside an argument. Only a comment or a directive in a gap (RH5101) and a directive in a lambda (RH5102) were pinned before.

`tests/Reihitsu.Analyzer.Test/Formatting/RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentInTheBodyOfALambdaArgumentWithholdsTheFix` | RH5101-004 | `VerifyNoCodeFixIsOffered` | passes on unchanged production code |

`tests/Reihitsu.Analyzer.Test/Formatting/RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentInTheBodyOfALambdaArgumentWithholdsTheFix` | RH5102-004 | `VerifyNoCodeFixIsOffered` | passes on unchanged production code |

`CostTestCategoryTests` in the architecture tests lists the new cost class.

### Scenarios (bug fix)

_N/A_ (new rule).

### Not covered, and why

- **Existing outputs that change:** the RH5106 title and message. No test quotes the old text; the RH5106 tests read it from the analyzer.
- **Reported nested lists in the cost test:** `NestedArgumentListsAreAnalyzedInLinearTime` uses lists that a comment keeps from being reported. With reported ones, the time grows with the square of the depth also for an analyzer that only reports and computes nothing, so the compiler's work per diagnostic would be measured, not the rule's.
- **`/** */` comment in front of `(` in the documentation mode `None`:** it belongs to the token in front of the parenthesis there, the case `CommentBehindTheInvokedNameKeepsTheFix` covers.
- **Blank lines between arguments** (skeptic's candidate): RH5118 states nothing about them, and FMT-PIPE-035 leaves the gap behind a comma to the phases, which do not change.
- **Formatter phase:** `ArgumentListClosingParenthesisJoinTests` pins the join for every owner, trivia kind, and line ending; no phase changes.
- **Literals and tabs in further shapes:** as for the other issue; the RH5102 tests pin the shared call.
- **Title, message, rule page, README row:** `AnalyzerPackageMetadataTests`. The action text `Move closing parenthesis` is pinned by no test, as for the other rules.
- **Failure classes left out:** as for the other issue.

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5118|FullyQualifiedName~CommentInTheBodyOfALambdaArgument"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5118|FullyQualifiedName~WrappedListAnalysisCostTests"
```

### Follow-up candidates

_None._

## Whole run

- In the clone with the stand-ins: the RH5101, RH5102, RH5106, RH5117, RH5118, and RH5206 classes 538 passed; the two cost classes 11 passed; `scripts/test.sh --project architecture` 368 passed, so every new requirement has a tagged test. Not run in this tree, because the test project does not compile here yet.
- The test files are formatted with `scripts/format.sh`.
