Role: test implementer
Commit: 28bfa4e
Verdict: tests written

My prompt named only the issue, the slug, the branch, and the files to read. It carried no intended fix, suspected cause, or hoped-for verdict.

Lane: behavior change. The expected values come from the spec examples (FMT-BREAK-059, FMT-BREAK-060, FMT-BREAK-038, RH5101-003, RH5102-003, RH5206-003, FMT-BLANK-019) and from the unchanged requirements that decide the layout around a join. No expected value comes from a patched copy of the code: the production code is unchanged. For a cell that no example shows, I took the expected value from today's formatter output of the same input in its already-joined form: the closing parenthesis pre-joined, the arms pre-split, or, for a collection expression, the `(`-join analog `with⏎(a)`. Unchanged requirements decide that output, and FMT-BREAK-059 states that the joined line break counts as the `(` line break does. The fixtures are under `/tmp/ti956/` (formatted with `scripts/format.sh`; compiled with `scripts/compile-fixture.sh` where they compile). For the code-fix cells I ran `scripts/apply-fix.sh` today and changed only the `)` and the arms.

Every new test and every changed expectation fails on the unchanged code at the first `)` or arm that the requirement moves, under LF (the message shows the first difference). Tests for cells that do not change pass. The architecture suite passes: FMT-BREAK-059 and FMT-BREAK-060 are now covered.

