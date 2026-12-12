Role: test implementer
Commit: c66e9af (the tests were written and run against this head; the commit that adds them is the next commit on the branch)
Verdict: tests written

The prompt held no intended fix, no suspected cause, and no hoped-for verdict, so there was nothing to set aside. Every expected value comes from the specs on the branch, the accepted change doc, or the maintainer answers in `00-lead.md`. Where an existing test lost its vehicle (a place that is now refused), I moved its input to a supported place and took the expected output from a run of `scripts/format.sh` on the unchanged code. That output does not depend on this change. The rows marked *re-vehicled* below are these tests.

A throwaway worktree of c66e9af (`/tmp/ti-proto`, removed before the commit) carried a rough precheck prototype and the two deleted joins' refusals removed. I used it only to find the existing tests that flip, as a check after the `rg` scan and the skeptics' lists. I took no expected value from it (FC-035). Once the tests were written, these suites also ran green against the prototype: the whole formatter suite (9559 tests), the whole CLI suite (495), and the analyzer classes named under *Commands* (1905). That confirms the inputs parse and that the locations and reported texts are consistent. It is not evidence about the implementation.

## Tests

"Fails" means the test fails on c66e9af for the change's reason: the input is formatted, not refused; the fix is offered, not withheld; or the CLI exits 0 or 1 without the error line. "Passes" means it passes on c66e9af and must stay green.

