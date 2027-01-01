Role: test implementer
Commit: f64e028edf99b755c7a8cb86d2b40530117f21c5
Verdict: tests written

The analyzer test project does not compile on this commit until the four types of RH5122 and RH5123 exist. The tests were run in a scratch worktree, deleted since, with stand-ins for these types that report and register nothing, and the two rules' message texts. Every expected value comes from a spec example or was derived by hand from the requirement named; none was taken from an implementation.

## Tests

All layout and code-fix tests run under LF and CRLF unless the helper column says otherwise. *red* was seen against the stand-ins: for the two rules the marked diagnostics are missing (`expected "n" actual "0"`, no compile error), or the fix is not offered; for the existing rules, only the column of the label differs.

`tests/Reihitsu.Analyzer.Test/Formatting/RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzerTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LabelBehindOtherCodeIsReported` | RH5122-001, RH5122-002 | `Verify` | red |
| `LabelsOnLinesOfTheirOwnAreNotReported` | RH5122-001 | `Verify` | passes with the stand-in |
| `LabelBehindEveryKindOfStatementIsReported` | RH5122-001 | `Verify` | red |
| `LabelBelowACommentOrADirectiveIsNotReported` | RH5122-001 | `Verify` | passes with the stand-in |
| `LabelInDisabledTextIsNotReported` | RH5122-001 | `Verify` | red |
| `EveryNestedSwitchIsChecked` | RH5122-001 | `Verify` | red |
| `NonVerbatimInterpolationIsNotReportedBeforeCSharp11` | RH5122-006 | `Verify`, C# 10 | passes with the stand-in |
| `VerbatimInsideNonVerbatimInterpolationIsNotReportedBeforeCSharp11` | RH5122-006 | `Verify`, C# 10 | passes with the stand-in |
| `NonVerbatimInterpolationIsReportedInCSharp11` | RH5122-006 | `Verify`, C# 11 | red |
| `VerbatimInterpolationIsReportedInEveryLanguageVersion` | RH5122-006 | `Verify`, C# 10 and 11 | red |

