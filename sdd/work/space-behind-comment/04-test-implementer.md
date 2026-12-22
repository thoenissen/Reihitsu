Role: test implementer
Commit: 9fcc60ea7d54c68467834ff7148e0b0b5f4951eb (production code as on `main`)
Verdict: tests written

No intended fix, suspected cause, or hoped-for verdict was in the prompt. Both issues share one requirement, so the tests are listed under the first.

## thoenissen/Reihitsu#2040

### Tests

New classes: `OpeningBracketCommentSpacingTests` (formatter, `Regression/Spacing`), called `OBC` below, and `RH3202ExpressionStyleMethodsShouldNotBeUsedParenthesisCommentTests` (analyzer, `Formatting`; a class of its own because RH2111 limits the existing one to 3000 lines). `AssertRuleResult` checks LF, CRLF, a second pass, and the stability of every phase.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| OBC `SpecExampleCommentBehindAnOpeningBracketIsFollowedByOneSpace`, `SpecExampleCommentBehindAnArrowAndAFunctionPointersBracketIsFollowedByOneSpace` | FMT-SPACE-045 | `AssertRuleResult` | fails |
| OBC `SpecExampleTokenThatTakesNoSpaceStaysTightBehindTheComment` | FMT-SPACE-045, FMT-SPACE-013, FMT-SPACE-008 | `AssertRuleResult` | passes |
| OBC `SpecExampleGapWithALineBreakIsLeftAsWritten` | FMT-SPACE-045, FMT-SPACE-001 | `AssertRuleResult` | passes |
| OBC `CommentBehindAParenthesisInAStatementIsFollowedByOneSpace` (26 rows), `CommentBehindABracketOrAnArrowInAStatementIsFollowedByOneSpace` (12), `TokenWithARuleOfItsOwnBehindTheCommentGetsOneSpace` (15), `CommentBehindABracketOfAMemberIsFollowedByOneSpace` (11), `CommentBehindABracketOfATopLevelDeclarationIsFollowedByOneSpace` (7); each row written without a space, with one, and with three | FMT-SPACE-045; FC-016, FC-027 | `AssertRuleResult` | fails |
| OBC `OneSpaceStandsBehindTheLastCommentOfTheGap` (6 rows) | FMT-SPACE-045, FMT-SPACE-013 | `AssertRuleResult` | fails |
| OBC `ClosingBracketBehindTheCommentStaysTight` (4 rows) | FMT-SPACE-045; FC-003 | `AssertRuleResult` | passes |
| OBC `DocumentationCommentInFrontOfATokenThatTakesNoSpaceStaysTight` (5 rows) | FMT-SPACE-045, FMT-SPACE-014 | `AssertRuleResult` | passes |
| OBC `GapThatEndsItsLineBehindTheCommentIsLeftAsWritten` (a `//` comment, an `#if` group) | FMT-SPACE-045, FMT-SPACE-001; FC-020, FC-021 | `AssertRuleResult` | passes |
| OBC `DocumentationCommentBehindTheCommentStartsItsOwnLine` | FMT-SPACE-045 | `AssertRuleResult` | passes |
| OBC `CallThatTheSpaceMakesLongerThanTheMaximumIsWrapped`, `CallThatTheSpaceMakesAsLongAsTheMaximumStaysOnItsLine` | FMT-SPACE-045, FMT-BREAK-077; FC-003 | `AssertRuleResult` with a maximum length | fails |
| RH6009 formatter tests, `VerifyFormatterSeparatesThePropertyPatternBraceFromACommentBehindABracket` (2 rows) | FMT-SPACE-045, RH6009-001; FC-012, FC-013 | `VerifyFormatter` | fails |
| RH3202 parenthesis comment tests, `VerifyFixWritesOneSpaceBehindACommentThatFollowsAParenthesisInTheBody` (LF, CRLF) | SHARED-FIX-007; FC-007, FC-028 | `VerifyCodeFixWithEndOfLine` | fails |
| The same class, `FixAllCorrectsEveryDiagnostic` (inherited, its scenario holds such comments) | FC-008 | `GetFixAllScenario` | fails |

Existing tests changed. All fail now, except the three marked *passes*.

