Role: test implementer
Commit: eab2ffa
Verdict: #1927: tests written; #1905: tests written; #1875: tests written; #1876: tests written

Lane: behavior change. The tests derive from the accepted change doc `sdd/changes/2026-12/unowned-gap-joins.md`, the spec diff against `origin/main`, `03-skeptic.md`, and `04-spec-author.md`. My prompt carried no intended fix, no suspected cause, and no hoped-for verdict. I used a scratch worktree with a throw-away prototype of the joins only to find existing tests that the change breaks and as a sanity run. Every expected value comes from a spec example, a requirement sentence, or the change doc (FC-035); where the prototype disagreed with the spec, the test follows the spec (see *Findings for the lead*).

Status on this head (production code unchanged): `scripts/test.sh --project formatter` fails 380 of 8495 tests, `scripts/test.sh --project analyzer` 18 of 13856. Every failure is a new or rewritten test below, and each fails for the right reason: a join that does not happen yet (output still on two lines), a refusal that does not happen yet ("must report the input as unsupported", or a refused input that was changed), or a fix that is still offered or still leaves the gap. Every test marked *passes* below passes now and has to keep passing. Decision 5 of `00-lead.md` is applied: the transform-level tests whose inputs every entry point now refuses are retired, and the refusal is covered at the entry points (`UnsupportedUnownedGapCommentTests`).

Shared helpers (`tests/Reihitsu.Formatter.Test/Helpers/FormatterTestsBase.cs`): the reason constants `ForEachInCommentReason`, `StackallocCommentReason`, `QueryKeywordCommentReason`, `RelationalPatternCommentReason`, `PrefixOperatorCommentReason`, `PostfixOperatorCommentReason`, `StatementSemicolonCommentReason`, `ExpressionBodySemicolonCommentReason`, `NameSeparatorCommentReason`, and `ArrayRankSpecifierCommentReason`, verbatim from the FMT-UNSUP-017 table (14A), and `AssertLineBreakIsKept`, moved here from `ContinuationJoinTests`.

## thoenissen/Reihitsu#1927