`tests/Reihitsu.Analyzer.Test/Formatting/RH5122SwitchLabelsMustStartOnTheirOwnLineCodeFixTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `OnlyTheLineOfTheLabelMoves` | RH5122-003 | Fix All in one iteration | red |
| `LabelStandsUnderTheClosestLabelThatStartsItsLine` | RH5122-004 | Fix All in one iteration | red |
| `OnlyALabelOfTheSameSwitchGivesTheColumn` | RH5122-004 | Fix All in one iteration | red |
| `FixAllMovesTheLabelsOfNestedSwitchesInDocumentOrder` | RH5122-004, SHARED-FIX-002 | Fix All in one iteration | red |
| `InnerLabelFixedAloneStandsOneLevelBelowTheLineOfItsBrace` | RH5122-004 | `TryApplyCodeFixAtAsync` | red |
| `LabelsOfOneSwitchGetOneColumnInEveryOrder` (six orders) | RH5122-004 | `ApplyCodeFixesAtInOrderAsync` | red |
| `GapWithoutWhitespaceAndWithSeveralSpacesIsReplaced` | RH5122-003, RH5122-004 | Fix All in one iteration | red |
| `LabelBehindACommentGivesNoColumn` | RH5122-004 | `VerifyCodeFixWithEndOfLine` | red |
| `LabelsAroundDisabledTextAreMoved` | RH5122-003, RH5122-004 | Fix All in one iteration | red |
| `LabelOfATopLevelSwitchIsMoved` | RH5122-004 | `Verify`, console application | red |
| `LabelInAnInterpolatedStringThatSpansLinesIsMoved` | RH5122-004, RH5122-005 | Fix All in one iteration | red |
| `TabOnTheLineOfTheBraceBecomesASpaceInTheColumn` | RH5122-004, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | red |
| `FixIsWithheldForACommentOrAStraySemicolonInFrontOfTheLabel` | RH5122-005 | `VerifyNoCodeFixIsOffered` | red |
| `FixIsWithheldForADocumentationStyleCommentInFrontOfTheLabel` | RH5122-005 | `VerifyNoCodeFixIsOffered` | red |
| `FixIsOfferedBehindASemicolonThatEndsAnotherStatement` | RH5122-005 | `VerifyCodeFixWithEndOfLine` | red |
| `FixIsOfferedBehindALabeledEmptyStatement` | RH5122-005 | `VerifyCodeFixWithEndOfLine` | red |
| `FixIsWithheldForACommentOnTheLineTheFixSplits` | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | red |
| `FixIsWithheldInsideCodeReportedForStandingOnOneLine` | RH5122-007 | `VerifyNoCodeFixIsOffered` | red |
| `FixIsWithheldInsideEveryFunctionBodyOnOneLine` (six rows, LF) | RH5122-007 | `VerifyNoCodeFixIsOffered` | red |
| `FixIsWithheldAtAnyDepthInsideCodeReportedForStandingOnOneLine` (five rows, LF) | RH5122-007 | `VerifyNoCodeFixIsOffered` | red |
| `FixIsWithheldWhereTheOtherRuleIsTurnedOff` | RH5122-007 | `VerifyNoCodeFixIsOffered` | red |
| `FixIsOfferedBelowTheHeaderOfAnIfAndInsideATryBlockOnOneLine` | RH5122-007 | Fix All in one iteration | red |
| `FixIsOfferedWhereTheEnclosingCodeSpansLines` | RH5122-007 | Fix All in one iteration | red |

`tests/Reihitsu.Analyzer.Test/Formatting/RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzerTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FirstStatementOnTheLineOfItsLabelIsReported` | RH5123-001, RH5123-003 | `Verify` | red |
| `EmptyStatementIsNotReportedAndTheStatementBehindItIs` | RH5123-002 | `Verify` | red |
| `FirstStatementOfEveryKindIsReported` | RH5123-001, RH5123-003 | `Verify` | red |
| `OnlyTheFirstOfSeveralStatementsIsReported` | RH5123-001, RH5123-003 | `Verify` | red |
| `StatementBelowACommentOrADirectiveIsNotReported` | RH5123-001 | `Verify` | passes with the stand-in |
| `SectionInDisabledTextIsNotReported` | RH5123-001 | `Verify` | red |
| `EveryNestedSwitchIsChecked` | RH5123-001 | `Verify` | red |
| `NonVerbatimInterpolationIsNotReportedBeforeCSharp11` | RH5123-007 | `Verify`, C# 10 | passes with the stand-in |
| `VerbatimInsideNonVerbatimInterpolationIsNotReportedBeforeCSharp11` | RH5123-007 | `Verify`, C# 10 | passes with the stand-in |
| `NonVerbatimInterpolationIsReportedInCSharp11` | RH5123-007 | `Verify`, C# 11 | red |
| `VerbatimInterpolationIsReportedInEveryLanguageVersion` | RH5123-007 | `Verify`, C# 10 and 11 | red |

`tests/Reihitsu.Analyzer.Test/Formatting/RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixTests.cs`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `OnlyTheLineOnWhichTheStatementStartsMoves` | RH5123-004, SHARED-STMT-007 | Fix All in one iteration | red |
| `FirstLabelOfTheSectionGivesTheColumn` | RH5123-004, SHARED-STMT-007 | Fix All in one iteration | red |
| `GapWithoutWhitespaceAndWithSeveralSpacesIsReplaced` | RH5123-004 | Fix All in one iteration | red |
| `StatementsWithGapsAndLinesOfTheirOwnStayAsWritten` | RH5123-004 | Fix All in one iteration | red |
| `FixAllMovesTheFirstStatementsOfNestedSwitches` | RH5123-004, SHARED-FIX-002 | Fix All in one iteration | red |
| `SectionsAroundDisabledTextAreFixed` | RH5123-004 | Fix All in one iteration | red |
| `StatementInATopLevelSwitchIsMoved` | RH5123-004 | `Verify`, console application | red |
| `StatementInAnInterpolatedStringThatSpansLinesIsMoved` | RH5123-004, RH5123-005 | Fix All in one iteration | red |
| `TabOnTheLineOfTheLabelBecomesASpaceInTheColumn` | RH5123-004, RH5123-006, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | red |
| `FixIsWithheldForACommentOrAStraySemicolonInFrontOfTheStatement` | RH5123-005 | `VerifyNoCodeFixIsOffered` | red |
| `FixIsWithheldForADocumentationStyleCommentInFrontOfTheStatement` | RH5123-005 | `VerifyNoCodeFixIsOffered` | red |
| `FixIsWithheldForACommentOnTheLineTheFixSplits` | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | red |
| `FixIsWithheldWhileTheFirstLabelStandsBehindOtherCode` | RH5123-006 | `VerifyNoCodeFixIsOffered` | red |
| `FixIsWithheldWhenOnlyALaterLabelStartsItsLine` | RH5123-006 | `VerifyNoCodeFixIsOffered` | red |

All four classes above also run the inherited `FixAllCorrectsEveryDiagnostic` (SHARED-FIX-001, SHARED-FIX-002) with a scenario of their own: red.

`tests/Reihitsu.Analyzer.Test/Formatter/Formatting/`

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5122…FormatterTests.VerifyFormatterFixesViolation` | SHARED-DIAG-010 | `VerifyFormatter` | red |
| `RH5123…FormatterTests.VerifyFormatterFixesViolation` | SHARED-DIAG-010 | `VerifyFormatter` | red |
| `RH5123…FormatterTests.VerifyFormatterKeepsAnEmptyFirstStatement` | SHARED-DIAG-010, RH5123-002 | `VerifyFormatter` | passes with the stand-in |