- `HoleAnchorInStatementColumnAlignmentTests` (20), `LambdaHoleAnchorInStatementColumnAlignmentTests` (23), `HoleAnchorOnUnmovedLineAlignmentTests` (6): the comment's last line is one character shorter and has a space behind `*/`, in input and output, so the anchor keeps its column in both, and no expected block line changes.
- `HoleAnchorOnUnmovedLineAlignmentTests.AnonymousMethodBehindTightCommentEndLineLeftOfShiftIsAlignedUnderDelegate`: renamed from `…BehindSpacedComment…`. Its input is now tight, so the spacing phase still moves the anchor, and column 6 in its summary still holds. Its tag FMT-SPACE-013 became FMT-SPACE-045.
- Expected space added: `HorizontalSpacingRequirementTests`, `FieldDeclarationSplitTests` (2), and the RH2001, RH3004, RH5111, RH5112, and RH7101 (2) tests the skeptic lists. In the RH5112 test and in `ParenthesizedNestedConditionalLayoutTests` (tag FMT-SPACE-045 added), the lines aligned to the code move one column. `MultiLineCommentGapSpacingTests`: test renamed to `…StaysAsBehindSingleLineComment`, tag FMT-SPACE-013 became FMT-SPACE-045.
- Stable input now holds the space: `ListWrapByElementsTests`, `ConstraintClauseLineBreakTests`, `IndexerParameterListJoinTests` (also the row for the mode `None`, expected value only), `AttributeListStructuralFinalOutputTests`, `UnsupportedDeclarationHeadCommentTests`, `UnsupportedTypePartCommentTests`, `CliDeclarationHeadCommentEndToEndTests`, `CliTypePartCommentEndToEndTests`.
- Text follows the updated spec example (*passes*): `UnsupportedUnownedGapCommentTests`, `UnsupportedLinkDotNameCommentTests` (2).

Left unchanged, because they assert no changed output: `UnsupportedDeclarationHeadCommentTests` 540-542 (only that the input is not refused); the RH3002 tests with `(/* a */c` and `[/* a */a` and the RH6006 test with `( /* keep */0)` (text-only fixes).

### Failure reasons checked

158 failures now: formatter 81 (new class) and 62 (existing), analyzer 13, CLI 2. Compared by script, the formatter's expected and actual texts differ only in the space behind the comment and in line indentation, except the wrap test, whose actual text is the unwrapped line. The analyzer diffs show the same missing space, read one by one. The CLI tests fail with exit code 1, because `--check` reports the spaced file. No expected value comes from patched code.

The row inputs compile (`scripts/compile-fixture.sh`), apart from CS9401 on the `unsafe` methods, which the script cannot compile.

### Not covered, and why

- Code aligned to the code behind the comment, wrapped lists, chains, and blocks: pinned by the changed RH5112, `ParenthesizedNestedConditionalLayoutTests`, `IndexerParameterListJoinTests`, and hole-anchor tests.
- `/** */` in front of a node: `IndexerParameterListJoinTests.DocumentationCommentBehindTheOpeningBracketKeepsTheListSplit` pins it for `[`; the documentation phase is not changed. Not repeated for each bracket.
- Alignment comma: `InterpolationAlignmentSpacingReproTests.SpaceAfterCommentFollowingAlignmentCommaIsRemoved`, and the spec example.
- No comment in the gap: the existing FMT-SPACE-004 tests.
- An ordinary comment in the leading trivia of the next token on one line: the parser does not produce it (skeptic), so no caller reaches it.
- FC-006, FC-011, FC-038 to FC-043, and the catalog matrices about removed tokens, built nodes, picked elements, types, cost, and ordering: the change edits whitespace in one gap only.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~OpeningBracketCommentSpacingTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~HoleAnchorInStatementColumnAlignmentTests|FullyQualifiedName~HoleAnchorOnUnmovedLineAlignmentTests|FullyQualifiedName~ConstraintClauseLineBreakTests|FullyQualifiedName~IndexerParameterListJoinTests|FullyQualifiedName~ListWrapByElementsTests|FullyQualifiedName~ParenthesizedNestedConditionalLayoutTests|FullyQualifiedName~HorizontalSpacingRequirementTests|FullyQualifiedName~MultiLineCommentGapSpacingTests|FullyQualifiedName~AttributeListStructuralFinalOutputTests|FullyQualifiedName~FieldDeclarationSplitTests|FullyQualifiedName~UnsupportedDeclarationHeadCommentTests|FullyQualifiedName~UnsupportedLinkDotNameCommentTests|FullyQualifiedName~UnsupportedTypePartCommentTests|FullyQualifiedName~UnsupportedUnownedGapCommentTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveMoreTests|FullyQualifiedName~RH2001PrivateAutoPropertiesShouldNotBeUsedTriviaTests|FullyQualifiedName~RH6009OpeningBracesMustBeSpacedCorrectly|FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedParenthesisCommentTests|FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests|FullyQualifiedName~RH5112Wrapped|FullyQualifiedName~RH7101DoNotCombineFieldsCommentAndDirectiveTests"
scripts/test.sh --project cli --filter "FullyQualifiedName~CliDeclarationHeadCommentEndToEndTests|FullyQualifiedName~CliTypePartCommentEndToEndTests"
```

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1556

Covered by the tests above: the first spec example, and the rows `In front of the attribute list of a parameter`, `In front of the attribute list of an indexer's parameter`, `In front of the attribute list of a type parameter`, and `Attribute list of a lambda`. All fail now.

## Whole run

`scripts/test.sh --project architecture`: 367 passed. FMT-SPACE-045 now has covering tests.