## Tests

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ArgumentListClosingParenthesisJoinTests.cs`. Helper: `AssertRuleResult`, which checks both passes under LF and CRLF plus phase stability.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RequirementExampleJoinsTheClosingParenthesisOfInvocationsObjectCreationsAndConstructorInitializers` | FMT-BREAK-059 | AssertRuleResult | fails |
| `RequirementExampleCommentAndDirectiveKeepTheLineBreakWhileABlankLineGoesWithTheJoin` | FMT-BREAK-059; FC-019, FC-020, FC-021 | AssertRuleResult | fails |
| `RequirementExampleJoinsTheClosingParenthesisOfAttributeArgumentLists` | FMT-BREAK-059 | AssertRuleResult | fails |
| `RequirementExampleJoinsBehindAPrimaryConstructorBaseTypeAndMultiLineLastArguments` | FMT-BREAK-059; FC-022, FC-027 | AssertRuleResult | fails |
| `RequirementExampleTupleExpressionKeepsItsClosingParenthesisOnItsLine` | FMT-BREAK-059 (other side) | AssertRuleResult | passes |
| `RequirementExampleNestedClosingParenthesisLeavesTheOuterListOnOneLine` | FMT-BREAK-059 | AssertRuleResult | fails |
| `RequirementExampleRemovedLineBreakCountsAsTheOneInFrontOfAnArgumentList` | FMT-BREAK-059; matrix A of 03-skeptic (interpolation hole, collection, bracketed list, conditional branch) | AssertRuleResult | fails |
| `ClosingParenthesisJoinsTheLastArgument` (13 rows: one, three, and identical last arguments; one per line; with the `(`, behind-`(`, leading-comma, `;`, `[0]`, `!`, and `(2)` neighbour joins) | FMT-BREAK-059; FC-026, *Picking the last element* | AssertRuleResult | fails |
| `RemovedLineBreakDoesNotCountForTheConstructAround` (6 rows: two levels deep, also with both `)` wrapped; direct element and hole in one list; conditional condition; array initializer; chain root) | FMT-BREAK-059; FC-027 | AssertRuleResult | fails |
| `ClosingParenthesisJoinsTheRootOfAWrappedChain` | FMT-BREAK-059 | AssertRuleResult | fails |
| `WithElementJoinsWhileTheCollectionExpressionKeepsOneElementPerLine` | FMT-BREAK-059, FMT-BREAK-022 | AssertRuleResult | fails |
| `ClosingParenthesisJoinsTheLineOnWhichAMultiLineLastArgumentEnds` (anonymous method, switch expression, multi-line verbatim string) | FMT-BREAK-059; FC-022 | AssertRuleResult | fails |
| `CommentOrDirectiveInsideTheLastArgumentDoesNotKeepTheParenthesisOnItsOwnLine` | FMT-BREAK-059; FC-005 | AssertRuleResult | fails |
| `BlockCommentInTheGapKeepsTheParenthesisOnItsOwnLine` (`/* */` on its own line; `/* */ )` on one line) | FMT-BREAK-059; FC-003, FC-019 | AssertRuleResult | passes |
| `MultiLineDocumentationCommentInTheGapKeepsTheParenthesisOnItsOwnLine` (Parse, None) | FMT-BREAK-059; FC-040 | AssertRuleResult | passes |
| `DisabledTextInTheGapKeepsTheParenthesisOnItsOwnLine` | FMT-BREAK-059; FC-020 | AssertRuleResult | passes |
| `ClosingParenthesisJoinsOnEveryAttributeTargetAndArgumentListOwner` (`assembly:`, type, method, `return:`, parameter, and lambda attributes; `nameof(M⏎)` inside an attribute argument; `[A(4⏎)] int a, int b`; `: base(1⏎)`; implicit `new(a⏎)`) | FMT-BREAK-059; FC-016, *Parents* | AssertRuleResult | fails |

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/SwitchExpressionArmLineStartTests.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RequirementExampleEveryArmStartsItsOwnLine` | FMT-BREAK-060 | AssertRuleResult | fails |
| `RequirementExampleCommentsBetweenArmsStayOnTheirArmsLine` | FMT-BREAK-060; FC-021 | AssertRuleResult | fails |
| `RequirementExampleSwitchExpressionInANonVerbatimInterpolationStaysOnItsLineInCSharp10` | FMT-BREAK-060, FMT-BREAK-044 | AssertRuleResult (C# 10) | passes |
| `RequirementExampleSwitchExpressionInANonVerbatimInterpolationGetsOneArmPerLineInCSharp11` | FMT-BREAK-060, FMT-BREAK-044 | AssertRuleResult (C# 11) | fails |
| `RequirementExampleCommaThatStartsALineBetweenArmsMovesBehindTheArmInFrontOfIt` | FMT-BREAK-038, FMT-BREAK-060 | AssertRuleResult | fails |
| `TrailingCommaThatStartsALineMovesBehindTheLastArm` | FMT-BREAK-038 | AssertRuleResult | fails |
| `ArmBehindAMultiLineArmValueStartsTheLineBehindIt` (block lambda, object initializer, raw string, wrapped argument list, cast lambda, `Foo(1⏎)` needing both joins) | FMT-BREAK-060; FC-022, FC-027 | AssertRuleResult | fails |
| `SwitchExpressionInAWhenClauseGetsOneArmPerLineOnBothLevels` | FMT-BREAK-060; FC-027 | AssertRuleResult | fails |
| `SingleArmWithATrailingCommaAndAnEmptySwitchExpression` | FMT-BREAK-060 (boundary) | AssertRuleResult | passes |
| `ArmsOnLinesOfTheirOwnStayAsTheyAre` | FMT-BREAK-060 (stable valid code) | AssertRuleResult | passes |
| `ArmsInsideAVerbatimAndARawInterpolationStartTheirOwnLines` | FMT-BREAK-060 | AssertRuleResult (verbatim under C# 10) | fails |
| `ArmsInAnActiveConditionalGroupSplitWhileDisabledTextStaysAsWritten` | FMT-BREAK-060; FC-020 | AssertRuleResult | fails |
| `ArmsStartTheirOwnLinesInAnExpressionBodyALambdaBodyAndAYieldReturn` | FMT-BREAK-060; *Parents* | AssertRuleResult | fails |
| `MultiLineDocumentationCommentBehindTheCommaOfAnArmIsStable` | FC-010, FC-040 (no tag: stability only, see below) | AssertSecondPassIsStable | passes |

Code-fix and parity tests (analyzer project):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests.FixJoinsTheClosingParenthesisOntoTheLastArgument` | RH5101-003; FC-007 | VerifyCodeFixWithEndOfLine (LF, CRLF; one pass) | fails |
| `RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests.FixJoinsTheClosingParenthesisOntoTheLastArgument` | RH5102-003; FC-007 | VerifyCodeFixWithEndOfLine | fails |
| `RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests.FixAllJoinsTheClosingParenthesesOfNestedAndSeparateLists` | RH5102-003; FC-008 | Verify (iterative + Fix All), LF and CRLF | fails |
| `RH5206SwitchExpressionBracesShouldBeAnchoredAnalyzerTests.FixPutsEachArmOnALineOfItsOwn` | RH5206-003; FC-007 | VerifyCodeFixWithEndOfLine | fails |
| `RH5206SwitchExpressionBracesShouldBeAnchoredAnalyzerTests.FixAllPutsEachArmOfNestedSwitchExpressionsOnALineOfItsOwn` | RH5206-003; FC-008 | Verify, LF and CRLF | fails |
| `RH5206SwitchExpressionBracesShouldBeAnchoredAnalyzerTests.FixPutsEachArmOnALineOfItsOwnInsideAVerbatimInterpolationBeforeCSharp11` | RH5206-003 | Verify with a C# 10 transform | fails |
| `RH5206SwitchExpressionBracesShouldBeAnchoredFormatterTests.VerifyFormatterPutsEachArmOfASwitchExpressionOnOneLineOnALineOfItsOwn` | FMT-BREAK-060; FC-013 | VerifyFormatter(source, fixed) | fails |

