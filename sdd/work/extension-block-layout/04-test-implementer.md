Role: test implementer
Commit: be784d4
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the spec examples, the change doc's "after" outputs, and, for trivia and parent cells no example covers, from the class (or empty enum) analog that today's formatter gives under the same requirement. I probed those analogs with `scripts/format.sh` on class fixtures (`scratchpad/ti/cls`). No value was taken from patched code.

Every new test fails on this head for the run's own difference. Each failure is the glued brace, the `where` on the header line, RH5110 reporting nothing, or the RH5404 fix not being offered. No failure is a compile error or an unrelated layout. Totals on this head:

- `scripts/test.sh --project formatter`: 27 failed, all new.
- `scripts/test.sh --project analyzer`: 35 failed, all new. That is 31 from the full run plus the 4 RH5110-005 cells added after it.
- Architecture: 282 passed.

## Tests

Formatter, `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ExtensionBlockLayoutTests.cs` (new). Helper for every row: `AssertRuleResult`, which checks LF, CRLF, the second pass, and phase-level stability.

| Test | Requirement / failure class | Expected now |
|---|---|---|
| `ExtensionBlockBracesStartTheirOwnLines` | FMT-BREAK-002, FMT-BREAK-007 (spec example) | fails: braces glued |
| `EmptyExtensionBlockSpansTwoLines` | FMT-BREAK-002 (empty example) | fails: `{ }` kept |
| `EmptyExtensionBlockOverTwoLinesKeepsItsBraces` | FMT-BREAK-002; FC-003 (K&R empty next to Allman empty, which stays; no FMT-STRUCT-017 semicolon) | fails: `{` glued |
| `CommentInsideEmptyExtensionBlockStaysBehindItsOpeningBrace` | FMT-BREAK-002, FMT-BREAK-003; FC-019/FC-021 | fails |
| `CommentBetweenHeaderAndOpeningBraceStaysOnTheHeaderLine` | FMT-BREAK-002, FMT-BREAK-003; FC-021 (`/* */` on the header line, end-of-line `//`) | fails |
| `CommentsBehindOpeningBraceAndInFrontOfClosingBraceStayOnTheirLines` | FMT-BREAK-002, FMT-BREAK-003; FC-021 | fails |
| `DelimitedDocumentationCommentsNextToTheBracesStayOnTheirLines` | FMT-BREAK-002; trivia matrix `/** */` | fails |
| `DirectivesNextToTheBracesStayWhereTheyAre` | FMT-BREAK-002; FC-020 (`#if` behind `{`, `#pragma` in front of `}`) | fails |
| `ExtensionBlockHoldingARegionGetsItsOpeningBraceOnItsOwnLine` | FMT-BREAK-002; FC-020 (`#region`) | fails |
| `ExtensionBlockWithThreeMembersOnOneLineIsLaidOut` | FMT-BREAK-002, FMT-BREAK-007; *Picking the last element* (three members) | fails: `}` glued to the third member |
| `DocumentedFirstMemberStartsTheLineBehindTheOpeningBrace` | FMT-BREAK-002 | fails |
| `TwoExtensionBlocksOnOneLineAreEachLaidOut` | FMT-BREAK-002, FMT-BREAK-007; FC-026 | fails |
| `CommentBehindTheClosingBraceStaysBehindIt` | FMT-BREAK-002; FC-021 | fails |
| `OneLineExtensionBlockFollowedByASemicolonIsLaidOut` | FMT-BREAK-002, FMT-STRUCT-031 | fails: braces glued (the semicolon is already removed) |
| `ExtensionBlockWithoutReceiverNameIsLaidOut` | FMT-BREAK-002 | fails |
| `ExtensionBlockInsideAOneLineClassIsLaidOut` | FMT-BREAK-002; parents (top level, class on one line) | fails |
| `ExtensionBlockInsideAFileScopedNamespaceIsLaidOut` | FMT-BREAK-002; parents | fails |
| `ExtensionBlockInsideABlockNamespaceIsLaidOut` | FMT-BREAK-002; parents | fails |
| `ExtensionBlockConstraintClausesStartTheirOwnLines` | FMT-BREAK-002, FMT-BREAK-023 (spec example) | fails |
| `ConstraintClauseBehindABlockCommentStartsItsOwnLine` | FMT-BREAK-023; FC-021 | fails |
| `ConstraintClauseBehindAnEndOfLineCommentKeepsItsOwnLine` | FMT-BREAK-002, FMT-BREAK-023; FC-021 | fails: `{` glued |
| `ConstraintClauseBehindADirectiveKeepsItsOwnLine` | FMT-BREAK-002, FMT-BREAK-023; FC-020 | fails: `{` glued |
| `ConstraintClauseBehindADelimitedDocumentationCommentStartsItsOwnLine` | FMT-BREAK-023; trivia matrix `/** */` | fails: `{` glued. The blank line above `/** e */` is the class analog's (FMT-BLANK-011) and is already given today |
| `OpeningBraceGluedToAConstraintClauseStartsItsOwnLine` | FMT-BREAK-002 | fails |
| `ConstraintClauseBehindAWrappedParameterListStartsItsOwnLine` | FMT-BREAK-002, FMT-BREAK-023; FC-027 | fails |
| `ConstraintClausesOfASemicolonExtensionBlockStartTheirOwnLines` | FMT-BREAK-023 (semicolon-bodied block) | fails |

