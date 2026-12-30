Role: test implementer
Commit: bb65521 (tests and handover committed on top)
Verdict: tests written

## Tests

`B` = `Regression/Structural/EmbeddedStatementBraceTests` (new), `L` = `Regression/LineBreaks/EmbeddedStatementLineBreakTests` (rewritten to the bodies that stay unbraced), `S` = `Unit/StructuralTransforms/StructuralTransformSeparatorTests`, `N` = `Regression/LineBreaks/NonVerbatimInterpolationLineBreakTests`; all in `Reihitsu.Formatter.Test`. *AR* = `AssertRuleResult` (LF and CRLF, second pass, phase stability, tree round trip). "red" = fails now, only because the braces are missing; "green" = passes now and must stay green.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| B.`BodyOfEachStatementIsBraced`, `BodyThatIsAnIfALoopOrAnEmptyStatementIsBraced`, `LoopInAnElseAndIfWithAnElseInALoopAreBraced`, `BodyOfALoopBehindALabelIsBraced` (spec examples) | FMT-STRUCT-001 | AR | red |
| B.`BodyOfEveryOwnerKindAndOfNestedOwnersIsBraced`, `BodyThatTakesABlockItselfIsBraced`, `EmptyStatementAsABodyIsBracedAndKeepsItsSemicolon`, `BodyThatSpansLinesIsBraced`, `BodyBelowItsHeaderIsBracedAndAWrittenBlockStays`, `StatementBehindTheBracesOfALoopIsSeparatedByABlankLine`, `BodyBehindSeveralLabelsAndANestedUsingBehindALabelAreBraced`, `BodyInALambdaAndAnAnonymousMethodBlockIsBraced`, `BodyOfATopLevelStatementIsBraced`, `BodyInALambdaBlockInsideAnInterpolationIsBracedFromCSharp11` | FMT-STRUCT-001 (FC-002, FC-003, FC-016, FC-027) | AR | red |
| B.`LoopInASwitchSectionBracesTheSwitch` (spec example) | FMT-STRUCT-001, FMT-SWITCH-003 (FC-012) | AR | red |
| B.`CommentsOfAForeachAndADoBodyStayWithTheirStatements`, `DocumentationCommentBehindTheBodyOfADoStaysBehindTheBody` (spec examples) | FMT-STRUCT-002 | AR | red |
| B.`CommentBehindAHeaderStaysBehindTheHeader` | FMT-STRUCT-002, FMT-BREAK-036 (FC-021) | AR | red |
| B.`DocumentationCommentBehindAHeaderStaysThereWhenNotParsed` (mode `None`, kept characterization), `CommentsAboveABodyMoveIntoTheBlock`, `CommentBehindABodyStaysBehindTheBody`, `CommentAboveTheWhileOfADoStaysOutsideTheBlock` | FMT-STRUCT-002 (FC-004, FC-021) | AR | red |
| B.`NestedInsertedBracesOfDifferentKindsAreLaidOut`, `NestedInsertedBracesAtTheEndOfTheFileAreLaidOut` | FMT-STRUCT-001, FMT-STRUCT-026 | AR | red |
| B.`DirectiveBehindABodyStaysBehindTheInsertedBrace`, `InnerBodyBehindADirectiveStaysUnbracedInsideABracedOne`, `GroupThatHoldsTheHeadOfADoDoesNotBlockItsBraces` | FMT-STRUCT-003, FMT-STRUCT-026 (FC-005, FC-020) | AR | red |
| B.`LoopBodiesNextToDirectivesAreBracedOnlyWhereTheGroupAllowsIt`, `LoopBodyInWhichAGroupOfTheHeaderEndsIsNotBraced` (spec examples) | FMT-STRUCT-003 | AR | red (their braced loops) |
| B.`IfBodyInWhichAGroupOfTheConditionEndsIsNotBraced`, `GroupThatEndsBetweenTheHeaderAndTheBodyKeepsTheBodyUnbraced` | FMT-STRUCT-003 | AR | green |
| L.`BodyWithAGroupThatEndsBehindItStartsItsOwnLine`, `BodyInWhichAGroupOfTheHeaderEndsStartsItsOwnLine`, `UnbracedBodyBehindALabelStandsOneLevelDeeperThanTheLabel` (spec examples), `UnbracedBodyOfEveryOtherOwnerStartsItsOwnLine`, `UnbracedBodyBehindADirectiveKeepsItsLine` | FMT-BREAK-073 | AR | green |
| L.`UnbracedBodyOnlyMovesWhenItSharesTheLineOnWhichTheHeaderEnds` (spec example) | FMT-BREAK-073 | AR | red (its braced loop) |
| L.`WhileOfADoWithAnUnbracedBodyStartsItsOwnLine`, `WhileOfADoWhoseBodyEndsAGroupInFrontOfTheDoStartsItsOwnLine` (spec examples) | FMT-BREAK-073, FMT-BREAK-074 | AR | green |
| L.`WhileOfADoThatStartsItsLineKeepsItsLine` (spec example) | FMT-BREAK-074 | AR | red (its braced `do`) |
| L.`UnbracedBodiesOnTheirOwnLinesAreIndentedOneLevelDeeperThanTheirOwner` (spec example) | FMT-INDENT-004 | AR | green |
| S.`InsertedCloseBraceInFrontOfTheWhileOfADoIsFollowedByNoLineBreak`, `InsertedCloseBraceInFrontOfACommentLeadingTheWhileOfADoIsFollowedByALineBreak`, `NestedInsertedCloseBracesOfDifferentKindsBreakOnlyBehindTheOuterBrace` | FMT-STRUCT-026 | phase output | red (`InvalidCastException`: the body is no `BlockSyntax` yet) |
| S.`TokensCreatedForBracedLoopBodiesCarryNoElasticTrivia` | FMT-STRUCT-026 | phase output | green (nothing inserted yet) |
| N.`SpecExampleBracesALoopBodyOnlyInAnInterpolationWithoutDocumentationCommentInCSharp10`, `NestedLoopBodiesInInterpolationGetBracesOnTheirLineInCSharp10`, `DoBodyInInterpolationGetsBracesOnItsLineInCSharp10`, `UsingStatementInInterpolationGetsBracesOnItsLineInCSharp10` (changed) | FMT-BREAK-044 | AR, C# 10 | red |
| N.`LoopBodyFollowedByDocumentationCommentInInterpolationStaysUnbracedInCSharp10`, `DoBodyInInterpolationWithDocumentationCommentStaysUnbracedInCSharp10`, `LoopBodyInInterpolationWithDocumentationCommentElsewhereStaysUnbracedInCSharp10` | FMT-BREAK-044 | AR, C# 10 | green |
| `BlockStatementHeadCommentTests.SpecExampleKeepsTheCommentBehindFixedAndDoAlsoWithInsertedBraces` (new); `SpecExampleKeepsEveryHeadCommentBehindItsHead`, `LineCommentBehindIfConditionInLoopBodyStays` (changed; the latter is also the FMT-PIPE-026 example's output) | FMT-BREAK-036 | AR | red |
| `ReihitsuFormatterDetachedRootTests.LabeledLoopTargetGetsBracesAroundItsBodyUnderTheLabel` | FMT-PIPE-041, FMT-STRUCT-001 (FC-028) | `FormatNodeInDocumentAsync` | red |
| `ReihitsuFormatterDetachedRootTests.FormatNodeOnALoopBracesItsBody` | FMT-STRUCT-001 (FC-028) | `FormatNode` | red |
| `ReihitsuFormatterLayoutOnlyModeTests.UnbracedBodiesInsideAKeptPartStayAsWritten` | FMT-PIPE-035 | layout-only mode | green |
| `LongExpressionCostTests.LoopsNestedInUnbracedBodiesCostAboutAsMuchAsNestedIfStatements` (200 levels) | FMT-STRUCT-001 (FC-046) | cost against nested `if` | green; category `Cost` |
| Analyzer `RH5102…AnalyzerTests.FixBracesTheBodyOfALoopInALambdaThatCannotKeepItsLines` (change doc item 8) | FMT-PIPE-035, FMT-STRUCT-001 | `VerifyCodeFixWithEndOfLine` | red |
| Analyzer `RH5205…AnalyzerTests.VerifyFixBracesTheBodyOfALoopInTheLambdaBlock` (changed and renamed; change doc item 8) | FMT-STRUCT-001 | `VerifyCodeFixWithEndOfLine` | red |
| Analyzer `RH5204…FormatterTests.VerifyFormatterBracesEmbeddedStatementsAndLeavesThemUnreported` | FMT-STRUCT-001 (FC-013) | `VerifyFormatter` | red |

Existing tests changed, by reason:

- Expected value gets the braces (all red): `ChainedContinuationKeywordTests.UnbracedDoWhileBodyIsBracedAndWhileStartsItsOwnLine` (renamed; FMT-STRUCT-001 instead of FMT-BREAK-073 and FMT-BREAK-074), `StatementSemicolonJoinTests.SemicolonOfAnEmbeddedEmptyStatementKeepsItsLine` (FMT-BREAK-051; now exact output; its label row, green, is a test of its own, `SemicolonOfALabeledEmptyStatementKeepsItsLine`), `HorizontalSpacingRequirementTests.OneSpaceAfterEachOfNestedFixedKeywords` (FMT-SPACE-012), `LabelColonSpacingTests.StatementOfEveryKindBehindALabeledStatementGetsOneSpace` (FMT-SPACE-042) and `SemicolonThatDoesNotFollowALabelsColonGetsNoSpace` (FMT-SPACE-004, FMT-STRUCT-001 instead of FMT-BREAK-073), `CodeBehindCommentClosingLineTests.CreatedClosingBraceInsideAnotherStatementStartsTheLineBelowTheComment` (FMT-STRUCT-026, FMT-UNSUP-005; two new rows with the comment behind the loop's own body), `DocumentationCommentThatDocumentsNothingLineBreakTests.CommentNextToABracedBodyStaysOnItsLine` (renamed; FMT-STRUCT-002 instead of FMT-BREAK-073 and FMT-BREAK-074), `DocumentationCommentThatDocumentsNothingTests.CodeBehindTheCommentStartsANewLine` (FMT-DOC-014).
- The test is about an unbraced body, so a `#pragma` now keeps the body unbraced (all green): `IndentationTests.Unbraced*` (9) and `ScopeIndentationTests.Unbraced*` (2) for FMT-INDENT-004, the latter including its first spec example; `RH5011…FormatterTests.VerifyFormatterKeepsBreakDirectlyAboveDoStatementFooterAndAnalyzerReportsNothing` (RH5011-008) and `VerifyFormatterKeepsLabeledBreakStatementsAndAnalyzerReportsNothing` (SHARED-DIAG-010); `RH5204…FormatterTests.VerifyFormatterKeepsEmbeddedStatementsOnTheirOwnLinesUnreported` (no tag).
- Comment only: the fixture of `IdempotencyTests.UnbracedEmbeddedStatementIsIdempotent`.

Expected values come from the spec and change doc examples, copied from the files. The others follow from the requirements and were checked by formatting the input with the braces written by hand on this commit; every expected whole-document text of the changed formatter tests is a fixed point of today's formatter. No patched copy was used. The C# 10 outputs of the nested loop and the `do` are those of `03-skeptic.md`, *Interpolation, C# 10*.

Observed: 57 of 660 selected formatter tests and 5 of 23 selected analyzer tests fail, all listed as red above. Architecture tests: 368 passed.

## How existing outputs were searched

A Roslyn scan outside the repository parsed every string literal of `tests/` (201 literals with an unbraced body of one of the seven statements) and listed the body and the test. Left as they are, because their output does not change:

- `LayoutComputerTests.ComputeHandlesUnbraced*`: call the layout computer, no transform.
- `ReihitsuFormatterDetachedRootTests.FormatNodeOnEmbeddedStatementOfLoopPlacesItOneLevelDeeper`, `EmbeddedIfOfALoopBehindALabelGetsItsBracesUnderItsKeyword`: the loop is outside the target.
- `RH5403…` tests with a loop (header outside the target, or the loop in a kept part), and `RH5405…VerifyFixKeepsTheTrailingCommentOfAnIfConditionInALoopBody`: 4A, and change doc item 8.
- `RH5103…`, `RH5104…`, `RH5204…`: their fixes do not call the formatter.
- `DocumentationCommentOrdinaryTwinTests`, `ElseKeywordClosingBraceAuditFanOutTests`, `PhaseLineBreakOwnershipTests`, `PipelineInvariantTests`, `UnsupportedCommentClosingLineCodeTests.CodeBelowTheClosingLineIsSupported`: compare passes, phases, or twins, not a pinned layout. Not run here except as the implementer's guard: run them after the change.

## Not covered, and why

- A code fix per ID of change doc item 8: every one reaches the same `ControlFlowBraceTransform` through the formatter's entry points; RH5205 (all of its code formatted) and RH5102 (a part that cannot keep its lines) are the two ways item 8 names, and the kept part is the third.
- Fix All: no provider changes; the batch base of RH5205 and RH5102 already asserts it.
- RH5405 and RH5406 do not report these bodies: pinned by `VerifyBodiesOfLoopAndResourceStatementsAreNotChecked`, `VerifyBodiesOfIfElseIfAndElseAreCheckedButNotLoopBodies`, and `VerifyMultiLineLoopBodyIsNotChecked`.
- RH3102's fix on the braced `;`: RH3102-003 is unchanged and its tests cover an empty statement in a block.
- FMT-PIPE-026 example: input in `PhaseLineBreakOwnershipTests`, output in `BlockStatementHeadCommentTests`. FMT-PIPE-013 and SHARED-BRACE-001 are clarified only.
- A comment over several lines with code behind its last line: refused before and after (FMT-UNSUP-026), pinned by `UnsupportedCommentClosingLineCodeTests`.
- FC-006, FC-018, FC-022 to FC-026, FC-029, FC-036, FC-045: no token rewrite, name, literal, member, pair, or type is involved. FC-038 to FC-043: no shape is declared unsupported.
- The 1000-level nesting of `03-skeptic.md`: the cost test uses 200 levels, since the indentation of the output alone grows with the square of the depth and the control has the same lines.

## Commands

Prefix as in `squad/README.md` (timing log).

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~EmbeddedStatement|FullyQualifiedName~IndentationTests|FullyQualifiedName~BlockStatementHeadComment|FullyQualifiedName~ChainedContinuationKeyword|FullyQualifiedName~NonVerbatimInterpolation|FullyQualifiedName~StatementSemicolonJoin|FullyQualifiedName~HorizontalSpacingRequirement|FullyQualifiedName~LabelColonSpacing|FullyQualifiedName~CodeBehindCommentClosingLine|FullyQualifiedName~IdempotencyTests.Unbraced|FullyQualifiedName~DocumentationCommentThatDocumentsNothing|FullyQualifiedName~LayoutOnlyModeTests|FullyQualifiedName~DetachedRootTests|FullyQualifiedName~StructuralTransformSeparatorTests"`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5011BreakStatementsShouldBeFollowedByABlankLineFormatter|FullyQualifiedName~RH5204IndentationMustUseFourSpacesPerScopeLevelFormatter|FullyQualifiedName~FixBracesTheBodyOfALoop"`
- `scripts/test.sh --project cost --filter "FullyQualifiedName~LoopsNestedInUnbraced"`

## Follow-up candidates

_None._