Added to existing classes in `tests/Reihitsu.Analyzer.Test/Formatting/`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5011…AnalyzerTests.LabelOnTheBreakLineIsMovedBelowABlankLineToTheColumnOfTheLabels` | RH5011-010, RH5122-004 | Fix All in one iteration | red: `case 2:` in columns 16 and 8, expected 12 and 12 |
| `RH5011…AnalyzerTests.FixAllMovesTheLabelsOfNestedSwitchesOnTheBreakLineInDocumentOrder` | RH5011-010, RH5122-004, SHARED-FIX-002 | Fix All in one iteration | red: `default:` in column 12, expected 16 |
| `RH5011…AnalyzerTests.CommentBetweenBreakAndALabelOnItsLineIsReportedWithoutFix` | RH5011-006 | `VerifyNoCodeFixIsOffered` | passes (`main` does it) |
| `RH5405…`, `RH5406…`, `RH5407…AnalyzerTests.FixPutsALabelBehindTheBodyInTheColumnOfTheLabels` | SHARED-BRACE-002, RH5122-004 | Fix All in one iteration | red: label in column 16, expected 12 |
| `RH5405…`, `RH5406…`, `RH5407…AnalyzerTests.FixAllMovesTheLabelsOfNestedSwitchesBehindTheBodiesInDocumentOrder` | SHARED-BRACE-002, RH5122-004, SHARED-FIX-002 | Fix All in one iteration | red: `case 2:` in column 16, expected 12; `case 6:` must stay in 16 |
| `RH5405…AnalyzerTests.FixPutsEveryKindOfLabelBehindTheBodyInTheColumnOfTheLabels` | SHARED-BRACE-002, RH5122-004 | Fix All in one iteration | red: labels in column 16, expected 10 |
| `RH5405…AnalyzerTests.FixPutsALabeledStatementBehindTheBodyInTheColumnOfTheClosingBrace` | SHARED-BRACE-002 | `VerifyCodeFixWithEndOfLine` | passes: the other side of the new bullet |
| `EmbeddedStatementRuleOrderTests.LabelBehindCodeThatOtherFixesMoveGetsOneLayoutInEveryOrder` | RH5122-004, RH5011-010, SHARED-BRACE-002; FC-012 | every order of the Fix Alls of RH5011, RH5122, RH5405 | red |
| `EmbeddedStatementRuleOrderTests.SwitchOnOneLineGetsOneLayoutInEveryOrder` | RH5122-004, RH5122-007, RH5123-004, RH5123-006; FC-012 | every order of the Fix Alls of RH5122, RH5123, RH5403 | red |
| `EmbeddedStatementRuleCostTests`, five new analysis tests (labels of one section, labels of many sections, nested switches, first statements of many sections and of nested switches) | FC-046, no tag | `LinearCostVerifier`, `Cost` category | pass with the stand-ins, which do no work; they prove something only on the real analyzers |
| `EmbeddedStatementRuleCostTests`, four new `RegisteringTheFixOf…` tests | FC-046, no tag | `LinearCostVerifier`, `Cost` category | red: no fix offered |

The two `EmbeddedStatementRule…` classes hold the order and cost harness as private members; the switch tests were added there instead of copying it, and the class summaries name the new rules.

Checks of the fixtures:

- All 82 fixtures of the six new classes, except the top-level and template ones, compile (`scripts/compile-fixture.sh`).
- Before and after hold the same characters apart from whitespace and braces, compared by script for every fix test.
- `scripts/apply-fix.sh --diagnostics-only`: RH5403, RH5405, or RH5417 reports the enclosing code in every "withheld" fixture of RH5122-007, and RH5104 the comments in the SHARED-FIX-017 fixtures.
- Both `VerifyFormatterFixesViolation` outputs equal what `scripts/format.sh` writes on this commit.
- `scripts/test.sh --project architecture`, with the stand-ins: 375 pass, so every requirement of the two new specs, and RH5011-010, is covered by a tag.

## Scenarios (bug fix)

_N/A._ (new rules and a behavior change)

## Not covered, and why

- **Existing tests whose output changes: none.** `rg` for a label behind code on its line in the test classes of RH5011, RH5405, RH5406, and RH5407 finds only `case 1: if (a) …` in `NoFixIsOfferedForAnIfBehindACaseLabelOnItsLine`, which has no label behind the body. Nothing was changed or removed in an existing test method.
- **Titles of the two code actions:** not asserted. `ResourceTextLiteralTests.TestSourcesQuoteNoResourceText` forbids quoting them. `AnalyzerPackageMetadataTests` pins rule title, message, and page heading; the spec checker has to compare the code-fix titles with item 9 of the change doc.
- **A statement behind the wrapped body keeps the brace's column:** pinned by `FixMovesAStatementBehindABodyOnTheLineOfItsIfBelowTheClosingBrace` and its sibling of RH5405. Two iterations for bodies on one line: pinned by the two `…InTwoIterations` tests of RH5405, which must stay green.
- **`/* c */` between a wrapped body and a label:** SHARED-FIX-017, unchanged.
- **Odd label columns, nested labels, disabled text, and tabs for the fixes of RH5011 and RH5405 to RH5407:** the column has one statement, RH5122-004, and the RH5122 tests cover these. If the implementation does not share one helper, these cells need tests per fix.
- **RH5103 in the order tests:** its fix takes the column of the line as it stands (SHARED-STMT-007), so its order matters on a label that has not moved yet. Likewise RH5011 in the one-line `while`, for which the register candidate in `00-lead.md` exists.
- **A raw string that spans lines as first statement:** covered by a verbatim string; the fix edits only the gap in front of the statement.
- **Labels or statements inside `$"""` on one line, and the interpolation in front of C# 11 for the fixes:** same predicate as RH5122-006 and RH5123-007, whose tests cover both sides.
- **Failure classes that cannot reach the change:** FC-006, FC-018, FC-023 to FC-025, FC-036, FC-045 (no token, name, or type is rewritten); FC-028, FC-030 (no node is formatted); FC-010, FC-011, FC-014, FC-029, FC-038 to FC-043 (the formatter stays as it is).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5122|FullyQualifiedName~RH5123|FullyQualifiedName~EmbeddedStatementRuleOrder|FullyQualifiedName~RH5011Break|FullyQualifiedName~RH5405Braces|FullyQualifiedName~RH5406Braces|FullyQualifiedName~RH5407Use"
scripts/test.sh --project cost --filter "FullyQualifiedName~EmbeddedStatementRuleCostTests"
scripts/test.sh --project architecture
```

With the stand-ins: the first has 127 failures and 441 passes (every existing test passes), the second 4 failures and 10 passes, the third none.

## Follow-up candidates

_None._