Formatter, `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterNodeBraceTests.cs`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ExtensionBlockTargetGetsItsBracesPlaced` | FMT-BREAK-002; FC-028 | `AssertFormatsTarget`: `FormatNodeInDocumentAsync` with two passes, plus `FormatNode` on the attached block, LF and CRLF. The node text is the class analog's, which I checked with a temporary class-target test (passed, then removed) | fails |

RH5404, `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs`. I rewrote 6 existing tests that asserted that no fix is offered. Old name → new name:

| Old | New |
|---|---|
| `VerifySingleLineExtensionBlockIsFlagged` | `VerifySingleLineExtensionBlockIsFlaggedAndFixed` |
| `VerifyEmptySingleLineExtensionBlockIsReportedOnItsKeywordWithoutCodeFix` | `VerifyEmptySingleLineExtensionBlockIsFixedToBracesOnTwoLines` |
| `VerifyGenericSingleLineExtensionBlockIsReportedOnItsKeywordWithoutCodeFix` | `VerifyGenericSingleLineExtensionBlockIsReportedOnItsKeywordAndFixed` |
| `VerifySingleLineExtensionBlockBehindAnotherTypeIsReportedOnItsKeywordWithoutCodeFix` | `VerifySingleLineExtensionBlockBehindAnotherTypeIsReportedOnItsKeywordAndFixed` |
| `VerifySingleLineExtensionBlockBehindAUsingDirectiveIsReportedOnItsKeywordWithoutCodeFix` | `VerifySingleLineExtensionBlockBehindAUsingDirectiveIsReportedOnItsKeywordAndFixed` |
| `VerifySingleLineTypeHoldingASingleLineExtensionBlockKeepsItsFixWhileTheBlockGetsNone` | `VerifySingleLineTypeHoldingASingleLineExtensionBlockAndTheBlockBothGetAFix` |

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySingleLineExtensionBlockIsFlaggedAndFixed` (LF, CRLF) | RH5404-001, RH5404-002, RH5404-003; FC-007 | `VerifyCodeFixWithEndOfLine` (one application equals the result) | fails: no fix |
| `VerifyEmptySingleLineExtensionBlockIsFixedToBracesOnTwoLines` (LF, CRLF) | RH5404-001, RH5404-002, RH5404-003 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyGenericSingleLineExtensionBlockIsReportedOnItsKeywordAndFixed` | RH5404-002, RH5404-003 | `Verify(source, fixed)` | fails |
| `VerifySingleLineExtensionBlockBehindAnotherTypeIsReportedOnItsKeywordAndFixed` | RH5404-002, RH5404-003; FC-030 (the other type is unchanged) | `Verify(source, fixed)` | fails |
| `VerifySingleLineExtensionBlockBehindAUsingDirectiveIsReportedOnItsKeywordAndFixed` | RH5404-002, RH5404-003 | `Verify(source, fixed)` | fails |
| `VerifySingleLineTypeHoldingASingleLineExtensionBlockAndTheBlockBothGetAFix` | RH5404-002, RH5404-003; FC-008 (nested diagnostics, Fix All) | `Verify` with 4 diagnostics + `GetCodeFixActionsAsync` (both offered) | fails |
| `VerifySpecificationExampleOfExtensionBlocksIsFixed` (LF, CRLF) | RH5404-003 (spec example); FC-008 | `Verify` (iterative + Fix All) | fails |
| `VerifyFixOfATypeLaysOutTheExtensionBlockInsideIt` (LF, CRLF) | RH5404-003 (change doc, change 6); FC-007 | `TryApplyCodeFixAtAsync` on `X`, then `Verify(result)` is clean | fails: braces glued |
| `VerifyFixOfAnExtensionBlockWithACommentInFrontOfItsOpeningBraceKeepsTheComment` (LF, CRLF) | RH5404-003; FC-021 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyFixOfAnEmptyExtensionBlockHoldingACommentKeepsTheComment` (LF, CRLF) | RH5404-003; FC-021 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyFixOfAnExtensionBlockOnTheHeaderLineOfItsClassConvergesInOnePass` (LF, CRLF) | FC-007, FC-009 (skeptic candidate 16); untagged | `Verify` + `ApplyCodeFixAsync` + `Verify(result)` clean; the exact layout is not asserted (thoenissen/Reihitsu#1446 non-goal) | fails: no fix |

RH5404 formatter parity, `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5404ElementMustNotBeOnSingleLineFormatterTests.cs`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFormatterFixesExtensionBlockViolations` | FMT-BREAK-002; FC-013 | `FormatterTestsBase<RH5404>.VerifyFormatter(source, fixed)` | fails |

