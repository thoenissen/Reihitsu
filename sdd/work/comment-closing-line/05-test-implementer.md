Role: test implementer
Commit: 1933fecd60b61ab99f88fd9acc175a09af48261f (tests; this handover is the commit behind it)
Verdict: tests written

On the unchanged production code, 115 of 2182 formatter tests, 44 of 2190 analyzer tests, and the 1 CLI test of the classes below fail (cases, data rows counted), each because the shape is not refused, the fix is still offered, or the line break is missing. All other cases pass. `scripts/test.sh --project architecture`: 368 passed.

To check that the expectations can be met, I ran the same classes on a throwaway copy with a stand-in for the change: all 2182, 2190, and 1 pass there. The expected values come from the specs and the change doc. Where a test failed on the copy, I corrected the test only from a requirement; those places are listed under *Corrected while checking*. The copy is no proposed fix and is deleted.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `UnsupportedCommentClosingLineCodeTests`: 4 specification examples | FMT-UNSUP-026, -001 | `AssertUnsupportedFor`, `AssertSupported` | 3 fail, the "other lines" example passes |
| same: `EveryTokenOfAStatement…` (31 rows), `EveryTokenOfADeclaration…` (20 rows): the token kinds and positions, the deleted special cases among them | FMT-UNSUP-026 | `AssertUnsupportedFor` | fail |
| same: `CodeBelowTheClosingLine…`, `CodeBehindACommentOnOneLine…`, `TextThatOnlyLooksLike…`, `EndOfTheFile…` | FMT-UNSUP-026 (other sides) | `AssertSupported` | pass |
| same: five terminators, whitespace behind `*/`, which of several comments is reported, interpolation hole, active branch of `#if` | FMT-UNSUP-026 | `AssertUnsupportedFor` | fail |
| same: `CommentAnotherRequirementRefusesKeepsItsReason` (6 rows) | FMT-UNSUP-026 | `AssertUnsupportedFor` | pass |
| same: `ShapeThatStartsFirstInTheTextIsReported` | FMT-UNSUP-026, -001 | `AssertUnsupportedFor` | fails |
| same: `EveryEntryPointRefusesTheWholeInput`: `FormatDocumentAsync`, `FormatNode`, `FormatNodeInDocumentAsync`, `FormatNodeInDocumentWithContextAsync`, both forms of `FindUnsupportedSyntax` (`FormatSyntaxTree` runs in every `AssertUnsupportedFor`) | FMT-UNSUP-026, -002, -007 | `AssertReportsComment` | fails |
| same: `TargetThatHoldsOnlyTheCommentOrOnlyTheCodeIsFormatted` / `TargetWithTheCommentInItsLeadingTriviaIsRefused` | FMT-UNSUP-026, -003 | | pass / fails |
| same: `FieldSplitNextToAMember…` (7 rows) / `FieldSplitBesideAMember…` | FMT-UNSUP-026, FMT-PIPE-039; the first also FMT-PIPE-029 | | fail / passes |
| `CodeBehindCommentClosingLineTests` | FMT-STRUCT-012, -015, -026, FMT-UNSUP-005 | `AssertRuleResult` | fail; the rows with a one-line or `//` comment, and with a line break already there, pass |
| `UsingDirectiveCommentClosingLineTests` | FMT-USING-005, -007, FMT-UNSUP-005 | `AssertRuleResult` | same split |
| `ReihitsuFormatterUsingDirectivesTests.CodePutBehindACommentOverSeveralLinesStartsTheNextLine` | FMT-USING-005, -007, FMT-UNSUP-005 | `AssertOrganizes` | fail |
| `RH7203…AnalyzerTests.FixStartsTheLineBelowACommentOverSeveralLinesWithTheCodeItPutsThere` | RH7203-004, FMT-USING-005, -007, FMT-UNSUP-005 | `VerifyCodeFixWithEndOfLine` | fail (no fix offered today) |
| `RH7203…FixKeepsADirectiveBehindTheClosingLineOfItsComment` | RH7203-004, FMT-USING-005 | same | pass |
| `RH7203…DirectiveThatWouldLeaveTheClosingLine…WithoutFix` | RH7203-004, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | pass |
| `RH7201…FixStartsTheLineBelowACommentOverSeveralLines…` | RH7201-004, FMT-USING-005, FMT-UNSUP-005 | `Verify` | passes (the blank line between groups is there today) |
| New no-fix tests of the change doc's section 5 in the analyzer classes of RH5110, RH5206, RH5301, RH5302, RH5303, RH5308 | SHARED-FIX-010 and RH5110-001, RH5206-001, RH5301-001, RH5302-002, RH5303-003, RH5308-002 | `VerifyNoCodeFixIsOffered` | fail |
| `CliCommentClosingLineEndToEndTests` (message, 5,15, exit code 2, file unchanged) | FMT-UNSUP-026 | `Program.Main` | fails |
| `ConstraintClauseWhereJoinTests.SpecExampleConstraintBehindACommentOnOneLine`, `DocumentationCommentThatDocumentsNothingLineBreakTests.SpecExampleStatementBehindADocumentationCommentOnOneLine` (changed examples without a test) | FMT-BREAK-037, FMT-BREAK-006 | `AssertRuleResult` | pass |

