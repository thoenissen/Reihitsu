Role: test implementer
Commit: bca4fbe (formatter tests in 8bbfcb9, analyzer tests in 2140947, mode `None` in bca4fbe)
Verdict: tests written

"Red" is what the current code does with the committed tests. Totals: the changed formatter classes 114 red / 850 green, the changed analyzer classes 77 red / 2578 green, architecture 368 green (SHARED-COMMENT-013 is tagged now). I read the message of every red analyzer test: each one is a wrong diagnostic or a wrong fix output, none a compile error or a refusal. The prompt named no cause and no fix.

## Tests

Paths are below `tests/Reihitsu.Formatter.Test` and `tests/Reihitsu.Analyzer.Test`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Regression/DocumentationComments/DocumentationCommentThatDocumentsNothingOnItsOwnLineTests` (new class): the spec examples of FMT-DOC-003, FMT-DOC-014, FMT-BLANK-010 (both), FMT-BLANK-018, and text, alignment, several lines, namespace, end of file | FMT-DOC-003, -005, -008, -014, FMT-BLANK-010, -011, -014, -018, -020, FMT-INDENT-034, SHARED-COMMENT-001 | `AssertRuleResult` (LF, CRLF, second pass) | red, except `BlankLineIsInsertedAboveCommentBelowACommentBehindCode` (green, must stay) |
| `DocumentationCommentOrdinaryTwinTests`: 3 new tests over 30 positions (`OwnLinePositions`), `///` and `/** */` on their own line, `/** */` glued, each with and without blank lines | FMT-DOC-003, -014, FMT-BLANK-010, -018 | ordinary twin | most rows red; the green ones are positions where the parts already agree |
| `BlankLineThatDirectiveNeedsTests.BlankLineBelowCommentThatDocumentsNothingInFrontOfDirectiveStays`, `BlankLinePhaseTests.KeepsBlankLineBelowDocumentationCommentAboveDisabledDeclaration`, `PhaseLineEndingOwnershipTests.DocumentationElementOnTheLastLineKeepsItsText` | FMT-BLANK-010, FMT-DOC-003, FMT-PIPE-019 | as their classes | red |
| `ReihitsuFormatterNodeBlankLineTests.KeepsBlankLineAboveNestedTypeWhenDocumentationInsideIsRewritten` | keeps the node entry point covered for a rewritten comment | `AssertFormatsTarget` | green |
| RH3201, 14 new in `...AnalyzerTests`, 2 in `RH3201EmptyLineBetweenCommentsTests`: spec examples, edges and later lines of a run, end of file, region directives, lists, tokens, two on one line, paragraph break | RH3201-001, -002, -004 to -008, SHARED-FIX-002 | `VerifyInEveryDocumentationMode`, `VerifyCodeFixInEveryDocumentationMode` | red, except `EmptyDocumentationOfADeclarationIsNotReported`, `SpecExampleEmptyCommentNextTo...IsNotReported`, and the paragraph-break rows without an ordinary empty comment |
| RH5020, 8 new: the examples of RH5020-001 (2), -002 (2), -005, several lines, documentation of declarations, below a comment or directive | RH5020-001 to -005, SHARED-COMMENT-013 | the same two, modes `None`, `Parse`, `Diagnose` | red, except `SpecExampleFirstDocumentationCommentOfABlockOrSwitchSectionIsNotReported` and `DocumentationCommentBelowACommentOrADirectiveIsNotReported` |
| RH5306 `SpecExampleListPatternWithACommentIsNotReported`; `ListPatternBelowADocumentationCommentBehindTheTokenInFrontIsReported` | RH5306-001; -002 | all modes | red; green |
| RH5114, RH5203: spec examples | RH5114-003, RH5203-003, SHARED-COMMENT-013 | fix, single and Fix All, LF and CRLF | red |
| RH5030 (2), RH3208 (2): comment behind the brace, later lines, own line | SHARED-AFTERBRACE-001, SHARED-COMMENT-013 | the same | red |
| RH5002 (4), RH5008 (1): comment behind the statement before | SHARED-COMMENT-013, SHARED-STMT-004, -006 | the same | red |
| RH5405, RH5406, RH5407 (1 each) | SHARED-BRACE-002, SHARED-COMMENT-013 | the same | red |
| RH3202, RH5303 (1 each): entry 6 of the change doc | FMT-BLANK-018, -010 | the same | red |
| RH3102 `CommentThatStartsBehindTheStatementOrInFrontOfItWithholdsTheFix`, RH7004 `SpecExampleDocumentationCommentBehindTheMovedCodeWithholdsTheFix` | RH3102-004, RH7004-007: becomes withheld | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` | red |
| RH3102 (`{ /// c`), RH3103, RH5101, RH5102, RH5107, RH5108, RH5109 (`/** */` and `///` each), RH7102 (2), RH7103, RH7107, RH7108, RH7109 | their withholding requirement, SHARED-ORDER-009: stays withheld | the same | green |
| RH3102 fix kept, RH7004 own-line comment | RH3102-004, RH7004-007 | fix | green |
| RH8301, RH8304, RH8305, RH8307, RH8308 (spec example and detached comment each), RH8302 (2), RH8303 (2) | their -002, RH8302-001, RH8303-001, -002 | `VerifyInParsingDocumentationModes` | red |
| RH8303 enum member behind a comma, reported and fixed (2) | RH8303-001, -002 | the same | green |
| `Formatter/`: RH5020, RH8301, RH8302, RH8303, RH8305, RH8307 (1 each): the formatter's output carries no report | SHARED-DIAG-010 | `VerifyFormatter` | red |

New base helpers, named in the table: two in `AnalyzerTestsBase{TAnalyzer}`, two in `AnalyzerTestsBase{TAnalyzer,TCodeFix}`.

Every expected value comes from a spec example or requirement. Where I wrote the input myself, I compared the expected value with the current output for the same code with `//` or `/* */`. They agree, except for the later lines of a `///` comment behind code, which SHARED-COMMENT-013 decides against the twin.

### Existing tests with a new expected value

Answers are those of the change doc's *Maintainer answers*. All are red today, unless noted.

| Test (new name in brackets) | Decided by |
|---|---|
| `MultiLineGluedCommentBlankLineTests`: `InsertsBlankLineAbove...StartingBraceLine` [`InsertsNoBlankLineAbove...`], `KeepsBlankLineAbove...` [`RemovesBlankLineAbove...`] | answer 2, FMT-BLANK-018 |
| `GluedCommentBlankLineTests.RemovesBlankLineAboveCommentGluedThrough...LeadingBraceLine` [`RemovesBlankLineAboveDocumentationCommentGluedToBrace...`] | answer 2, FMT-BLANK-018 |
| `IndexerParameterListJoinTests.DocumentationCommentInFrontOfAParameterKeepsTheListSplit`, `LabelColonSpacingTests.DocumentationCommentOnTheLineBelowTheLabelKeepsItsLine` | answer 2, FMT-BLANK-018 |
| `BracedSwitchSectionCommentLayoutTests`: the two `BlankLineBehindADocumentationComment...IsNotCarried` [`...IsCarried`, `...IsKept`] | answer 1, FMT-SWITCH-007, FMT-BLANK-010 |
| `UsingDirectiveHeaderBlankLineTests.EmptyLineBelowDocumentationCommentEndsTheHeader`; `UsingDirectiveAdjacentDocumentationCommentTests.LeadStandsDirectlyBelowAHeaderThatLosesItsBlankLine` [`LeadKeepsTheBlankLineBelowAHeader`] | answer 1, FMT-BLANK-010 |
| `BlankLineThatDirectiveNeedsTests.BlankLineThatDirectiveDoesNotNeedIsRemoved` (green): part `N` became the field of the new example; its old input is the new test above | answer 1, SHARED-BLANK-011 |
| `BlankLinePhaseTests.PreservesDirectiveAfterDocumentationBlankLine` (green): the member below is active now, so the comment documents it | answer 1, FMT-BLANK-010 |
| `FinalLineBreakTests.WhitespaceOnADocumentationLine...` [`WhitespaceOnALastDocumentationLineWithoutContentStays`] | answer 3, FMT-CLEAN-006 |
| `FirstCommentBehindOpeningTokenTests.SpecExampleFirstDocumentationCommentBehindOpeningParenthesis...`; `AttributeListStructuralFinalOutputTests.DocumentationCommentBetweenTheListsBlocksTheMerge`; `ReihitsuFormatterNodeBlankLineTests.KeepsBlankLineAbovePropertyWhen...IsRewritten` [`...AndTextOfDocumentationCommentInside`] | answer 3, FMT-DOC-003 |
| `PhaseLineEndingOwnershipTests.ExpandedDocumentationElementOnTheLastLine...` [`ExpandedDocumentationElementIsWritten...`] (green): the element documents a field now | answer 3, FMT-DOC-003 |
| `UsingDirectiveAdjacentDocumentationCommentTests`: the six `...WithACommonElement...` tests; `UsingDirectiveDocumentationCommentTests`: `ElementSplitOverTheLeadingAndTheTrailingComment...` [`...KeepsItsText`], `TextOfTheCommentPlacedAboveItsDirectiveIsNormalized` [`...StaysAsWritten`] | answer 3, FMT-USING-010, FMT-DOC-003 |
| RH8305 and RH8307 `...InsideParameterListOf...IsReportedOnce` (two each) [`...IsNotReported`] | answer 3 |
| RH8308 `VerifyTextAfterClosingTagInsideParameterListOfPositionalRecordIsReportedOnce` [`...IsNotReported`] | answer 6, RH8308-002 |
| RH8303 `VerifyDocumentationAfterSwitchLabelProducesDiagnostic` [`CommentBehindASwitchLabelIsNotReported`], `FirstTypeParameterDocumentation...BehindCommaIsReported` [`CommentsInATypeParameterListAreNotReported`] | answer 4, RH8303-001 |
| RH8303 `SpecExampleDocumentationBehindCommaOfParameterListIsReportedAndFixed` [`DocumentationBehindTheCommaOfAnEnumMemberIsReportedAndFixed`] (green): moved to an enum member. Five first-parameter tests only changed their tag to RH8303-001 | answer 4, RH8303-002 |
| RH3201 `EmptyLineNextToADocumentationCommentThatDocumentsNothingIsNotReported`, row `///`: the neighbor at the edge of the block is marked | answer 5, RH3201-002 |
| RH5020 `TripleSlashCommentWithoutDocumentationParsing...` [`TripleSlashCommentInAParameterList...`]: now every mode | answer 7 |
| RH5306 `VerifyDiagnosticForListPatternWithDocumentationComment` [`ListPatternWithADelimited...IsNotReported`]; `VerifyCodeFixForListPattern...PreservesTheComment` became the green RH5306-002 test | answer 9 |
| RH5203 `FixLeavesADelimitedDocumentationCommentLine...` [`FixMovesADelimited...`] | answer 10 |
| RH5114 `FixIsNotOfferedWhenDocumentationCommentLeadsTheMovedDirective` [`DelimitedDocumentationCommentStaysBehindThePreviousDirective`] | RH5114-003 |

## RH5020 in documentation mode None

No difference. The *Before* source of entry 9, run in mode `None` on the current code, gives exactly its four marks. Entry 4's source without its RH8303 marks gives, in mode `None`, the three comments the *After* marks and the documentation of `_b`. In mode `Parse`, RH5020 reports nothing on the source of entry 9 today.

## Withheld fixes in documentation mode None (decision 13)

The 17 tests of bca4fbe. Two new base helpers in `AnalyzerTestsBase{TAnalyzer,TCodeFix}` carry them, both under LF and CRLF: `VerifyCodeFixWhereDocumentationIsNotParsed` checks single fixes and Fix All in mode `None`, and the same code with `//` and `/* */` comments, against the same result. `VerifyNoCodeFixIsOfferedInEveryDocumentationMode` checks `None`, `Parse`, `Diagnose`, and the ordinary comments. `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` now covers `Diagnose` as well as `Parse`.

| Test | Requirement | Expected now |
|---|---|---|
| RH5101, RH5102, RH5107, RH5108, RH5109 `DocumentationCommentInFrontOfTheOpeningParenthesisKeepsTheFixWithoutDocumentationParsing` (`///` only for RH5101) | each rule's -004 | green |
| RH7004 `DocumentationCommentsBehindTheMovedCodeStayThereWithoutDocumentationParsing` | RH7004-007 | green |
| RH3103 `DelimitedDocumentationCommentStaysNextToTheTypeWithoutDocumentationParsing` | RH3103-005 | green |
| RH3102 `DocumentationCommentsBehindTheCodeAboveTheStatementStayWithoutDocumentationParsing` | RH3102-004 | green |
| RH7102 `DocumentationCommentBehindTheConstantMovesWithItWithoutDocumentationParsing`, RH7107 `...BehindTheGetter...`, RH7108 `...BehindTheAddAccessor...` | SHARED-ORDER-009 | green |
| RH5101, RH5102, RH5109 `DocumentationCommentInTheListOrOnItsOwnLineWithholdsTheFixInEveryDocumentationMode` | each rule's -004 | green |
| RH7004 `DocumentationCommentInFrontOfTheSemicolonWithholdsTheFixInEveryDocumentationMode` | RH7004-007 | green |
| RH7107 `DocumentationCommentInAnAccessorListOnOneLineWithholdsTheSwapInEveryDocumentationMode` | SHARED-ORDER-009 | green |
| RH3102 `DocumentationCommentBehindOrAboveTheStatementWithholdsTheFixInEveryDocumentationMode` (`; /// done`, `; /** done */`, a comment line above) | RH3102-004 | red: the fix is offered in mode `Parse`; the ordinary comments and mode `None` get no fix today |

In every shape tested, the output in mode `None` equals that of the ordinary comment. One shape is bad in both and has no test: follow-up candidate 1.

RH7103 and RH7109 have no test for mode `None`: they share the code-fix base of RH7102. In-list comments of RH5107 and RH5108, and comments behind `>` of RH3103, had tests for every mode before this run.

## Not covered, and why

- **The RH3201 fix turns a remark into documentation**: an empty `//` or `/* */` between `/// Old` and the documentation of a member. The specs do not decide it, and `squad/deferred/` holds the question (`rh3201-fix-joins-detached-doc-comment.md`). An empty `/** */` in that place belongs to the documentation and is not reported.
- **RH8302 and the other RH83xx rules in mode `None`**: silent by SHARED-DOC-008, which existing tests pin.
- **RH7108 `/** c */ add` and RH5114 with a comment that spans lines**: the spec author states why no requirement names them.
- **The other statement rules (RH5001 to RH5019, RH5021, RH5029)**: one shared code-fix base; RH5002 and RH5008 cover it.
- **The other fixes that format a node (entry 6)**: one formatter call; RH3202 and RH5303 cover the two answers.
- **Rows of existing tests I could not run against the new behavior**: I compared every formatter input in the test projects with its ordinary twin to find the tests above. Inputs built with interpolation were read by eye.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DocumentationCommentThatDocumentsNothing|FullyQualifiedName~DocumentationCommentOrdinaryTwinTests|FullyQualifiedName~BlankLineThatDirectiveNeedsTests|FullyQualifiedName~FirstCommentBehindOpeningTokenTests|FullyQualifiedName~GluedCommentBlankLineTests|FullyQualifiedName~FinalLineBreakTests|FullyQualifiedName~IndexerParameterListJoinTests|FullyQualifiedName~LabelColonSpacingTests|FullyQualifiedName~AttributeListStructuralFinalOutputTests|FullyQualifiedName~BracedSwitchSectionCommentLayoutTests|FullyQualifiedName~UsingDirectiveAdjacentDocumentationCommentTests|FullyQualifiedName~UsingDirectiveDocumentationCommentTests|FullyQualifiedName~UsingDirectiveHeaderBlankLineTests|FullyQualifiedName~BlankLinePhaseTests|FullyQualifiedName~PhaseLineEndingOwnershipTests|FullyQualifiedName~ReihitsuFormatterNodeBlankLineTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~.RH3102|FullyQualifiedName~.RH3103|FullyQualifiedName~.RH3201|FullyQualifiedName~.RH3202|FullyQualifiedName~.RH3208|FullyQualifiedName~.RH5002|FullyQualifiedName~.RH5008|FullyQualifiedName~.RH5020|FullyQualifiedName~.RH5030|FullyQualifiedName~.RH510|FullyQualifiedName~.RH5114|FullyQualifiedName~.RH5203|FullyQualifiedName~.RH5303|FullyQualifiedName~.RH5306|FullyQualifiedName~.RH5405|FullyQualifiedName~.RH5406|FullyQualifiedName~.RH5407|FullyQualifiedName~.RH7004|FullyQualifiedName~.RH710|FullyQualifiedName~.RH830"
scripts/test.sh --project architecture
```

## Follow-up candidates

1. **The RH3102 fix joins two lines when a comment stands in front of the `;` on its line, and the result can fail to compile.** This is candidate 3 of `00-lead.md`, with one correction: it does damage code when a directive follows. `N(); /* h */ ;` above `#region R` becomes `N(); /* h */         #region R`, and `scripts/apply-fix.sh` reports `invalid-result`. The same happens to `/** h */` in mode `None`, where I saw the closing brace joined. Without the comment, the line break stays. Damages user code: yes, the result does not compile. Corpus: no corpus hit in `src/`; `thoenissen/Scruffy` not searched. I wrote no test, because no requirement decides the output.