RH5110, `tests/Reihitsu.Analyzer.Test/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.cs`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpecificationExampleOfExtensionBlocksIsReported` | RH5110-001 (spec example: header line, column of `extension`, column +4 not reported); FC-003 | `Verify(source)` | fails: 0 diagnostics |
| `VerifyExtensionBlockConstraintClausesAreFixed` (LF, CRLF) | RH5110-003; FC-008 | `Verify(source, fixed)` | fails |
| `VerifySpecificationExampleOfAnExtensionBlockIsFixed` (LF, CRLF) | RH5110-002, RH5110-003 (spec example); FC-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyExtensionBlockConstraintClauseTooDeepIsReportedAndFixed` | RH5110-001, RH5110-003; FC-003 (deeper side of the column) | `Verify(source, fixed)` | fails |
| `VerifyConstraintClauseOfASemicolonExtensionBlockIsReportedAndFixed` (LF, CRLF) | RH5110-001, RH5110-003 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifyExtensionBlockConstraintClauseBehindALeadingCommentIsJudgedByTheCommentColumn` | RH5110-001, SHARED-COMMENT-011; FC-003 | `Verify(source)` | fails: 0 diagnostics |
| `VerifyFixAllMovesTheClausesOfAnExtensionBlockAndOfAMethodInsideIt` (LF, CRLF) | RH5110-003; FC-008 (nested) | `Verify(source, fixed)` | fails: 1 of 2 diagnostics |
| `VerifyBlockCommentInFrontOfTheSemicolonOfAnExtensionBlockIsReportedWithoutCodeFix` (LF, CRLF) | RH5110-005; FC-003 | `VerifyNoCodeFixIsOffered` | fails: 0 diagnostics |
| `VerifyCommentBehindTheSemicolonOfAnExtensionBlockDoesNotWithholdTheFix` (LF, CRLF) | RH5110-003, RH5110-005; FC-003 | `VerifyCodeFixWithEndOfLine` | fails |

RH5110 formatter parity, `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineFormatterTests.cs`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFormatterFixesExtensionBlockViolation` | FMT-BREAK-023; FC-013 | `FormatterTestsBase<RH5110>.VerifyFormatter(source, fixed)` | fails: 0 diagnostics before formatting |

Existing tests that assert a changed output: I searched with `rg` for extension headers followed on the same line by `{` or `where` in every test project.

- Changed: only the 6 RH5404 tests renamed above. Each asserted that no fix is offered.
- Left as they are, because their extension blocks are already Allman, they run only an analyzer, or their fix does not format: `VerifyTheRequirementExampleIsReported` and `VerifyMultiLineExtensionBlockIsNotFlagged` (RH5404), the RH8032/RH8033 tests (their fixes do not call the formatter), `PlaygroundFormatterTests` (Allman input, or compared with tree-level output), and `LineBreakRewriterTests` (Allman).

## Scenarios (bug fix)

_N/A._ This is a behavior change.

## Not covered, and why

- **Skeptic candidate 18 (RH5404 on `extension(int value) { … };` and `… } /* c */ ;`).** RH5404 reports neither today, under LF and CRLF. `RH5404ElementMustNotBeOnSingleLineAnalyzer.OnDeclaration` returns for every `TypeDeclarationSyntax` with a `SemicolonToken`, and `ExtensionBlockDeclarationSyntax` is one. So neither side of the RH5404-004 guard is reachable for a block, and I wrote no test. This disagrees with the RH5404-001 text for an extension block; see *Follow-up candidates*. The RH5110-005 side of the same gap is reachable once RH5110 reports blocks, and is covered above.
- **Allman block, and clause already in its column, staying unchanged (stable side).** Already pinned by:
  - `OneLineClassBodyMembersFullPipelineTests.SeparatesMembersInExtensionBlock`, `ExpressionBodiedOperatorTests.VoidOperatorInExtensionBlockConvertsToExpressionStatement`, `DeclarationClosingBraceSemicolonRemovalTests.SpecificationExampleOfExtensionBlockAndNamespaceLosesTheSemicolon`, and `CommentBeforeBraceBlankLineTests.RemovesBlankLineBetweenCommentAndBothBracesOfExtensionBlock`;
  - `ConstraintClauseAlignmentTests.ConstraintsOfTypeMethodAndExtensionBlockAlignUnderFirstConstraint`;
  - for RH5404, `VerifyMultiLineExtensionBlockIsNotFlagged`.