Joins: FMT-BREAK-041 (`foreach` `in`), FMT-BREAK-048 (query keywords), FMT-BREAK-049 (relational pattern), FMT-BREAK-050 (prefix operator), and FMT-BREAK-051 (statement `;`). Refusals: the FMT-UNSUP-017 rows for these gaps, the expression-body `;` row (10A, 12B, 13A'), and SHARED-BODY-001 / SHARED-FIX-010 for the fixes.

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ContinuationJoinTests.SpecExampleInOfAForEachStatementAndStackallocJoin` | FMT-BREAK-041 | `AssertRuleResult` (LF, CRLF, second pass, phase stability) | fails |
| `ContinuationJoinTests.EachGapOfABlockStatementIsJoined`, new rows: `in` of `foreach`, across a blank line, deconstruction, both gaps, `await foreach` | FMT-BREAK-041 | `AssertRuleResult` | new rows fail |
| `ContinuationJoinTests.GapsOutsideTheListKeepTheirLineBreak`, row "In front of the in" replaced by "Between the loop variable's type and its name" (`foreach (var⏎y in a)`, follow-up candidate 1) | FMT-BREAK-041 | `AssertLineBreakIsKept` | passes |
| `QueryClauseKeywordJoinTests.SpecExampleEveryKeywordGapIsJoined`, `SpecExampleWrapInsideAnExpressionAndContinuationStay` | FMT-BREAK-048 | `AssertRuleResult` | first fails, second passes |
| `QueryClauseKeywordJoinTests.EachKeywordGapIsJoined` (24 rows: every clause, both sides of each keyword, `ascending`/`descending`, `join … into`, `let⏎n`, `descending⏎,`) | FMT-BREAK-048 | `AssertRuleResult` | fails |
| `QueryClauseKeywordJoinTests.GapsNextToNoKeywordOfTheirClauseKeepTheirLineBreak` (`orderby n⏎, -n`, `select x⏎into z`, `from int⏎y`, between clauses), `GapBetweenTwoClausesOfANestedQueryKeepsItsLineBreak` | FMT-BREAK-048 | `AssertLineBreakIsKept` | passes |
| `QueryClauseKeywordJoinTests.GapBehindFromOfANestedQueryIsJoined`, `KeywordGapOfAQueryInsideAListElementIsJoined` | FMT-BREAK-048 | `AssertRuleResult` | first fails, second passes (FMT-BREAK-015 already joins inside a list element) |
| `RelationalPatternJoinTests.SpecExampleValueJoinsItsOperator`, `ValueJoinsItsOperatorWhereverThePatternStands` (all four operators, behind `not`, behind `and`, blank line, list element), `ValueOfARelationalPatternInACaseLabelJoinsItsOperator` | FMT-BREAK-049 | `AssertRuleResult` | fail, except the list-element row |
| `RelationalPatternJoinTests.ValueJoinsItsOperatorInsideAnEnclosingPattern` (property, positional, list pattern; asserts the joined `> 0` and stability only, because the multi-line layout of the enclosing pattern is decided by other requirements and FMT-BREAK-049 says nothing about it) | FMT-BREAK-049 | `FormatterPass.Format` + `AssertSupported` | fails |
| `RelationalPatternJoinTests.OperatorOfARelationalExpressionIsLaidOutAsABinaryOperator` (`x >⏎1` → FMT-BREAK-017) | FMT-BREAK-049 | `AssertRuleResult` | passes |
| `PrefixOperatorJoinTests.SpecExampleOperandJoinsItsOperator`, `EachPrefixOperatorJoinsItsOperand`, `AddressOfAndIndirectionJoinTheirOperand`, `OperandJoinsItsOperatorWhereverTheExpressionStands`, `OperandOfAReturnedPrefixExpressionJoinsItsOperator` | FMT-BREAK-050 | `AssertRuleResult` | fail, except the list-element row "Argument" |
| `PrefixOperatorJoinTests.JoinWritesTheMinimalSeparator` (`- -x`, `+ +x`, `- --x`, `+ ++x`, `!!b`, two nested joins) | FMT-BREAK-050 | `AssertRuleResult` | fails |
| `PrefixOperatorJoinTests.BinaryOperatorSpelledLikeAPrefixOperatorIsLaidOutAsABinaryOperator` | FMT-BREAK-050 | `AssertRuleResult` | passes |
| `StatementSemicolonJoinTests.SpecExampleSemicolonJoinsTheLineInFrontOfIt`, `SpecExampleEmptyStatementKeepsItsLineWhileReturnJoins` | FMT-BREAK-051 | `AssertRuleResult` | fails |
| `StatementSemicolonJoinTests.SpecExampleSemicolonBehindAConditionalGroupKeepsItsLine` (default build), `SemicolonBehindAnActiveConditionalGroupKeepsItsLine` (DEBUG defined), `SemicolonBehindAPragmaPairKeepsItsLine` | FMT-BREAK-051 | `AssertRuleResult`; `AssertSupported` + `AssertLineBreakIsKept` | passes (pins the kept side) |
| `StatementSemicolonJoinTests.SemicolonOfEveryStatementJoins` (expression, assignment, local, `using` declaration, `return` without a value, `throw`, rethrow, `break`, `continue`, `do`, across a blank line, lambda `};`, initializer `};`), `SemicolonOfYieldAndReturnStatementsJoins`, `SemicolonOfGotoStatementsInsideASwitchSectionJoins`, `SemicolonOfATopLevelStatementJoins` | FMT-BREAK-051 | `AssertRuleResult` | fails |
| `StatementSemicolonJoinTests.SemicolonOfAConvertedExpressionBodyJoinsTheCreatedStatement` (method and local function) | FMT-BREAK-051 | `AssertRuleResult` | fails |
| `StatementSemicolonJoinTests.SemicolonOfAnEmbeddedEmptyStatementKeepsItsLine` (`while`, `for`, `foreach`, `lock`, label), `SemicolonOfAForHeaderIsNotAStatementsSemicolon` | FMT-BREAK-051 | `AssertLineBreakIsKept` | passes |
| `QueryClauseAlignmentTests.SpecExampleQueryClausesAlignWithTheQuerysFirstToken` (rewritten to the new FMT-INDENT-035 example), `LinesInsideAClauseAreContinuationLinesOfTheClause` (`group x⏎by x` replaced by `group x by ( // c⏎x)`) | FMT-INDENT-035; FMT-INDENT-035, FMT-INDENT-034 | `AssertRuleResult` | passes |
| `UnsupportedUnownedGapCommentTests` (new file; the FMT-UNSUP-017 matrix of all four issues, listed once here) | | | |
| `SpecExampleAGapOfEachNewJoinIsUnsupported` (location line 4, column 19), `EachCommentOfTheSpecExampleAloneIsUnsupported` (c2 to c9 alone) | FMT-UNSUP-017 | `AssertUnsupportedFor` + location | fails |
| `TableExamplesAreUnsupported` (every refused example of the new rows), `CommentBehindAnUnsafePrefixOperatorIsUnsupported`, `NameGapsOutsideAMethodAreUnsupported` | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `EveryCommentAndDirectiveInEachGapIsUnsupported` (8 gaps × 6 comments and 4 directives), `DocumentationCommentInEachGapIsUnsupportedInEveryDocumentationMode` (3 comments × None/Parse/Diagnose), `ConditionalGroupInEachGapIsUnsupportedInEveryBuild` | FMT-UNSUP-017 | `AssertUnsupportedFor` (DynamicData) | fails |
| `CommentInFrontOfTheSemicolonOfEveryStatementIsUnsupported` (11 statement kinds × 6 comments), `DocumentationCommentInFrontOfTheSemicolonOfAStatementIsUnsupported` | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `DirectiveInFrontOfTheSemicolonOfAStatementIsSupported` (pragma, empty group, group with disabled text, both builds; 12B) | FMT-UNSUP-017 | `AssertSupported` | passes |
| `SpecExampleCommentInFrontOfTheSemicolonOfAnExpressionBodyIsUnsupported` (line 3, column 18), `CommentInFrontOfTheSemicolonOfAConvertedExpressionBodyIsUnsupported` (method, two comments, comment line, constructor, finalizer, operator, conversion operator), `DocumentationCommentInFrontOfTheSemicolonOfAnExpressionBodyIsUnsupported` | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `CommentInFrontOfTheSemicolonOfALocalFunctionGivesTheStatementsReason` | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `SpecExampleKeptBodiesAndADirectiveInFrontOfTheSemicolonAreSupported` (property, indexer, accessors kept; method group travels; 13A', 12B) | FMT-UNSUP-017, FMT-STRUCT-007 | `AssertRuleResult` | passes |
| `DirectiveInFrontOfTheSemicolonOfAConvertedExpressionBodyIsSupported` | FMT-UNSUP-017 | `AssertSupported` | passes |
| `SpecExampleCommentsOutsideTheNewGapsAreSupported`, `CommentOutsideTheNewGapsIsSupported` (every place of *These gaps only* next to the new gaps) | FMT-UNSUP-017 | `AssertSupported` | passes |
| `GapOfALocalDeclarationGivesTheReasonOfFmtUnsup004` (`int x = 1 /* c */;`, `System. /* c */ String s`, `int /* c */ [] l` → FMT-UNSUP-004's reason; `new int /* c */ [3]` and `- /* c */ i` inside a value → this requirement's) | FMT-UNSUP-004, FMT-UNSUP-017 | `AssertUnsupportedFor` | the two value rows fail, the three FMT-UNSUP-004 rows pass |
| `CommentNextToATokenOfAnotherRequirementGivesThatReason` (binary `-` and `<` → FMT-UNSUP-011, member-access dot → FMT-UNSUP-016) | FMT-UNSUP-017 | `AssertUnsupportedFor` | passes |
| `FormatDocumentAsyncRefusesTheShape`, `NodeLevelEntryPointsRefuseATargetThatHoldsTheShape` (`FormatNode`, `FormatNodeInDocumentAsync`, `FormatNodeInDocumentWithContextAsync`, the method beside formatted) | FMT-UNSUP-017 | entry points | fails |
| `NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape` (operand, expression without its `;`, right part of a name vs. the prefix expression, statement, qualified name), `FindUnsupportedSyntaxAnswersForABuiltNode` | FMT-UNSUP-003, FMT-UNSUP-017 | `FindUnsupportedSyntax`, `FormatNode` | fails |
| `OutputOfTheNewJoinsIsNotUnsupported` | FMT-UNSUP-005, FMT-UNSUP-017 | format twice, neither refused nor changed | passes (and must keep passing once the joins exist) |
| `UnsupportedJoinedGapCommentTests.CommentBetweenTheKeywordAndTheSemicolonOfAStatementWithoutAnExpressionIsUnsupported` (was `…IsSupported`: `return /* c */;`, `throw /* c */;`) | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `UnsupportedJoinedGapCommentTests.CommentOutsideTheGapsIsSupported`: row "Behind the operand" changed to `Use(await t /* c */);`, row "In front of the in of a foreach statement" removed (now refused, covered above) | FMT-UNSUP-017 | `AssertSupported` | passes |
| `UnsupportedBinaryOperatorCommentTests.CommentBehindIsOfAPatternMatchOrACombinatorGivesTheReasonOfTheJoinedGap`, new row "Relational pattern"; `CommentBehindAPrefixOperatorGivesTheReasonOfTheJoinedGap` (new, rows moved from `CommentOutsideTheShapeIsSupported`) | FMT-UNSUP-011, FMT-UNSUP-017 | `AssertUnsupportedFor` | the moved rows fail |
| `UnsupportedBinaryOperatorCommentTests.SpecExampleCommentsInFrontOfTheOperatorsAreSupported` (`n is > /* c4 */ 1` changed to `n is > 1 /* c4 */ or 3`, see findings), `CommentBehindAPatternOperatorIsSupported` (relational row removed), `OutputOfAFormattedBinaryExpressionIsNotUnsupported` (d5 row now `c = (a &&⏎b /** d5 */);`) | FMT-UNSUP-011; FMT-UNSUP-005, FMT-UNSUP-011 | `AssertSupported`, format twice | passes |
| `UnsupportedLinkOperatorCommentTests.CommentNextToATokenWhoseGapIsJoinedGivesThatGapsReason` (new: `! /* c */ b`, `global:: /* c */`), the rows removed from `CommentNextToATokenThatIsNoLinkOperatorIsSupported` | FMT-UNSUP-015, FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `UnsupportedExpressionBodyArrowCommentTests.CommentOutsideTheGapIsSupported`: row `-/* c */ 1` removed, row "In front of the semicolon" now a property (`int P => 1 /* c */;`) | FMT-UNSUP-012 | `AssertSupported` | passes |
| `UnsupportedAssignmentCommentTests.OutputOfJoinsAroundTheOperatorIsNotUnsupported`, d row now `x = (1 /** d */);` | FMT-UNSUP-005, FMT-UNSUP-020 | format twice | passes |
| `UnsupportedVariableDeclarationTests`: the three "in front of the last token" tests now end the value with an argument list's `)` instead of a prefix operand | FMT-UNSUP-004 | `AssertSupported` | passes |
| `RelationalPatternSpacingTests.CommentBehindTheOperatorIsUnsupported` (was `…KeepsItsPlace`), `FirstCommentBehindOpeningTokenTests.CommentBehindLessThanOperatorIsUnsupported` (was `…GetsBlankLine`) | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `ArgumentContinuationLineAlignmentTests`: tuple element, element access, and type argument tests now hold the comment behind a `(` or `<` instead of behind `-`, `^`, or a name's `.` | FMT-INDENT-013 | `AssertRuleResult` | passes |
| `ExpressionBodiedMethodTests.CommentBeforeSemicolonIsUnsupported`; `ExpressionBodiedAccessorTests` three `…BeforeTheSemicolonOf…IsUnsupported`; `ThrowOperandPrecedenceExpressionBodyTests` two `…BeforeTheSemicolonOfTheThrowIsUnsupported` | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `StructuralTransformRequirementTests.ConvertedBodyJoinsNextLineExpression` (new FMT-STRUCT-006 example `int Get() => 42;`) | FMT-STRUCT-006 | `AssertRuleResult` | passes |
| `PipelineRequirementTests.WrappingInABlockKeepsOwnLineAndTrailingCommentsOnTheirLines` (the `42 /* why */;` member removed) | FMT-PIPE-013 | `AssertRuleResult` | passes |
| `StrandedDocumentationTokenSpacingTests` (11 tests), `StrandedDocumentationLineStartTests` (4), `HorizontalSpacingRewriterTests` (2): the stray-`///` terminator inputs moved from `return 1 /// stray⏎;` to an expression-bodied property (FMT-DOC-003, FMT-SPACE-001 examples); the spec example test uses FMT-SPACE-001's `delegate void D()    /// stray⏎;` | existing tags kept | `AssertRuleResult` | passes |
| `IdempotencyTests.ExpressionBodiedCommentIsIdempotent`: the member `LeadingSemicolonComment() => 42⏎// keep me⏎;` removed from the fixture, which otherwise refuses the whole file and passes trivially | FMT-PIPE-004 | idempotency | passes |
| RH3202 `VerifySpecExampleNoFixIsOfferedForACommentInFrontOfTheSemicolon`; RH3203, RH3205, RH3206, RH3208 `VerifyNoFixIsOfferedForACommentInFrontOfTheSemicolon`; RH3207 `VerifyNoFixIsOfferedForACommentBetweenTheExpressionAndTheSemicolon` (was `FixKeepsACommentBetweenTheExpressionAndTheSemicolon`) | SHARED-BODY-001, SHARED-FIX-010, FMT-UNSUP-017 | `VerifyNoCodeFixIsOffered` (LF and CRLF where data rows) | fails |
| RH5403 `VerifyFixJoinsTheNewGapsOfTheStatementsHeader` (change-doc example, 3 diagnostics) | FMT-BREAK-041, FMT-BREAK-049, FMT-BREAK-051 | `Verify(source, fixed, …)` | fails |
| RH5403 `VerifyNoFixIsOfferedForACommentInFrontOfTheSemicolonOfADoStatement` (change-doc example) | SHARED-FIX-010, FMT-UNSUP-017 | `VerifyNoCodeFixIsOffered` | fails |
| RH6003 `VerifyJoinedSemicolonStaysAnalyzerClean` (was `VerifyContinuationLineSemicolonStaysAnalyzerClean`; `int value = 1⏎;` now joins) | FMT-BREAK-051 | `VerifyFormatter(source, fixed)` | fails |

Retired by decision 5 (inputs no entry point passes any more; refusal covered above): `ExpressionBodiedTransformTests.PreservesCommentLeadingSemicolonIn{Method,Constructor,Operator,Conversion,Finalizer}`, `ExpressionBodiedLocalFunctionTransformTests.PreservesCommentLeadingSemicolonInLocalFunction`, `PipelineRequirementTests.ConvertedExpressionBodyKeepsTheSpaceBetweenTwoTrailingComments`, `PipelineRequirementTests.EveryConvertedExpressionBodyKindKeepsItsTrailingComment`. Removed as covered by the new join: `ContinuationJoinTests.StatementWithoutAnExpressionKeepsTheLineBreakInFrontOfItsSemicolon` (now `StatementSemicolonJoinTests`), and the duplicate `StrandedDocumentationTokenSpacingTests.KeepsTerminatorIndentationBelowStrayDocumentationCommentBehindReturnExpression`.

Checked and left unchanged: `RH3001NotOperatorShouldNotBeUsedAnalyzerTests.FixIsNotOfferedAcrossDirectiveAndDisabledText` (still no fix); `ExpressionBodiedTransformTests.KeepsCommentLeadingSemicolonInIndexer` and `PreservesDirectiveLeadingSemicolonInMethod` (callers still reach them, 13A', 12B); the FMT-STRUCT-007 and FMT-STRUCT-024 group tests and `ContinuationLineIndentationTests.SemicolonBehindAConditionalGroupIsAContinuationLine` (12B keeps them).

## thoenissen/Reihitsu#1905

Join: FMT-BREAK-052 (a name's `.` or `::`). Refusal: the FMT-UNSUP-017 name row (in `UnsupportedUnownedGapCommentTests` above).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NameSeparatorJoinTests.SpecExampleEveryNameIsJoined` (using directives reordered by their joined names) | FMT-BREAK-052 | `AssertRuleResult` | fails |
| `NameSeparatorJoinTests.NameIsJoinedWhereverItStands` (local type, `sizeof`, array creation, three separators, `global::` and a dot, blank line, in front of the dot, both sides, list element) | FMT-BREAK-052 | `AssertRuleResult` | fail, except the list-element row, which FMT-BREAK-015 already joins |
| `NameSeparatorJoinTests.NamesOfDeclarationsAreJoined` (file-scoped namespace, explicit property, indexer, event, generic interface, return type), `ExplicitInterfaceSpecifierOfAnOperatorIsJoined` | FMT-BREAK-052 | `AssertRuleResult` | fails |
| `BaseListContinuationAlignmentTests` (first two tests are the new FMT-INDENT-013 examples with `IEquatable< // c⏎B>`, the rest moved from `System. // c` to `System.IEquatable< // c⏎X>`) | FMT-INDENT-013 | `AssertRuleResult` | passes |
| `ContinuationLineIndentationTests.SpecExampleLinesACommentKeepsInsideABaseListOrATypeArgumentListAreContinuationLines` (new FMT-INDENT-034 example) | FMT-INDENT-034 | `AssertRuleResult` | passes |
| `ParameterContinuationLineAlignmentTests.LineCommentInsideAQualifiedParameterTypeIsUnsupported`; `MultiLineCommentGapSpacingTests.MultiLineCommentBehindTheDotOfAQualified{ParameterType,Constraint}IsUnsupported` | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `UnsupportedLinkDotNameCommentTests.SpecExampleCommentsOutsideTheDotToNameGapsAreSupported`, `OutputOfTheOtherSideExampleIsNotUnsupported` (new FMT-UNSUP-016 example `System.IDisposable // c1`) | FMT-UNSUP-016; FMT-UNSUP-005, FMT-UNSUP-016 | `AssertSupported`, format twice | passes |
| `UnsupportedLinkDotNameCommentTests.CommentBehindTheSeparatorOfANameGivesTheNameSeparatorReason`, `CommentBehindTheDotOfAQualifiedNameGivesTheNameSeparatorReason` (rows moved out of the two `…IsSupported` tests); `CommentBehindADotThatIsNoLinkIsSupported` keeps `->` and `..` | FMT-UNSUP-016, FMT-UNSUP-017 | `AssertUnsupportedFor`; `AssertSupported` | moved rows fail; the rest passes |
| `UsingDirectiveCommentTextTests.PragmaInFrontOfTheDotOfADirectivesNameIsUnsupported`, `ConditionalGroupOpenedInFrontOfTheDotOfADirectivesNameIsUnsupported`; `UsingDirectiveNameValueTests.CommentBetweenTheTokensOfADirectivesNameIsUnsupported` | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `UnsupportedNameEqualsCommentTests`, row "Inside the alias's target behind its first token" now "Behind the alias's target" (`using Text = System.Text /* c */;`) | FMT-UNSUP-022 | `AssertSupported` | passes |
| `UnsupportedUnownedGapCommentTests.SpecExampleDirectiveBetweenThePartsOfANameIsUnsupportedInEveryBuild` (line 2, column 1, `NET` defined and not) | FMT-UNSUP-017 | `AssertUnsupportedFor` + location | fails |
| RH5419 `VerifyFixJoinsALineBreakBetweenAnExplicitInterfaceNameAndThis` (`int I.⏎this[…]` now fixed) | RH5419-004, FMT-BREAK-052 | `Verify` (LF, CRLF) | fails |
| RH5419 `VerifyFixIsWithheldForALineBreakBetweenTheTypeAndAnExplicitInterfaceName` (was `…BetweenAnExplicitInterfaceNameAndThis`; now `int⏎I.this`) | RH5419-004 | `VerifyNoCodeFixIsOffered` | passes |
| RH5404 `VerifyNoFixIsOfferedForACommentBehindTheDotOfAQualifiedName` (change-doc example) | SHARED-FIX-010, FMT-UNSUP-017 | `VerifyNoCodeFixIsOffered` | fails |

## thoenissen/Reihitsu#1875

Join: FMT-BREAK-053 (postfix `++`/`--`). Refusal: the postfix row (in `UnsupportedUnownedGapCommentTests`).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `PostfixOperatorJoinTests.SpecExampleOperatorJoinsItsOperand` (argument list judged as one line, collection expression keeps one element per line) | FMT-BREAK-053 | `AssertRuleResult` | fails |
| `PostfixOperatorJoinTests.OperatorJoinsItsOperandWhereverTheExpressionStands` (both operators, blank line, argument, element access, interpolation hole, lambda, conditional branch, next to a prefix `++`), `OperatorInTheIncrementorOfAForHeaderJoinsItsOperand` | FMT-BREAK-053 | `AssertRuleResult` | fails |
| RH5102 `VerifyFixJoinsAPostfixOperatorAndPutsTheListOnOneLine` (change-doc example) | FMT-BREAK-053 | `Verify` | fails |

## thoenissen/Reihitsu#1876

Joins: FMT-BREAK-054 (array rank specifier) and the `stackalloc` row of FMT-BREAK-041. Refusals: the rank and `stackalloc` rows (in `UnsupportedUnownedGapCommentTests`).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ArrayRankSpecifierJoinTests.SpecExampleRankSpecifierJoinsTheTokenInFrontOfIt` | FMT-BREAK-054 | `AssertRuleResult` | fails |
| `ArrayRankSpecifierJoinTests.RankSpecifierJoinsWhereverTheArrayTypeStands` (`stackalloc int⏎[3]`, local type, `default`, declaration pattern, type argument, nullable element, multi-dimensional, blank line, list element), `RankSpecifierOfAParameterAndAReturnTypeJoins` | FMT-BREAK-054 | `AssertRuleResult` | fail, except the type-argument and list-element rows, which FMT-BREAK-015 already joins |
| `ContinuationJoinTests.EachGapIsJoined`, new rows `stackalloc⏎int[3]`, `stackalloc⏎[] { 1 }`, across a blank line | FMT-BREAK-041 | `AssertRuleResult` | fails |
| `UnsupportedAttachedPartCommentTests.CommentInFrontOfABracketBehindNewOrIsGivesTheReasonOfTheJoinedGap`, new rows "Array rank specifier" and "Implicit stackalloc array creation" (moved out of `CommentInFrontOfATokenThatStartsNoSuchPartIsSupported`) | FMT-UNSUP-014, FMT-UNSUP-017 | `AssertUnsupportedFor` | the new rows fail |

## Whole run

### Not covered, and why

- **Fix All for the new fixes.** RH5403's change-doc example has three diagnostics in one document, and `Verify` on `BatchCodeFixTestsBase` runs Fix All over them. The other fix tests are no-fix cases, so they have nothing to apply.
- **A test through a public entry point per throw site of `SyntaxNotSupportedException`.** The change adds no throw site. The refusals come from precheck reasons, and every entry point is tested in `UnsupportedUnownedGapCommentTests`.
- **CLI output of the new reasons.** The CLI prints `UnsupportedSyntax.Reason` verbatim, and the reason texts are pinned verbatim in `FormatterTestsBase`. One shared symbol reaches the CLI: `FormatCommandHandler` reads `result.Unsupported.Reason` (`rg -n "Unsupported.Reason" src/Reihitsu.Cli`). No CLI test per reason.
- **Variance `in`, a pointer type `int /* c */ *`, a nullable `int /* c */ ?`.** These are not in the table (follow-up candidate 5 of `00-lead.md`), and no requirement says what other requirement decides them. I did not pin today's outcome.
- **FC-033 sibling shapes for analyzers that do not format.** RH7201, RH7203, and RH7207 have spec examples with `System/* x */.Linq`. Their tests did not fail in the prototype sanity run, so their fixes do not run the formatter on that node. No test was changed.
- **RH3209 `DelimitedCommentTrailingTheExpressionStaysBehindIt`, property B (`get { return _value /* d */; }` → `B => _value /* d */;`).** Left unchanged, as SHARED-GETONLY-003's example states. See finding 5.

### Findings for the lead (spec text that contradicts the accepted decisions or itself)

1. `sdd/specs/formatter/unsupported-syntax.md:706`, FMT-UNSUP-011's other-side example: `var w = n is > /* c4 */ 1 or 3;` is now refused by FMT-UNSUP-017's relational row. The test `SpecExampleCommentsInFrontOfTheOperatorsAreSupported` now uses `n is > 1 /* c4 */ or 3`, so the example needs the same change.
2. FMT-UNSUP-017's *These gaps only* names `await t /* c */;` as outside the gaps. It is an expression statement whose `;` has a comment in front of it, which the statement row refuses (`M() /* c */;`). The test row now uses `Use(await t /* c */);`.
3. `sdd/specs/formatter/pipeline.md:559`, FMT-PIPE-013's example `int Get() => 42 /* why */;` → `return 42 /* why */;` is now refused (10A). I removed the member from the test. The example still shows it.
4. `sdd/specs/shared/expression-body-conversion.md` about line 201, the RH3207 example `Release()|} /* why */;` is "fixed". After decision 10 it is reported with no fix offered. The test now asserts no fix.
5. `sdd/specs/shared/get-only-expression-bodies.md:178`, SHARED-GETONLY-003 example B: the source holds `return _value /* d */;`, a comment in front of a statement's `;`. The node the fix formats is the new property `B => _value /* d */;`, which holds no refused gap, so by SHARED-FIX-010 ("whose formatted node holds one") the fix stays offered, as the example says. The test is unchanged on that basis. The prototype withheld this fix. The lead or implementer decides whether the fix checks the original node or the created one, and the example or the test follows.
6. FMT-STRUCT-012 still lists "before the statement's semicolon" as trivia that keeps an accessor's block. A comment there is now refused before the phase runs, and a directive there is the only case left.
7. RH5419-004 names "a line break … between the type, an explicit interface name, and `this`" as kept. `I.⏎this` now joins (FMT-BREAK-052), so only type → interface name stays. The tests follow the join.
8. SHARED-USING-004, `using-directive-ordering.md:127`, cites `System/* x */.IO` as a name with a comment between its tokens that keeps its group. SHARED-USING-009's example (`using System⏎#pragma warning disable CS0105⏎.Text;`) still says the formatter leaves the block unchanged, which stays true, but it is now a refusal under FMT-UNSUP-017. The formatter tests for both are now refusals.
9. FMT-BREAK-048's example contradicts its own *Inside one clause* bullet. The input `group y⏎by y⏎into⏎z` has its output as `group y by y into z`. But `y⏎into` lies between the `group` clause and the query continuation, and by the bullet it keeps its line break (as `select x⏎into z` does in the other-side example). Only `into⏎z` is a keyword gap. `QueryClauseKeywordJoinTests.SpecExampleEveryKeywordGapIsJoined` follows the example as written, and the prototype gave `group y by y⏎into z`. The spec author needs to fix either the example or the bullet before the implementer starts.

### Sanity run on the throw-away prototype

This run is not a source of expected values. Every new and rewritten test passed on the prototype except three. The first is finding 9. The second is the two deconstruction rows of the `foreach` `in` join: the prototype wrote `(a, b)in`, and the FMT-BREAK-041 example demands `(a, b) in`. The third is RH3209 property B (finding 5). Two expected values were wrong on my side, and the prototype surfaced them. I checked both against today's layout on `main` for the already-joined input and fixed them: a lambda block's braces align under the lambda (`Action f = () =>⏎                   {`), and a label keeps the statement column (`        End:`).

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks|FullyQualifiedName~UnsupportedUnownedGapCommentTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Unit.Precheck|FullyQualifiedName~UsingDirective|FullyQualifiedName~QueryClauseAlignmentTests|FullyQualifiedName~ArgumentContinuationLineAlignmentTests|FullyQualifiedName~BaseListContinuationAlignmentTests|FullyQualifiedName~ExpressionBodied|FullyQualifiedName~StrandedDocumentation|FullyQualifiedName~RelationalPatternSpacingTests|FullyQualifiedName~FirstCommentBehindOpeningTokenTests|FullyQualifiedName~IdempotencyTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH320|FullyQualifiedName~RH5102|FullyQualifiedName~RH5403|FullyQualifiedName~RH5404|FullyQualifiedName~RH5419|FullyQualifiedName~RH6003"
scripts/test.sh --project formatter
scripts/test.sh --project analyzer
```

### Follow-up candidates

- Lead candidates 1 to 8 stand as `00-lead.md` lists them; the tests pin today's line break for candidate 1 (`foreach (var⏎y in a)`).
- The spec findings 1 to 9 above belong to this run's spec, not to a follow-up, unless the lead decides otherwise.