### New: `tests/Reihitsu.Formatter.Test/Unit/Precheck/UnsupportedDeclarationHeadCommentTests.cs` (FMT-UNSUP-017's four new rows)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleGapsOfADeclarationHeadAreUnsupported | FMT-UNSUP-017 | AssertUnsupportedFor + location (LF, CRLF) | Fails |
| EachPlaceOfTheSpecExampleIsUnsupported (rows) | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| SpecExampleTypeNameGapOfEveryDeclarationKindIsUnsupported | FMT-UNSUP-017 | AssertUnsupportedFor + location | Fails |
| SpecExampleGapInFrontOfTheParenthesisOfEveryParameterListIsUnsupported | FMT-UNSUP-017 | AssertUnsupportedFor + location | Fails |
| SpecExampleCommentsNextToTheHeadOutsideItsGapsAreSupported | FMT-UNSUP-017 | AssertSupported + AssertRuleResult | Passes |
| SpecExampleCommentBehindTheAttributeListOfALambdaIsSupported | FMT-UNSUP-017 | AssertSupported (batch 3, answer A) | Passes |
| TypeNameGapOfEveryMemberIsUnsupported (property, indexer, event with accessors, method, explicit interface method, ref return, delegate, operator) | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| TypeNameGapOfEveryDeclarationInsideAMethodIsUnsupported (local function, foreach, catch, out, deconstruction, tuple of declarations, declaration pattern in is / switch arm / case / positional, var pattern name and parenthesized, typed from, typed join) | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| EveryTriviaBetweenTheTypeAndTheNameIsUnsupported (`/* */`, `//`, own line, `/** */`, `///`, `#if`, `#if false`, `#pragma`) | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| DirectiveBetweenTheTypeAndTheNameOfAVariableDeclarationIsUnsupported (local, single-declarator field, for, using, fixed) | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| EveryKeywordGapOfADeclarationHeadIsUnsupported (delegate, event with accessors, implicit, explicit, operator, checked, each trivia kind) | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| EveryTriviaBetweenThisAndTheBracketOfAnIndexerIsUnsupported (also `IList<int>.this`) | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| ParenthesisGapOfEveryMemberIsUnsupported (method, generic method `>`, constructor, finalizer, operator, conversion operator, delegate, …) | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| ParenthesisGapOfEveryOwnerInsideAMethodIsUnsupported (local function, anonymous method, lambda with return type) | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| ParenthesisGapOfAPrimaryConstructorIsUnsupported (class, generic class, struct, record, record struct) | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| ParenthesisGapOfAUnionIsUnsupported (C# 15) | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| ParenthesisGapOfAnExtensionBlockIsUnsupported | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| EveryTriviaInFrontOfTheParenthesisOfAParameterListIsUnsupported | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| DocumentationCommentInEachGapIsUnsupportedInEveryDocumentationMode (Parse, None, Diagnose) | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| CommentNextToTheHeadOutsideItsGapsIsSupported (rows: above, behind the line, parameter type–name, name–type-parameter list, behind `(` and `[`, lambda's first `(`, behind a lambda attribute list, nameless catch, tuple element inside a cast) | FMT-UNSUP-017 | AssertSupported | Passes |
| OtherShapesAndTheOrderKeepTheirReason (004 for local, field, for, event field; 010; modifier before a lambda's `(`; 014; name separator; region → new reason) | FMT-UNSUP-017 | AssertUnsupportedFor | Region rows fail (they give the FMT-UNSUP-023 reason today); the rest pass |
| GapIsCheckedWhereverTheDeclarationStands | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| GapInDisabledTextIsNotChecked | FMT-UNSUP-017 | AssertSupported / AssertUnsupportedFor | "X not defined" passes, "X defined" fails |
| FormatDocumentAsyncRefusesTheShape | FMT-UNSUP-017 | FormatDocumentAsync | Fails |
| NodeLevelEntryPointsRefuseATargetThatHoldsTheShape | FMT-UNSUP-017 | FormatNode, FormatNodeInDocumentAsync, …WithContextAsync | Fails |
| NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape | FMT-UNSUP-003, FMT-UNSUP-017 | FindUnsupportedSyntax | Fails (the owner is not refused today) |
| FindUnsupportedSyntaxAnswersForABuiltNode | FMT-UNSUP-017 | FindUnsupportedSyntax on SyntaxFactory nodes | Fails |
| OutputOfTheFormatterIsNotUnsupported (closure; incl. FC-038 `[Obsolete] /** d1 */ int P1`) | FMT-UNSUP-005, FMT-UNSUP-017 | format → reformat, LF/CRLF | Passes |

### New: `tests/Reihitsu.Formatter.Test/Unit/Precheck/UnsupportedDeclarationTypeCommentTests.cs` (FMT-UNSUP-024)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleTriviaInsideADeclarationsTypeIsUnsupported (location (5,21)) | FMT-UNSUP-024 | AssertUnsupportedFor + location | Fails |
| EachPlaceOfTheSpecExampleIsUnsupported | FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| SpecExampleTriviaInsideParameterLambdaConversionAndInterfaceTypesIsUnsupported (location (6,21)) | FMT-UNSUP-024 | AssertUnsupportedFor + location | Fails |
| EachFurtherPlaceOfTheSpecExampleIsUnsupported | FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| SpecExampleCommentsInsideTypesThatAreNoDeclarationsTypeAreSupported | FMT-UNSUP-024 | AssertSupported + AssertRuleResult | Passes |
| TypeOfEveryMemberIsUnsupported (property, indexer, event with accessors, method, delegate, operator, `ref /* c */ int`) | FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| TypeOfEveryDeclarationInsideAMethodIsUnsupported | FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| ParameterTypeOfEveryMemberIsUnsupported | FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| ParameterTypeOfEveryOtherParameterListIsUnsupported (local function, anonymous method, lambda argument, lambda in field, lambda 3 deep, record, extension) | FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| CaseTypeOfAUnionIsUnsupported (C# 15) | FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| ExplicitInterfaceSpecifierOfEveryMemberIsUnsupported (method, property, indexer, event, operator, conversion) | FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| TriviaInsideEveryNestedTypeIsUnsupported (nested generic, tuple element name, nullable, `int[/* c */]`, pointer, function pointer, alias-qualified) | FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| EveryTriviaInsideTheTypeIsUnsupported | FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| DirectiveInsideTheTypeOfAVariableDeclarationIsUnsupported (local, single-declarator field) | FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| DocumentationCommentInsideTheTypeIsUnsupportedInEveryDocumentationMode | FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| CommentInFrontOfOrBehindTheTypeIsSupported | FMT-UNSUP-024 | AssertSupported | Passes |
| CommentInsideATypeThatIsNoDeclarationsTypeIsSupported (creation, cast, typeof, default, sizeof, stackalloc, is, as, invocation type arguments, type pattern, recursive pattern, nameless catch, base type, constraint, using alias) | FMT-UNSUP-024 | AssertSupported | Passes |
| OtherShapesAndTheOrderKeepTheirReason (004, 010, 009 ×2, name separator ×3, array rank ×2, modifier, region ×2 → 024 reason) | FMT-UNSUP-024 | AssertUnsupportedFor | Region rows fail; the rest pass |
| TypeIsCheckedWhereverItsDeclarationStands | FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| TypeInDisabledTextIsNotChecked | FMT-UNSUP-024 | AssertSupported / AssertUnsupportedFor | "X not defined" passes, "X defined" fails |
| FormatDocumentAsyncRefusesTheShape | FMT-UNSUP-024 | FormatDocumentAsync | Fails |
| NodeLevelEntryPointsRefuseATargetThatHoldsTheShape | FMT-UNSUP-024 | node-level entry points | Fails |
| NodeThatHoldsOnlyTheTypeDoesNotHoldTheShape (type, type argument list, parameter type, lambda return type, explicit interface name alone: not refused; owners refused) | FMT-UNSUP-003, FMT-UNSUP-024 | FindUnsupportedSyntax, FormatNode | Fails (owner half) |
| FindUnsupportedSyntaxAnswersForABuiltNode | FMT-UNSUP-024 | FindUnsupportedSyntax | Fails |
| OutputOfTheFormatterIsNotUnsupported (wrapped type argument list, tuple, parameter type, field split) | FMT-UNSUP-005, FMT-UNSUP-024 | format → reformat | Passes |

### New: cost (FC-046) — `tests/Reihitsu.Formatter.Test/Regression/Precheck/DeclarationTypePrecheckCostTests.cs`

Budget 3 s per check. Each test checks the member without the shape through `FindUnsupportedSyntax` and the document with the shape through `FormatSyntaxTree` (reason, location, unchanged output), under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| LongTupleReturnTypeIsCheckedWithinBudget (20000 elements) | FMT-UNSUP-024 | stopwatch | Fails (not refused); no-shape half 0.15 s |
| LongParameterListOfGenericTypesIsCheckedWithinBudget (20000 parameters) | FMT-UNSUP-024 | stopwatch | Fails (not refused); no-shape half 0.5–0.9 s |
| DeeplyNestedGenericPropertyTypeIsCheckedWithinBudget (400 levels) | FMT-UNSUP-024 | stopwatch | Fails (not refused) |
| DeeplyNestedLambdasWithTypedParametersAreCheckedWithinBudget (60 levels × 50 statements) | FMT-UNSUP-024 | stopwatch | Fails (not refused); no-shape half 0.44 s |

### New: CLI — `tests/Reihitsu.Cli.Test/EndToEnd/CliDeclarationHeadCommentEndToEndTests.cs` (`[DoNotParallelize]`, E2E)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| TriviaInAGapOfADeclarationHeadIsReportedAsUnsupported. The rows are the change doc's outputs 1, 2, 3 (indexer alone), 5, and 6 (type–name region), at (3,16), (4,1), (3,16), (6,16), (5,30), (5,14), (5,7), and (4,1) | FMT-UNSUP-017 | Program.Main, write mode; exit 2, one error line, file unchanged | Fails |
| TriviaInsideADeclarationsTypeIsReportedAsUnsupported. The rows are the change doc's outputs 3 (5,21), 4 (6,21) and (5,26), and 6 (6,1) | FMT-UNSUP-024 | same | Fails |
| CommentsNextToTheDeclaredPlacesAreNotReported (change doc section 7, `--check`, exit 0) | FMT-UNSUP-017, FMT-UNSUP-024 | Program.Main | Passes |

### New: code fixes withheld (SHARED-FIX-010), LF and CRLF where the source has line breaks

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH3202…AnalyzerTests.VerifyNoFixIsOfferedForACommentBetweenTheReturnTypeAndTheName | SHARED-FIX-010, FMT-UNSUP-017 | VerifyNoCodeFixIsOffered | Fails |
| RH3202…AnalyzerTests.VerifyNoFixIsOfferedForACommentInFrontOfTheParenthesisOfTheParameterList | SHARED-FIX-010, FMT-UNSUP-017 | VerifyNoCodeFixIsOffered | Fails |
| RH3202…AnalyzerTests.VerifyNoFixIsOfferedForACommentInsideAParameterType | SHARED-FIX-010, FMT-UNSUP-024 | VerifyNoCodeFixIsOffered | Fails |
| RH5110…AnalyzerTests.VerifyNoFixIsOfferedForACommentBetweenTheReturnTypeAndTheName | SHARED-FIX-010, FMT-UNSUP-017 | VerifyNoCodeFixIsOffered | Fails |
| RH5111…AnalyzerTests.VerifyNoCodeFixIsOfferedForAPropertyWithACommentBetweenItsTypeAndItsName (the issue's example; replaces VerifyCodeFixPutsTheAccessorListOfAPropertyBehindAnEndOfLineCommentOnTheNameLine) | RH5111-004, FMT-UNSUP-017, SHARED-FIX-010 | VerifyNoCodeFixIsOffered | Fails |
| RH5419…AnalyzerTests.VerifyFixIsWithheldForABlockCommentBetweenThisAndTheOpeningBracketOnOneLine (change doc example) | RH5419-004, FMT-UNSUP-017, SHARED-FIX-010 | VerifyNoCodeFixIsOffered | Fails |
| RH5419…AnalyzerTests.VerifyFixIsWithheldForABlockCommentBetweenTheTypeAndThisOnOneLine | RH5419-004, FMT-UNSUP-017 | VerifyNoCodeFixIsOffered | Fails |
| RH5419…AnalyzerTests.VerifyFixIsWithheldForABlockCommentInsideTheTypeOrAParameterType | RH5419-004, FMT-UNSUP-024 | VerifyNoCodeFixIsOffered | Fails |
| RH7101DoNotCombineFieldsCommentAndDirectiveTests.NoFixIsOfferedInATypeThatHoldsACommentBetweenAMethodsReturnTypeAndItsName (change doc example) | SHARED-FIX-010, FMT-UNSUP-017 | VerifyNoCodeFixIsOffered | Fails |
| RH7101DoNotCombineFieldsCommentAndDirectiveTests.NoFixIsOfferedInATypeThatHoldsACommentInsideAPropertysType | SHARED-FIX-010, FMT-UNSUP-024 | VerifyNoCodeFixIsOffered | Fails |
| RH2001…TriviaTests.VerifyNoFixIsOfferedForADirectiveInsideThePropertysType (change doc example) | SHARED-FIX-010, FMT-UNSUP-024 | VerifyNoCodeFixIsOffered | Fails |
| RH2001…TriviaTests.VerifyNoFixIsOfferedForAPragmaBetweenThePropertysTypeAndItsName | SHARED-FIX-010, FMT-UNSUP-017 | VerifyNoCodeFixIsOffered | Passes (already withheld by RH2001-007's check; pins it once that check no longer decides alone) |
| RH5109…AnalyzerTests.VerifyCommentInsideAParameterTypeWithholdsTheCodeFix (the counterpart of the kept `VerifyCommentBehindTokenBeforeOpeningParenthesisIsOfferedACodeFix`, FMT-UNSUP-003) | SHARED-FIX-010, FMT-UNSUP-024 | Verify + GetCodeFixActionsAsync | Passes. RH5109's own guard for a comment inside the list already withholds the fix, so the change doc's "loses it" does not hold for RH5109 on c66e9af (see *Not covered*). The test pins the result once the precheck decides too. |

### Existing tests changed: expectation flips to the refusal or withheld fix

| Test (old name → new name) | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| DeclarationTypeNameJoinTests: SpecExampleCommentInTheGapKeepsTheLineBreak → CommentInTheGapOfAMethodAndAForeachVariableIsUnsupported; BareGapIsJoinedNextToAGapWithACommentThatKeepsItsLineBreak → BareGapIsJoinedAndAGapWithACommentIsUnsupported; the 10 `…KeepsTheLineBreak(s)` / `…KeepTheLineBreak` tests → `…IsUnsupported` / `…AreUnsupported` (BlockCommentOnTheLineOfTheType, BlockCommentOnItsOwnLine, DelimitedDocumentationCommentOnItsOwnLine, SingleLineDocumentationCommentOnItsOwnLine, ConditionalGroup, ConditionalGroupWithDisabledText, PragmaDirective, PragmaDirectiveBehindTheTypeOfALocal, ConditionalGroupBehindTheTypeOfAFieldWithOneDeclarator, CommentsInTheGapOfEveryOtherDeclarationKind) | FMT-BREAK-056, FMT-UNSUP-017 | AssertUnsupportedFor (bare-gap half: AssertRuleResult) | Fails |
| DeclarationHeadKeywordJoinTests: BareKeywordGapIsJoinedNextToAKeywordGapWithACommentThatKeepsItsLineBreak → BareKeywordGapIsJoinedAndAKeywordGapWithACommentIsUnsupported; BlockCommentOnItsOwnLineBehindTheDelegateKeyword, ConditionalGroupBehindTheImplicitKeyword, PragmaDirectiveBehindTheEventKeywordOfAnEventWithAccessors, ConditionalGroupWithDisabledTextBehindTheOperatorKeyword, DelimitedDocumentationCommentBehindTheDelegateKeyword → `…IsUnsupported` | FMT-BREAK-057, FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| IndexerParameterListJoinTests: LineCommentInFrontOfTheOpeningBracketDoesNotKeepTheListSplit → LineCommentInFrontOfTheOpeningBracketIsUnsupported; DirectiveAndDisabledTextInFrontOfTheOpeningBracketDoNotKeepTheListSplit → DirectiveAndDisabledTextInFrontOfTheOpeningBracketAreUnsupported | FMT-BREAK-058, FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| IndexerParameterListJoinTests.SpecificationExampleSpanningParameterCommentAndDirectiveKeepTheListWhileOtherWrapsDoNot: `this /* c */ [ulong …` dropped, as in the FMT-BREAK-058 spec | FMT-BREAK-058 | AssertRuleResult | Passes |
| LambdaReturnTypeJoinTests: SpecExampleCommentInTheGapKeepsTheLineBreakAndLambdaWithoutReturnTypeIsUnchanged → SpecExampleLambdaWithoutReturnTypeIsUnchangedAndACommentInTheGapIsUnsupported; DelimitedComment / CommentLine / Directive / DisabledText `…InTheGapKeepsTheLineBreak(s)` → `…InTheGapIsUnsupported` | FMT-BREAK-045, FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| LambdaReturnTypeSpacingTests.CommentBehindTheReturnTypeKeepsItsPlace → CommentBehindTheReturnTypeIsUnsupported | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| JoinedDeclarationInsideWrappedConstructTests: the two `…KeepsTheLineBreakAndWrapsTheCollectionExpression` → CommentBehindTheTypeOfADeclarationInsideACollectionExpressionIsUnsupported, DirectiveBehind…IsUnsupported | FMT-BREAK-056, FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| ListElementInteriorJoinTests.InteriorWrapHeldByConditionalDirectivesIsAlignedInsteadOfJoined → InteriorWrapHeldByConditionalDirectivesBetweenTheTypeAndTheNameOfADeclarationIsUnsupported | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| ContinuationLineIndentationTests.FirstDeclaratorBehindEndifDirectlyBehindTheTypeIsIndentedOneLevel → ConditionalGroupDirectlyBehindTheTypeOfALocalIsUnsupported (X defined and not) | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| AutoPropertyTrailingCommentTests.RefusedJoinSignatureWithTrailingCommentKeepsTheListOnTheNameLine → InteriorCommentInsideThePropertyTypeWithTrailingCommentIsUnsupported | FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| UnionDeclarationLayoutTests: BlockCommentBetweenUnionNameAndCaseTypeListStays, EndOfLineComment…KeepsItsLineBreak → `…IsUnsupported` | FMT-UNSUP-017 | AssertUnsupportedFor (C# 15) | Fails |
| CheckedOperatorSpacingTests: CommentBehindCheckedKeepsItsPlaceAndTheOperatorTokenGetsTheSpace, EndOfLineCommentBehindCheckedKeepsTheLineBreak, DirectiveBehindCheckedKeepsTheLineBreak → `…IsUnsupported` | FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| WrappedDeclarationAccessorListLayoutTests: the 11 property tests behind a comment between type and name, or inside the type, are folded into DeclarationKeptOverSeveralLinesByTriviaInAGapOfItsHeadIsUnsupported (DataRows) and DeclarationKeptOverSeveralLinesByACommentInsideItsTypeIsUnsupported | FMT-UNSUP-017 / FMT-UNSUP-024 | AssertUnsupportedFor | Fails |
| UnsupportedVariableDeclarationTests: CommentIn{AForeachVariable,AnOutVariable,ACatchDeclaration,ADeclarationPattern}IsSupported → `…GivesTheReasonOfTheTypeNameGap` | FMT-UNSUP-004, FMT-UNSUP-017 | AssertUnsupportedFor | Fails |
| UnsupportedAttachedPartCommentTests: the spec example drops `c10`, the anonymous-method, local-function, method, and indexer rows of the two `…StartsNoSuchPartIsSupported` tests are removed, and CommentInFrontOfAParameterListGivesTheReasonOfTheJoinedGap is new | FMT-UNSUP-014, FMT-UNSUP-017 | AssertSupported / AssertUnsupportedFor | Remaining rows pass; new test fails |
| CommentJoinTests.ParameterListOpenerIsNotCollapsedIntoTrailingComment → ParameterListOpenerBehindATrailingCommentIsRefusedBeforeTheJoin (deleted special case: CollapseOwnedOpenParenToDeclarationLine) | FMT-UNSUP-017 | FormatSyntaxTree refusal | Fails |
| DirectiveJoinTests.ParameterListOpenerIsNotCollapsedAcrossDirective → ParameterListOpenerBehindADirectiveIsRefusedBeforeTheJoin (same) | FMT-UNSUP-017 | FormatSyntaxTree refusal | Fails |
| LineBreakRewriterTests.PreservesProtectedSourceDerivedParameterListOpeningGaps → SourceDerivedParameterListOpeningGapsWithACommentOrDirectiveAreRefused (same; primary constructors) | FMT-UNSUP-017 | FormatSyntaxTree refusal, LF/CRLF | Fails |
| RH5111…FixGuardTests: VerifyPragmaBetweenTypeAndNameOf{ALocal,AField}DeclarationDoesNotWithholdTheFix, VerifyExcludedCodeInFrontOfTheDeclaratorDoesNotWithholdTheFix, VerifyPragmaInFrontOfTheDeclaratorOf{AFor,AUsing}StatementDoesNotWithholdTheFix → `…WithholdsTheFix` (VerifyExcludedCodeBetweenTheTypeAndTheDeclaratorWithholdsTheFix) | RH5111-005, FMT-UNSUP-017, SHARED-FIX-010 | VerifyNoCodeFixIsOffered | Fails |
| RH5419…AnalyzerTests.VerifySpecificationExampleOfWithheldFixes (+ `int this /* note */ [nuint a, …` as in the spec) | RH5419-001, RH5419-004, FMT-UNSUP-017 | VerifyNoCodeFixIsOffered | Fails |
| RH5419…AnalyzerTests.VerifyFixPutsIndexersOnOneLine, VerifySpecificationExampleOfBlockCommentsThatDoNotWithholdTheFix (sbyte indexer dropped, as in the spec) | RH5419-003 (+RH5419-004) | Verify | Passes |
| RH5419…AnalyzerTests.VerifyFixIsWithheldForALineCommentBehindThis, …ForACommentOnALineOfItsOwnInFrontOfTheOpeningBracket, …ForADirectiveBetweenThisAndTheOpeningBracket, …ForALineCommentBehindThisInFrontOfAParameterListOnOneLine, …ForALineCommentBetweenTheTypeAndThis, …ForADirectiveBetweenTheTypeAndThis: tag added, now withheld through the precheck | RH5419-004, FMT-UNSUP-017 | VerifyNoCodeFixIsOffered | Passes |
| RH5110…AnalyzerTests.VerifySpecificationExampleOfCommentsThatDoNotStopTheReportIsFixed (`void M<U>() /* d */ where`, as in the spec) | RH5110-006, RH5110-003 | Verify | Passes |

### Existing tests changed: re-vehicled to a supported place (expected values characterized on c66e9af)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| ContinuationLineIndentationTests.SpecExampleLinesACommentKeepsInsideABaseListOrATypeArgumentListAreContinuationLines (`object P => new List< // c⏎int>();`, as in the FMT-INDENT-034 spec) | FMT-INDENT-034 | AssertRuleResult | Passes |
| ContinuationLineIndentationTests.FirstElementACommentKeepsBelowTheOpeningBracketOfOtherAngleBracketListsIsAContinuationLine (`typeof(delegate*< // c⏎…>)`) | unchanged tags | AssertRuleResult | Passes |
| ListAndHeaderAlignmentTests.AttributeListsAndTypeArgumentListsAlignToTheirFirstElement (FMT-INDENT-015 spec example), WrappedFunctionPointerParameterListAlignsToItsFirstParameter | unchanged tags | AssertRuleResult | Passes |
| ArgumentContinuationLineAlignmentTests.TypeArgumentInteriorLineHeldByLineCommentIsAlignedWithTheTypeArgument; StrandedDocumentationLineStartTests.ClosingAngleBracketBehindStrayDocumentationCommentIsAlignedAsBehindSingleLineComment; WrappedAngleBracketListTests.SingleArgumentWithUnjoinableNestedGenericRefusesJoin; HorizontalSpacingTests.BlockCommentBeforeGenericBracketOnContinuationLineKeepsGapUntouched and …OnSameLineIsGluedToBracket (object creations) | unchanged tags | AssertRuleResult | Passes |
| PrefixKeywordSpacingTests.CommentBehindTheKeywordKeepsItsPlace (`Use(ref/* a */(x))`); FunctionPointerCallingConventionSpacingTests.CommentBehindTheAsteriskKeepsItsPlace and NestedListInParameterAlignmentTests.WrappedUnmanagedCallingConventionListIsAlignedWithTheFirstConvention (casts) | unchanged tags | AssertRuleResult | Passes |
| FirstCommentBehindOpeningTokenTests.FirstCommentBehindEveryOtherOpeningTokenGetsNoBlankLine (return type and parameter type lists moved into an object creation and a `typeof`) | unchanged tags | AssertRuleResult | Passes |
| WrappedDeclarationAccessorListLayoutTests.SpecificationExampleOfDeclarationsThatStayOverSeveralLines (class C part dropped, as in the FMT-BREAK-024 spec); PartlyWrappedListOfAnIndexer…, OneLineListBelowAnIndexer…, ListWithAccessorModifierOfAnIndexer…, ExpandedInitOnlyListOfAnIndexer…, ListWithAnAttributedAccessorBehindAnIndexer…, FormatNodeJoinsTheExpandedListOfAnIndexerThatStaysOverSeveralLines (FMT-BREAK-024); ListWithAnInteriorCommentBehindAnIndexer… (FMT-BREAK-025); the two characterizations of a comment or directive in front of the brace of a wrapped declaration (untagged) | FMT-BREAK-024 / FMT-BREAK-025 / untagged | AssertRuleResult, FormatNode | Passes |

### Existing tests deleted

| Test | Requirement / failure class | Why |
|---|---|---|
| RH5111…AnalyzerTests.VerifyEachCodeFixPutsTheAccessorListsOfPropertiesBehindEndOfLineCommentsOnTheirNameLines | RH5111-004, FMT-BREAK-024 | Both properties are now refused, and there is nothing left to fix. The one-property case became the issue-example no-fix test above. RH5111's fix cannot reach an indexer, the vehicle FMT-BREAK-024 keeps, because an indexer has no initializer. |
| RH5105…FormatterTests.VerifyFormatterGenericMethodCommentInGapIsStable | none | The formatter now refuses its input, and `FormatterTestsBase<TAnalyzer>` has no refusal helper. The refusal is pinned by UnsupportedDeclarationHeadCommentTests.ParenthesisGapOfEveryMemberIsUnsupported, row "Generic method". |
| RH5408…FormatterTests.VerifyFormatterPutsTheListBehindAWrappedSignatureOnTheNameLineWithoutDiagnostic | FMT-BREAK-024, RH5408-002 | It is refused now. No property signature can stay over several lines without a comment in a now-declared place. The FMT-BREAK-024 layout is pinned on indexers in WrappedDeclarationAccessorListLayoutTests. |
| RH6005…FormatterTests.VerifyFormatterOutputWithStrayDocumentationCommentBehindOperatorKeywordIsNotReported | RH6005-001 | The formatter half is refused now and is pinned by UnsupportedDeclarationHeadCommentTests (documentation comment rows). The analyzer half, that RH6005 does not report `operator/// x`, stays pinned by RH6005…AnalyzerTests (lines 147, 170). |

## Scenarios (bug fix)

N/A — behavior change.

## Not covered, and why

- **Left unchanged:**
  - `LineBreakRewriterTests.CollapsesAutoPropertyWithRefusedJoinSignatureOntoTheNameLine` exercises the line-break phase directly, which bypasses the precheck. The change doc keeps that phase's guards (*Checked and kept*), so the test stays green.
  - `SameLineGapRulePhaseTests.DocumentationCommentInFrontOfTheLambdaParameterListKeepsItsPlace` and `…InFrontOfTheCallingConventionKeepsItsPlace` run one spacing phase alone, with no precheck. They pin the spacing rule, not a join, and stay green.
  - `DeclarationHeadKeywordJoinTests.BlockCommentBehindTheEventKeywordOfAnEventFieldIsRefused` stays under FMT-UNSUP-004.
  - The RH2001 `VerifyNoFixIsOffered…` tests and the RH5404 qualified-name test are already refused for another shape.
- **FMT-UNSUP-003 for RH5107/RH5109.** A comment in front of `(` keeps the fix, which is already pinned by `RH5109…VerifyCommentBehindTokenBeforeOpeningParenthesisIsOfferedACodeFix` and left unchanged. The withheld counterpart, a comment inside a parameter's type, is new above. RH5107 was not duplicated: it formats the same parameter-list node through the same `FindUnsupportedSyntax` call. Measured on c66e9af: RH5109 already withholds its fix for `void Method(List<int /* note */> first, int second,⏎int third)`, through its own guard for a comment in the list. Section 8 of the change doc says RH5107 and RH5109 lose the fix there, which is right for the outcome but not new for RH5109. This text affects nothing that users see, and I changed no test because of it.
- **`SyntaxNotSupportedException`.** The change adds no throw site, so no throw-site test was written.
- **Fix All for the withheld fixes.** None is offered, and `RH5419…VerifyFixAllLeavesTheIndexersWhoseFixIsWithheld` already covers Fix All beside withheld indexers.
- **The nested-lambda cost cell (05-skeptic, FC-046) is small: 60 levels × 50 statements.** The existing precheck on c66e9af already takes time that grows with nesting depth times nested size. `FindUnsupportedSyntax` on the no-shape field took 12.6 s at 400 × 100, 2.4 s at 400 × 10, and 1.13 s at 100 × 100. A larger cell would fail on the unchanged checks, not on FMT-UNSUP-024's walk. At this size the cell still catches a walk that adds a large quadratic term, but not a small one. See *Follow-up candidates*.
- **Region rows.** Region rows are tested where the change doc shows them: inside a property's or parameter's type, and between a property's type and its name. They are not repeated for every gap: the order is one decision, FMT-UNSUP-023 listed last, and one row per reason pins it.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~UnsupportedDeclarationHeadCommentTests|FullyQualifiedName~UnsupportedDeclarationTypeCommentTests|FullyQualifiedName~DeclarationTypePrecheckCostTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~DeclarationTypeNameJoinTests|FullyQualifiedName~DeclarationHeadKeywordJoinTests|FullyQualifiedName~IndexerParameterListJoinTests|FullyQualifiedName~LambdaReturnType|FullyQualifiedName~WrappedDeclarationAccessorListLayoutTests|FullyQualifiedName~CommentJoinTests|FullyQualifiedName~DirectiveJoinTests|FullyQualifiedName~LineBreakRewriterTests|FullyQualifiedName~UnsupportedVariableDeclarationTests|FullyQualifiedName~UnsupportedAttachedPartCommentTests"
scripts/test.sh --project formatter
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111|FullyQualifiedName~RH5419|FullyQualifiedName~RH5110|FullyQualifiedName~RH3202|FullyQualifiedName~RH7101|FullyQualifiedName~RH2001|FullyQualifiedName~RH5109|FullyQualifiedName~RH5105|FullyQualifiedName~RH5408|FullyQualifiedName~RH6005"
scripts/test.sh --project cli --filter "FullyQualifiedName~CliDeclarationHeadCommentEndToEndTests"
scripts/test.sh --project architecture
```

On c66e9af the whole formatter suite has 257 failures, every one in a test listed above as "Fails". The architecture suite passes, including the FMT-UNSUP-024 coverage check.

## Follow-up candidates

- **Pre-existing precheck cost on nested lambdas.** On c66e9af, `ReihitsuFormatter.FindUnsupportedSyntax` on a field whose initializer nests 400 lambdas, each with 100 statements in front of the next, takes about 12.6 s. That is quadratic in the nesting, before this change. The fixture generator is `DeclarationTypePrecheckCostTests.CreateNestedLambdas`. It is outside this run; once it is fixed, the cell's constants can grow.