- **Skeptic candidate 7 (`/* c */ {` and `/* d */ }` glued at line starts).** Pinned by `GluedCommentBlankLineTests.RemovesBlankLinesAboveCommentsGluedToExtensionBlockBraces`, which must stay green.
- **Parents other than a non-generic top-level static class.** Nested, generic, or non-static classes, a namespace, and a block inside a block do not compile (CS9283, CS9282, CS7014, per the skeptic), so they are rare. The test covers the compiling parent at top level, in a file-scoped namespace, in a block namespace, and written on one line.
- **RH5110 comment-led line: only one block test.** The comment and column logic is shared. `rg -n "AnalyzeConstraintClauses\(" src/Reihitsu.Analyzer/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.cs` shows every handler calling `AnalyzeConstraintClauses`, and the new extension handler will call it too. Both sides of SHARED-COMMENT-011 are in one fixture.
- **Matrices that do not apply.**
  - *Both sides of a removed token*: the change removes no token. The semicolon removal is FMT-STRUCT-031's, already covered for blocks, and `OneLineExtensionBlockFollowedByASemicolonIsLaidOut` adds it on a one-line block.
  - *Documentation-comment ownership*: no declaration's first token moves.
  - *Tokens that touch*: no fix builds a node.
  - *Picking the last element*, "same element written twice": two identical members do not compile. FC-026 is covered by two blocks on one line.
- **Failure classes that cannot reach the change.**
  - FC-018 and FC-036: no rename.
  - FC-022 to FC-025: the change touches only the gaps around the block's braces and its `where` keyword, not literals, identifiers, `partial`, or bodies.
  - FC-006: the formatter parses at the latest version, so no gate changes.
  - FC-011: no loop is added.
  - FC-014: existing rules.
  - FC-038 to FC-043: no shape is declared unsupported. FMT-UNSUP-023's extension-block region positions are unchanged, and `ExtensionBlockHoldingARegionGetsItsOpeningBraceOnItsOwnLine` stays outside the refused positions.
  - FC-044: no modelled result.
  - FC-033 and FC-034: no reproduction.
  - FC-035: expected values come from specs and analogs.
  - FC-037: no comment-only change.
- **Covered by structure, not by its own test.**
  - FC-012: every `AssertRuleResult` row runs the phase-level stability check.
  - FC-031: summaries and comments are the implementer's and cleaner's job. The skeptic named the RH5404 fix's guard comment and the `DeclarationBraceLineBreakRewriter` summary.
  - FC-015 and FC-016: the kind-list drift was decided narrowly by the lead (decision 7). Record structs stay out of RH5110 (thoenissen/Reihitsu#1844).

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.ExtensionBlockLayoutTests|FullyQualifiedName~Reihitsu.Formatter.Test.Unit.ReihitsuFormatterNodeBraceTests.ExtensionBlockTargetGetsItsBracesPlaced"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5404ElementMustNotBeOnSingleLine|FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLine"
scripts/test.sh --project formatter --filter "FullyQualifiedName~GluedCommentBlankLineTests|FullyQualifiedName~ConstraintClauseAlignmentTests|FullyQualifiedName~OneLineClassBodyMembersFullPipelineTests|FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests"
```

## Follow-up candidates

- **RH5404 on an extension block followed by a semicolon (outside the run's changed outputs).** RH5404-001 says the analyzer MUST report an extension block whose braces are on one line. RH5404-004 lists only class, struct, interface, record, record struct, and union as the kinds that are not reported when they have a semicolon, and concludes "the reported declaration that owns one is an enum". But the analyzer also skips `static class X { extension(int value) { public int D => value; }; }`: an `ExtensionBlockDeclarationSyntax` is a `TypeDeclarationSyntax`, and `OnDeclaration` returns for any of those with a `SemicolonToken`. This was observed on this head, and it was the same before the run. Either the spec should name the extension block in RH5404-004's list, or the analyzer should report the block. The input is rare.
