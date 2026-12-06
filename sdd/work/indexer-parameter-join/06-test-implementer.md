Role: test implementer
Commit: 77a4686
Verdict: #1889: tests written; #2123: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the FMT-BREAK-058 examples and statement, the change doc's *Visible output changes*, and the maintainer's answers 1A to 5A. Where a cell keeps today's output, which the requirement prescribes for a list it does not join, the value was read from `scripts/format.sh` on the unchanged code (fixtures under `/tmp/ti06/`, outside the repository). Where a list is joined, the layout around it was read from `format.sh` run on the same input with the list already on one line. No value comes from patched code (FC-035).

"Fails now" means the test fails on 77a4686 because the indexer list is not joined. Every such failure was checked: the actual output differs from the expected output only by keeping the list one parameter per line. "Passes now" means the test is green on 77a4686 and must stay green.

## thoenissen/Reihitsu#1889

### Tests

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/IndexerParameterListJoinTests.cs` (class `IndexerParameterListJoinTests`). All tests use `AssertRuleResult` (LF and CRLF, a second pass, and the phase-stability check) unless noted otherwise.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecificationExampleWrappedIndexerListsAreJoinedWhileMethodsKeepOneParameterPerLine` | FMT-BREAK-058 | `AssertRuleResult` | Fails |
| `SpecificationExampleSpanningParameterCommentAndDirectiveKeepTheListWhileOtherWrapsDoNot` | FMT-BREAK-058 | `AssertRuleResult` | Fails |
| `SpecificationExampleLineBreakInsideAParameterThatThePhaseJoinsDoesNotKeepTheListSplit` | FMT-BREAK-058, FMT-PIPE-004 | `AssertRuleResult` | Fails |
| `SpecificationExampleExtensionBlockAndPartialIndexersAreJoined` | FMT-BREAK-058 (C# 15) | `AssertRuleResult` | Fails |
| `MemberAccessLinkWrappedInsideANameofDefaultValueDoesNotKeepTheListSplit` | FMT-BREAK-058, FMT-PIPE-004 (skeptic class A) | `AssertRuleResult` | Fails |
| `AttributeListsOnOneLineWrappedFromTheirParameterDoNotKeepTheListSplit` | FMT-BREAK-058, FMT-PIPE-004 (skeptic class A) | `AssertRuleResult` | Fails |
| `DefaultValueWrappedBehindItsEqualsSignDoesNotKeepTheListSplit` | FMT-BREAK-058 | `AssertRuleResult` | Fails |
| `ConditionalDefaultValueThatStaysOverSeveralLinesKeepsTheListSplit` | FMT-BREAK-058 (FC-003, spanning side) | `AssertRuleResult` | Passes |
| `MemberAccessDefaultValueThatStillSpansLinesKeepsTheListSplit` | FMT-BREAK-058 (FC-003, spanning side) | `AssertRuleResult` | Passes |
| `ThreeParametersOnLinesOfTheirOwnAreJoined` | FMT-BREAK-058 | `AssertRuleResult` | Fails |
| `IndexersOfEveryKindOfContainerAreJoined` | FMT-BREAK-058 (struct, record, record struct, nested class, abstract indexer; FC-016, FC-027) | `AssertRuleResult` | Fails |
| `OtherParameterListsKeepOneParameterPerLineNextToAJoinedIndexer` | FMT-BREAK-058 (delegate, record, constructor, operator, local function, lambda, anonymous method) | `AssertRuleResult` | Fails (indexer only) |
| `GetOnlyIndexerWithAWrappedListBecomesAOneLineExpressionBodiedIndexer` | FMT-BREAK-058 (FC-012, structural phase next to the join) | `AssertRuleResult` | Fails |
| `BlankLinesBehindTheOpeningAndInFrontOfTheClosingBracketGoWithTheJoin` | FMT-BREAK-058 | `AssertRuleResult` | Fails |
| `LineCommentBehindTheClosingBracketDoesNotKeepTheListSplit` | FMT-BREAK-058 (guard boundary, FC-001) | `AssertRuleResult` | Fails |
| `BlockCommentBehindTheClosingBracketDoesNotKeepTheListSplit` | FMT-BREAK-058 (guard boundary) | `AssertRuleResult` | Fails |
| `LineCommentInFrontOfTheOpeningBracketDoesNotKeepTheListSplit` | FMT-BREAK-058 (guard boundary) | `AssertRuleResult` | Fails |
| `DirectiveAndDisabledTextInFrontOfTheOpeningBracketDoNotKeepTheListSplit` | FMT-BREAK-058 (guard boundary, FC-020) | `AssertRuleResult` | Fails |
| `BlockCommentBehindTheOpeningBracketKeepsTheListSplit` | FMT-BREAK-058 (guard, FC-019) | `AssertRuleResult` | Passes |
| `LineCommentBehindTheOpeningBracketKeepsTheListSplit` | FMT-BREAK-058 (guard, FC-021) | `AssertRuleResult` | Passes |
| `BlockCommentBehindACommaKeepsTheListSplit` | FMT-BREAK-058 (guard) | `AssertRuleResult` | Passes |
| `BlockCommentInFrontOfTheClosingBracketKeepsTheListSplit` | FMT-BREAK-058 (guard) | `AssertRuleResult` | Passes |
| `BlockCommentInsideAParameterKeepsTheListSplit` | FMT-BREAK-058 (guard, gap the join does not cross) | `AssertRuleResult` | Passes |
| `LineCommentOnALineOfItsOwnBetweenParametersKeepsTheListSplit` | FMT-BREAK-058 (guard) | `AssertRuleResult` | Passes |
| `PragmaDirectiveBetweenParametersKeepsTheListSplit` | FMT-BREAK-058 (guard, FC-005) | `AssertRuleResult` | Passes |
| `ConditionalDirectiveWithoutDisabledTextBetweenParametersKeepsTheListSplit` | FMT-BREAK-058 (guard, FC-005) | `AssertRuleResult` | Passes |
| `InactiveConditionalBlockBetweenParametersKeepsTheListSplit` | FMT-BREAK-058 (guard, `#if false`, FC-020) | `AssertRuleResult` | Passes |
| `DocumentationCommentBehindTheOpeningBracketKeepsTheListSplit` (Parse, Diagnose, None) | FMT-BREAK-058 (FC-040) | `AssertRuleResult` with parse options | Passes |
| `DocumentationCommentBehindACommaKeepsTheListSplit` (Parse, Diagnose, None) | FMT-BREAK-058 (FC-040) | `AssertRuleResult` with parse options | Passes |
| `DocumentationCommentInFrontOfAParameterKeepsTheListSplit` (Parse, Diagnose, None) | FMT-BREAK-058 (FC-040) | `AssertRuleResult` with parse options | Passes |
| `OneLineListWithACommentStaysOnItsLine` | FMT-BREAK-058 (stable valid code) | `AssertRuleResult` | Passes |
| `FormatNodeJoinsTheWrappedListOfADetachedIndexer` | FMT-BREAK-058 (FC-028; the entry point RH5419's fix uses) | `ReihitsuFormatter.FormatNode`, LF and CRLF | Fails |
| `FormatNodeInDocumentAsyncJoinsTheWrappedListOfTheTargetIndexerOnly` | FMT-BREAK-058 (FC-028; the entry point RH5417 and RH5110 use) | `FormatNodeInDocumentAsync`, LF and CRLF | Fails |

Existing tests whose asserted output the change alters, changed:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `IndexerParameterListLayoutTests.IndexerParameterListHugsItsDeclaration` — rewritten to the changed FMT-BREAK-011 example (adds the `// a` list; `this[int a⏎, int b]` now joined) | FMT-BREAK-011, FMT-PIPE-014 | `AssertRuleResult` | Fails |
| `IndexerParameterListLayoutTests.IndexerParameterListWrappedInFrontOfALeadingCommaIsJoined` — was `LeadingCommaOfIndexerParameterMovesToPreviousLine`; expected joined; tag FMT-BREAK-011 replaced | FMT-BREAK-058 | `AssertRuleResult` | Fails |
| `IndexerParameterListLayoutTests.WrappedIndexerParameterListGetsOneParameterPerLine` — rewritten to the changed FMT-BREAK-012 example (`// b`) | FMT-BREAK-012 | `AssertRuleResult` | Passes |
| `IndexerParameterListLayoutTests.WrappedListOfIndexerWithAccessorBlockIsJoined` — was `IndexerWithAccessorBlockLeadingCommaMovesToPreviousLine`; expected joined; tag FMT-BREAK-011 replaced | FMT-BREAK-058 | `AssertRuleResult` | Fails |
| `IndexerParameterListLayoutTests.MultiLineParameterSplitsIndexerParameterList` — unchanged assertion, tag added | FMT-BREAK-013, FMT-BREAK-058 | `AssertRuleResult` | Passes |
| `IndexerParameterListLayoutTests.CommentBehindIndexerParameterKeepsCommaOnItsLine` — unchanged assertion, tag added | FMT-BREAK-011, FMT-BREAK-058 | `AssertRuleResult` | Passes |
| `ListWrapByElementsTests.SpecificationExampleIndexerWrappedOnlyBehindOpeningBracketIsJoined` — the same changed FMT-BREAK-012 example (`// b`) | FMT-BREAK-012 | `AssertRuleResult` | Passes |
| `AutoAccessorListLayoutTests.AutoIndexerWithMultiLineParameterListKeepsTheListOnTheClosingBracketLine` — the list now holds `// row`, so it still stays over several lines, as the changed FMT-BREAK-024 second bullet describes | FMT-BREAK-024 | `AssertRuleResult` | Passes |
| `WrappedDeclarationAccessorListLayoutTests.SpecificationExampleOfDeclarationsThatStayOverSeveralLines` — rewritten to the changed FMT-BREAK-024 example (`// a`) | FMT-BREAK-024 | `AssertRuleResult` | Passes |
| `WrappedDeclarationAccessorListLayoutTests.ExpandedListOfAnExplicitInterfaceIndexerWithOneParameterPerLineJoinsTheClosingBracketLine` — the list now holds `// a`, which keeps the test on the "declaration that stays over several lines" side | FMT-BREAK-024 | `AssertRuleResult` | Passes |
| `WrappedDeclarationAccessorListLayoutTests.ExpandedListOfAnAbstractIndexerWithOneParameterPerLineJoinsTheClosingBracketLine` — the list now holds `// a`, as above | FMT-BREAK-024 | `AssertRuleResult` | Passes |
| `WrappedDeclarationAccessorListLayoutTests.FormatNodeInDocumentAsyncJoinsTheExpandedListOfTheTargetIndexerOnly` — the target's parameter list is now expected to be joined, and the indexer behind it stays as written; tag added | FMT-BREAK-024, FMT-BREAK-058 | `FormatNodeInDocumentAsync`, LF and CRLF | Fails |
| `ParameterContinuationLineAlignmentTests.IndexerParameterListWrappedInFrontOfALeadingCommaIsJoined` — was `IndexerLeadingCommaMovesToTheEndOfThePreviousParameterLine`; expected joined; tag FMT-BREAK-011 replaced | FMT-BREAK-058 | `AssertRuleResult` | Fails |
| `GetOnlyMemberExpressionBodyTests.MultiLineParameterIndexerTakesArrowOntoClosingBracketLine` — the list now holds `// first`, so it keeps the subject in the test's name (an untagged test); the joined case is `GetOnlyIndexerWithAWrappedListBecomesAOneLineExpressionBodiedIndexer` | — | `AssertRuleResult` | Passes |
| `GetOnlyMemberExpressionBodyTests.WrappedParameterListAndMultiLineExpressionIndexerMatchesHandWrittenExpressionBodiedIndexer` — was `MultiLineParameterAndExpressionIndexerMatchesHandWrittenExpressionBodiedIndexer`; expected joined, with the continued argument `second` aligned under `first` of `Compute(` on the joined line (column 54) (untagged test) | — (FC-012, indentation phase after the join) | `AssertRuleResult` | Fails |
| `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsOfBracketedListsIsJoined` — `int this[[A]⏎[B] int i, int j]` is now expected as `int this[[A, B] int i, int j] => i;` (skeptic class A, first position); tag FMT-BREAK-013 replaced | FMT-STRUCT-029, FMT-BREAK-058 | `AssertRuleResult` | Fails |
| `RH5419…FormatterTests.VerifyFormatterJoinsAWrappedParameterList` — replaces the `byte` half of `VerifyFormatterKeepsAReportedParameterListOnSeveralLines`: formatting clears RH5419 on a wrapped list and on a leading-comma list of three parameters (FC-013) | FMT-BREAK-058, SHARED-DIAG-010 | `FormatterTestsBase<TAnalyzer>.VerifyFormatter(source, fixedSource, …)` | Fails |
| `RH5419…FormatterTests.VerifyFormatterKeepsAReportedParameterListThatACommentADirectiveOrASpanningParameterHolds` — replaces the `// note` half and adds a `#if`/`#else` list and a list whose parameter spans lines | RH5419-001, SHARED-DIAG-010 | `VerifyFormatterKeepsReportedShape` | Passes |
| `RH5110…AnalyzerTests.VerifyFixJoinsTheWrappedParameterListOfAnIndexerOfTheType` (`\n`, `\r\n`) — the change doc's RH5110 example | RH5110-003, FMT-BREAK-058 | `VerifyCodeFixWithEndOfLine` | Fails |
| `RH5110…AnalyzerTests.VerifyFixesOfTwoTypesJoinTheWrappedParameterListsOfTheirIndexers` — two diagnostics in one document: iterative fixes and Fix All (FC-008) | RH5110-003, FMT-BREAK-058 | `Verify(source, fixedSource, …)` | Fails |
| `RH5417…AnalyzerTests.VerifyIndexerAccessorFixJoinsTheWrappedParameterList` (`\n`, `\r\n`) — the change doc's RH5417 example | RH5417-003, FMT-BREAK-058 | `VerifyCodeFixWithEndOfLine` | Fails |
| `RH5417…AnalyzerTests.VerifyFixesOfTwoIndexerAccessorsJoinTheWrappedParameterLists` — two diagnostics in one document: iterative fixes and Fix All | RH5417-003, FMT-BREAK-058 | `Verify(source, fixedSource, …)` | Fails |

Wrapped indexer lists in existing tests that I checked and left unchanged, because a comment, a directive, or a spanning parameter keeps them, or because they hold one parameter:

- `ParameterContinuationLineAlignmentTests`: `IndexerParameterOnSharedLineMovesToItsOwnLineAndKeepsContinuationUnderItsFirstToken` and `ContinuationOfParameterAfterMovedLeadingCommaIsAlignedWithItsFirstToken` (`// keep`).
- `ListAndHeaderAlignmentTests` line 111 (`// first`).
- `WrappedDeclarationAccessorListLayoutTests.ListOfAnIndexerBehindARawStringSpanningLinesStaysOnTheClosingQuotesLine` (raw string).
- `FirstCommentBehindOpeningTokenTests`, `IndexerSignatureJoinedAfterAccessorListLayoutTests`, and `WrappedIndexerAccessorListLayoutTests` (one parameter, or a list wrapped only behind `[`).
- `RH5020…` line 919 and `RH5035…` line 161 (comment, one parameter).
- `RH5419…AnalyzerTests` (code-fix side: the fix joins the list itself before it formats, so its results do not depend on the formatter's join).
- `SyntaxNodeUtilitiesTests.CanJoinSignatureOntoAccessorListReturnsFalseForIndexerWithWrappedParameterList` (a Core utility on a hand-made node, not formatter output).
- No wrapped indexer list stands in `src/` (`rg` for `this[…,` at a line end), so the self-hosting scan gains no changed file.

### Not covered, and why

- **Other parameter lists, one test only.** Delegate, record, constructor, operator, local function, lambda, and anonymous method share one test. The primary constructor of a class, the case-type list of a union, and a function-pointer list are not in it. Their wrapped layouts stay pinned by `LineBreakRequirementTests.ParameterListDelimitersHugTheDeclarationAndParameters`, `LineBreakRequirementTests.WrappedListsBecomeOneElementPerLine`, the `UnionDeclarationLayoutTests` FMT-BREAK-011 tests, and the FMT-BREAK-014 tests. Those all pass now and must keep passing.
- **The raw-string spanning parameter.** It is pinned by `IndexerParameterListLayoutTests.MultiLineParameterSplitsIndexerParameterList` (attribute arguments over lines) and by FMT-BREAK-058 example 2.
- **`uint⏎a` and `int b⏎= 1`.** Pinned by `WrapInsideIndexerParameterIsJoined` and `WrappedIndexerParameterDefaultIsJoined`, and in a list wrapped between parameters by example 2.
- **A comment between an element and a comma on a later line, and a comment behind a parameter's `=`.** The precheck refuses these (FMT-UNSUP-009, FMT-UNSUP-020), so no phase sees them; their precheck tests exist. No shape is declared (answer 5A), so no FMT-UNSUP cells apply.
- **Matrices.** *Both sides of a removed token*, *Tokens that touch once elastic trivia is removed*, and *Picking the last element* do not apply: no token is removed or built, and nothing is picked by position. *Documentation-comment ownership* does not apply: no declaration, modifier, or attribute list moves. A `/** */` inside the list is covered in all three documentation modes. *Tab width* does not apply: the join writes a separator, not a column, and the preparation phase has already replaced every tab.
- **Failure classes that cannot reach the change.** FC-006, FC-022, and FC-023: no rewrite of literals or identifiers. FC-018 and FC-036: no rename. FC-009 and FC-043: no fix gains or loses an offer, and RH5417 and RH5110 keep their code. FC-038 to FC-042: no shape is declared. FC-029: no key/value pairs. FC-037: no comment-only change. FC-011: the join is a single rewrite with no loop; second-pass stability is asserted everywhere.
- **RH5419's fix on a spanning-parameter list** (`int this[int a,⏎int b = 1 +⏎2]` joined by the fix, kept by the formatter). It is unchanged behavior, and the run decided it is a follow-up (decisions 7 and 8). I wrote no test for it.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~IndexerParameterListJoinTests|FullyQualifiedName~IndexerParameterListLayoutTests|FullyQualifiedName~GetOnlyMemberExpressionBodyTests|FullyQualifiedName~ListWrapByElementsTests|FullyQualifiedName~AutoAccessorListLayoutTests|FullyQualifiedName~WrappedDeclarationAccessorListLayoutTests|FullyQualifiedName~ParameterContinuationLineAlignmentTests|FullyQualifiedName~AttributeListStructuralFinalOutputTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedFormatterTests|FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests|FullyQualifiedName~RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests"
scripts/test.sh --project architecture
```

Results on 77a4686:

- formatter: 25 failed, 233 passed. Every failure is a list that is not joined.
- analyzer: 7 failed, 260 passed. Every failure is a list that is not joined.
- architecture: 282 passed. FMT-BREAK-058 is now covered.

### Follow-up candidates

- **Placement of `/** */` inside an indexer parameter list depends on the documentation mode.** This is today's behavior, and the run does not change it. Under `Parse` and `Diagnose`, `int this[/** d */ int a,⏎int b]` gets `/** d */` on its own line behind `[`, and `short a, /** d */⏎short b` gets a blank line and its own line. Under `None` both stay as written (`/* c */`-like, `[/** d */int a,`). The list is kept split in every mode. Whether the per-mode difference is intended is a question for the FMT-DOC spec. The three documentation-comment tests pin today's output for each mode.

## thoenissen/Reihitsu#2123

### Tests

Covered by the tests under #1889, which form one test set for the one requirement. The cells specific to this issue:

- interface indexers with `{ get; }` and `{ get; set; }`, and indexers with accessor bodies: `SpecificationExampleWrappedIndexerListsAreJoinedWhileMethodsKeepOneParameterPerLine`, `WrappedListOfIndexerWithAccessorBlockIsJoined`;
- the accessor list joining the joined line (FMT-BREAK-024): the same example, and `WrappedDeclarationAccessorListLayoutTests.FormatNodeInDocumentAsyncJoinsTheExpandedListOfTheTargetIndexerOnly`;
- an abstract indexer and the declaring part of a partial indexer: `IndexersOfEveryKindOfContainerAreJoined`, `SpecificationExampleExtensionBlockAndPartialIndexersAreJoined`;
- RH5417's fix result: `VerifyIndexerAccessorFixJoinsTheWrappedParameterList`, `VerifyFixesOfTwoIndexerAccessorsJoinTheWrappedParameterLists`;
- a comment behind `]` in front of an accessor list: `LineCommentBehindTheClosingBracketDoesNotKeepTheListSplit`, `BlockCommentBehindTheClosingBracketDoesNotKeepTheListSplit`;
- methods keep one parameter per line: example 1 and `OtherParameterListsKeepOneParameterPerLineNextToAJoinedIndexer`.

### Not covered, and why

See #1889.

### Commands

See #1889.

### Follow-up candidates

_None._

## Whole run

All test files were formatted with `scripts/format.sh`. No production code was touched.