`AssertRuleResult`, `AssertUnsupportedFor`, and `AssertSupported` cover LF and CRLF; `AssertRuleResult` also covers the second run (FMT-PIPE-004).

## Existing tests changed

Over all test files, 234 methods are gone (deleted or renamed), 135 are new (added or renamed), and 66 are changed in place.

**1. Subject deleted by the change.** Decided by answer 1A of the first batch and the change doc's *Special cases, Deleted* (FMT-BREAK-006, -019, -033, SHARED-COMMENT-012). Files deleted: `StatementBehindMultiLineCommentTests`, `SwitchSectionBehindMultiLineCommentTests`, `ChainLinkBehindMultiLineCommentTests`. Its test about a `//` comment moved to `LineBreakInFrontOfTokenTests`.

**2. The input holds the shape and its layout behind the comment was the subject.** Decided by FMT-UNSUP-026; removed. Each position is a row of the new refusal class, or the test had a twin with a one-line comment.
- Line breaks: `AccessorListAccessorLineBreak`, `ConstraintClauseLineBreak` (7), `ConstraintClauseWhereJoin` (`TypeParameterBehind…`), `ConstructorInitializerColonJoin` (`KeywordBehind…`), `LineBreakInFrontOfToken` (`LaterCall…`), `ListWrapByElements` (2), `SwitchSectionLineStart` (2), `OneLineClassBodyMembers`, `PipelineRequirement`.
- Blank lines: `HeaderBlankLine`, `MemberBlankLine` (2), `PositionalPatternClosingParenthesis`, `MultiLineGluedCommentBlankLine` (about 39; 9 of them live on with one-line comments in `GluedCommentBlankLineTests`; 3 stay).
- Spacing: `CommentTouchesCodeSpacing`, `LabelColonSpacing`, `MultiLineCommentGapSpacing` (2).
- Columns: `CommentLedFirstTokenAnchor` (2), `CommentLedLineAlignment`, `PrefixChainAnchor`, `StrandedDocumentationLineStart`, and the hole-anchor classes' cells behind a comment's end line (36; the cells behind a verbatim string's end line stay). FMT-INDENT-030 behind a comment owned by the token in front stays pinned by `ReihitsuFormatterNodeColumnTests`.
- Field split: `ReihitsuFormatterFieldSplitTests` (9, the removed FMT-PIPE-029 examples).
- Data rows: `OpeningBracketSpacing`, `OpeningBracketCommentSpacing`, `OrderByClauseLayout`, `PrimaryConstructorBaseList`, `SwitchSectionBlockBehindComment`.

**3. The specification example changed.** The test follows the new example: `CommentTouchesCodeSpacingSpecExample` (FMT-SPACE-042, -046), `OpeningBracketCommentSpacing` (FMT-SPACE-045), `ConstraintClauseWhereJoin` (FMT-BREAK-037), the deconstruction test (FMT-BREAK-006), `DocumentationCommentThatDocumentsNothingLineBreak` (FMT-BREAK-006, -033, -034, -035), `EmbeddedStatementLineBreak` (FMT-BREAK-073, -074), `EnumMemberLineStart` (FMT-BREAK-065), `SwitchSectionBlockBehindComment` (FMT-BREAK-103), `SwitchSectionLineStart` (FMT-BREAK-033), `ReihitsuFormatterCommentLineEnding.OnlyLineBreak…` (FMT-PIPE-007), `GluedCommentBlankLine.Classifies…` (FMT-BLANK-018).

**4. Another subject; the shape stood only in the input.** The purpose stays, and the input has a line break behind the comment or a one-line comment. Decided by FMT-UNSUP-026 (other side).
- Formatter: `ArrayInitializerBraceLine`, `AutoPropertyTrailingComment`, `BracedSwitchSectionCommentLayout`, `ChainGapJoin`, `CommentLineEndWhitespace`, `DeclarationClosingBraceSemicolonRemoval`, `DelimitedDocumentationRelocation`, `DocumentationCommentThatDocumentsNothing`, `ForHeaderStackedConstruct`, `InitializerLeadingComma`, `OrderByClauseLayout`, `RawStringTabIndentation`, `ReihitsuFormatterCommentLineEnding`, `SwitchSectionBehindClosingBrace`, `SwitchSectionBlockBehindComment`, `SwitchSectionLineStart`, `SeparatedListComma…`, `TupleTypeLayout`, `UnsupportedListSeparatorComment`, `WrappedDeclarationAccessorListLayout`, the hole-anchor classes, `PhaseLineBreakOwnership`, `ReihitsuFormatterDetachedRoot`, `ReihitsuFormatterMaximumLineLength`.
- Analyzer: RH3004 `BraceComment`, RH5403 `FixKeepsTheColumn…`, RH5404 `ATabInside…`.

**5. Re-routed to `OrganizeUsingDirectivesInDocumentAsync`.** Decided by FMT-UNSUP-002: it refuses no input, so FMT-USING-005, -009, and -013 still hold there. `UsingDirectiveOrdering` (3), `UsingDirectiveDocumentationComment` (1), and the rows of `UsingDirectiveCommentLineStart` became three tests in `ReihitsuFormatterUsingDirectivesTests`.

**6. Reported without fix now.** Decided by SHARED-FIX-010 and the change doc's section 5; the diagnostic assertion stays. RH3004 `MovedStrings`, RH3202 `SharedLine`, RH5110 `TextAroundTheSemicolon`, RH5201 `Analyzer` and `FirstCall`, RH5301, RH5303, RH5304, RH5412, RH5417 (`Analyzer`, `ClosingBrace`), RH7101.

**7. Analyzer-formatter parity tests.** The formatter refuses the input, so only the report is asserted (FMT-UNSUP-026): RH5110 (3), RH5301 (3), RH5303, RH5304, RH5404, RH7304. Removed because the same report or layout is pinned elsewhere: RH5201 formatter class (6), RH5303 analyzer class (4), RH5303 and RH5304 `VerifyFormatterAligns…`, RH5010 (one-line twin).

**8. Fix stays, expectation written out.** RH5304 `VerifySplitAssignmentNextToComplexElement…`: the fix formats only the reported assignment, which does not hold the comment (FMT-UNSUP-003, RH5304-004; change doc, section 6). It compared with the whole-document output, which is now refused, and has an explicit fixed source instead. The RH5303-005 and RH5304-004 examples behind a comment stay pinned as offered.

## Corrected while checking

- `/** a⏎b */` behind a using directive that becomes the last one above a *type* moves above its directive (FMT-USING-007, FMT-DOC-015). The rows over comment kinds use a namespace behind the block, where it documents nothing.
- `/** a⏎b */` behind the `;` in an accessor block keeps the block (it stands before the closing brace, FMT-STRUCT-012), so that row is dropped. The unchanged code does the same.
- A comment behind a *field's* attribute list keeps the reason of FMT-UNSUP-004; the two attribute rows use a type.
- RH5304, group 8: my first version expected no fix.

## Not covered, and why

- RH7202 and RH7204 to RH7207 on the new line break: their fixes reach the using phase through the same entry point, `OrganizeUsingDirectivesInDocumentAsync`, which is tested directly.
- RH3209 on section 7 and RH5405 on section 10: 04 measured both as the same before and after; no test of mine runs them.
- Core, Tooling, and Playground tests: I searched them for a `*/` with code behind it, but did not run them or judge each hit. The validator's full run decides.
- No `SyntaxNotSupportedException` throw site was checked; the change doc adds none.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~UnsupportedCommentClosingLineCodeTests|FullyQualifiedName~CodeBehindCommentClosingLineTests|FullyQualifiedName~UsingDirectiveCommentClosingLineTests|FullyQualifiedName~ReihitsuFormatterUsingDirectivesTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~ClosingLineOfAComment|FullyQualifiedName~IsReportedWithoutFix|FullyQualifiedName~RH7201|FullyQualifiedName~RH7203|FullyQualifiedName~RH5304"
scripts/test.sh --project cli --filter "FullyQualifiedName~CliCommentClosingLineEndToEndTests"
scripts/test.sh --project architecture
```

The other changed classes are those of `git show --stat 1933fecd60b61ab99f88fd9acc175a09af48261f`.

## Notes for the lead

- My session carried background lines that hint at an answer ("declare the shape unsupported", "as recommended"). I did not use them; I worked from `00-lead.md` and the specs.
- By mistake, an empty path list made one `scripts/format.sh` run cover the whole repository and one CLI run cover the whole project (703 passed, 1 skipped). The format run changed only my three new files.
- Two early runs on the throwaway copy are missing from `timing.log`; the later `Debug` rows in it are runs on that copy.
- For the implementer: the second layout in `ReihitsuFormatter.SplitField.cs` seems unreachable once the shape is refused. I read this from the changed maximum-line-length scenario, which now lays out once instead of twice, and did not prove it.

## Follow-up candidates

_None._