Existing tests changed. I searched for every changed output separately: lines that start with `)` across the formatter, analyzer, CLI, and Core test projects; `\n` followed by `)` inside `DataRow` strings; arms sharing a line (`=> …, … =>` outside `switch {`, and `}, x =>`); and names that mention a kept closing parenthesis or shared arms.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ThrowOperandPrecedenceExpressionBodyTests.SwitchExpressionGetterOperandStaysBare`: arms split | (incidental, untagged) | AssertRuleResult | fails |
| `StrandedDocumentationLineStartTests.ClosingBraceOfSwitchExpressionBehindStrayDocumentationCommentIsAlignedWithItsOpeningBrace`: arms split, `/// x` stays behind the last arm | FMT-INDENT-002 (unchanged tag) | AssertRuleResult | fails |
| `ArrayInitializerBraceLineTests.ElementsTheFormatterLaysOutOverSeveralLinesMakeTheInitializerMultiLine`: arms split | FMT-BREAK-046 (unchanged tag) | AssertRuleResult | fails |
| `AssignmentInsideArgumentListTests.SwitchExpressionAroundAssignmentKeepsListOneArgumentPerLine`: arms split | FMT-BREAK-047 (unchanged tag) | AssertRuleResult | fails |
| `AssignmentInsideArgumentListTests.LineBreakInFrontOfClosingParenthesisIsJoinedWhileArgumentsStayOnOneLine` (renamed from `…Stays…`): now `M(x += 1, y);` | FMT-BREAK-047, FMT-BREAK-059 | AssertRuleResult | fails |
| `NonVerbatimInterpolationLineBreakTests.SwitchExpressionInInterpolationIsBrokenInCSharp11`: arms split | FMT-BREAK-044, FMT-BREAK-060 (tag added) | AssertRuleResult (C# 11) | fails |
| `PrefixChainAnchorTests.LastLinkInFrontOfTheFirstWrappedLinkIsTheAnchorBehindARootThatSpansLines`: `2).Next.Next`, `.Self()` one column right under the second `.Next` (the root still spans lines) | SHARED-CHAIN-007 (unchanged tag) | AssertRuleResult | fails |
| `PositionalPatternClosingParenthesisBlankLineTests.SpecExampleKeepsBlankLineBeforeClosingParenthesisOfArgumentList`: input gains `// c`, as the changed FMT-BLANK-019 example does | FMT-BLANK-019 | AssertRuleResult | passes |
| `RH5102ArgumentsShouldBeOnSingleOrSeparateLinesFormatterTests.VerifyListWrappedOnlyInFrontOfClosingParenthesisIsJoinedWithoutAReport` (renamed from `…IsKeptWithoutAReport`): the formatter now gives `Call(1, 2);`; tag SHARED-DIAG-010 replaced by FMT-BREAK-059 (RH5102 no longer uses SHARED-DIAG-010) | RH5102-001, FMT-BREAK-059 | VerifyFormatter(source, fixed) | fails |
| `RH5206SwitchExpressionBracesShouldBeAnchoredAnalyzerTests.VerifyNoDiagnosticForArmsSharingALine`: summary only (FC-031); it no longer claims that no phase splits arms | RH5206-001 | Verify | passes |

## Scenarios (bug fix)

_N/A: behavior change._

## Not covered, and why

- **Existing tests left unchanged, after checking each:**
  - Every other `)` that starts a line in a test sits behind a `//` comment, a `///` comment, a directive, or disabled text, or belongs to a parameter list, a pattern, a tuple, a parenthesized expression, or a statement header. Examples: `EmptyWrappedListClosingDelimiterTests`, `ListAndHeaderAlignmentTests`, `StrandedDocumentationTokenSpacingTests`, `StrandedDocumentationCommentTextTests`, `ExpressionBodiedAccessorTests`, `DirectivePreservationTests`, the RH3002, RH5406, RH5401, RH7103, and RH7109 fixed sources, and the RH5106, RH5107, and RH5109 parameter lists.
  - `RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests.VerifyFixLeavesListsWhoseArgumentsAllStartOnOneLineAsWritten` keeps `M(1, 2⏎);`: the fix formats only the reported list (FC-030), and that list is unreported.
  - The RH5102 analyzer-only tests of `)` on its own line are unchanged: there is no analyzer change.
  - RH3106 and RH2006 fixed sources keep their one-line switch expressions, because those fixes do not format.
  - `UnsupportedSyntaxEntryPointTests` and `UnsupportedListSeparatorCommentTests` assert refusals.
  - The CLI tests hold no such shape.
- **Already pinned, no new test (`coverage-first.md`):**
  - Empty list with `//` in front of `)`, kept: `EmptyWrappedListClosingDelimiterTests` (invocation, object creation, `: this`, primary-constructor base, attribute).
  - A comment or directive between an arm and a comma that starts a line is refused (FMT-UNSUP-009): `UnsupportedListSeparatorCommentTests` row "Switch expression arms".
  - `#if` in the gap behind a comma: `UnsupportedListSeparatorCommentTests` and `ListWrapByElementsTests` hold `#endif⏎);`.
  - Whole-repository stability: `FormatterSelfHostingTests`.
- **Rare cells left out:**
  - `case nameof(X⏎) when b:` (FMT-BREAK-028) and `[A(1⏎)]` on an accessor (FMT-BREAK-024). The skeptic marked both "do not lock", and FMT-BREAK-024 leaves the accessor case undecided.
  - An argument list inside a query clause after the first. FMT-BREAK-059 names it, but the same counting rule is covered at every other depth, and the query form adds only FMT-BREAK-039's own bullet. If the auditor wants that cell, it is a one-row addition to `RemovedLineBreakDoesNotCountForTheConstructAround`.
- **`/** */` behind the comma of an arm** is asserted for stability only: `00-lead.md` row 9 drops the pre-existing blank-line question, so the exact output is not locked. The test carries no tag, because it verifies no requirement's output.
- **Node-level entry points (FC-028):** I added no direct `ReihitsuFormatter` node-level test. The RH5101, RH5102, and RH5206 fix tests reach the node-scoped formatting path, and the document path is covered by `AssertRuleResult`.
- **Matrices that do not apply:**
  - *Both sides of a removed token*: no token is removed. The FMT-BREAK-038 comma move is covered with a comment behind the moved comma (spec example) and a trailing comma.
  - *Documentation-comment ownership*: no declaration moves.
  - *Elastic trivia*: no node is built.
- **Failure classes that cannot reach the change:**
  - FC-018 and FC-036: no rename.
  - FC-014: no new rule.
  - FC-038 to FC-043: no shape is declared unsupported.
  - FC-044: no compiler-computed result.
  - FC-023, FC-024, FC-025, FC-029: no identifier, member-kind, or key/value logic is touched.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~ArgumentListClosingParenthesisJoinTests|FullyQualifiedName~SwitchExpressionArmLineStartTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~ThrowOperandPrecedenceExpressionBodyTests|FullyQualifiedName~StrandedDocumentationLineStartTests|FullyQualifiedName~ArrayInitializerBraceLineTests|FullyQualifiedName~AssignmentInsideArgumentListTests|FullyQualifiedName~NonVerbatimInterpolationLineBreakTests|FullyQualifiedName~PrefixChainAnchorTests|FullyQualifiedName~PositionalPatternClosingParenthesisBlankLineTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5101|FullyQualifiedName~RH5102|FullyQualifiedName~RH5206"
scripts/test.sh --project architecture
```

On the unchanged code, the formatter project shows 47 failures (40 new and 7 changed), the analyzer filter shows 8 failures (7 new and 1 changed), and the architecture suite passes.

## Follow-up candidates

_None new._ The candidates in `00-lead.md` stand.
