# Test implementer (follow-up) — token-alone-joins

Role: test implementer
Commit: see the commit that adds this file (subject "Test implementer: update the disputed tests for token-alone-joins [skip ci]"), on top of e3f62e1 / 5782a03
Verdict: thoenissen/Reihitsu#2103 tests written; thoenissen/Reihitsu#2104 tests written; thoenissen/Reihitsu#2108 tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Every expected value below comes from FMT-UNSUP-017's rows and reasons (answers 3A, 6A, 8A, 9A, 10A, 11A, 15A, 16A), FMT-BREAK-072, the new FMT-SPACE-014 example (07-spec-author.md), RH5408-005 / RH5110-003 (SHARED-FIX-010), and decisions 10 and 13. No production code was touched. No test needed a new maintainer answer, so there is no open question. One spec example (FMT-SPACE-033) contradicts FMT-UNSUP-017. It is reported below as a spec finding, and its test is left unchanged.

Runs are Debug (`--configuration Debug`). The Release build fails on two warnings that are treated as errors, both in production code from e3f62e1 (see *Whole run*).

## thoenissen/Reihitsu#2103

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Formatter.Test/Regression/UsingDirectives/UsingDirectiveCommentTextTests.HashLineInCommentInFrontOfADirectivesNameIsUnsupported` (was `HashLineInCommentBetweenTokensOfDirectiveDoesNotPreventReordering`, SHARED-USING-009) | FMT-UNSUP-017 | AssertUnsupportedFor (`DirectiveNameCommentReason`, location = the whole `/*⏎# Note⏎*/`) | passes |
| `Formatter.Test/Regression/UsingDirectives/UsingDirectiveHeaderDirectiveTests.DirectiveBetweenTokensOfTheFirstDirectiveIsUnsupported` (was `…KeepsTheBlock`, asserted "formatted, unchanged", tags SHARED-USING-009 + FMT-USING-004) | SHARED-USING-009, FMT-UNSUP-017 | AssertUnsupportedFor (`DirectiveNameCommentReason`, `#pragma warning disable CS0105`) | passes |
| `…UsingDirectiveHeaderDirectiveTests.HeaderDirectiveAndADirectiveBetweenTokensOfTheFirstDirectiveAreUnsupported` (was `HeaderDirectiveDoesNotMakeABlockWithADirectiveBetweenTokensOfItsFirstDirectiveSafe`) | SHARED-USING-009, FMT-UNSUP-017 | AssertUnsupportedFor (same) | passes |

The second and third rows are new finds from step 3: the implementer's runs did not reach them. Each has `using⏎#pragma …⏎    System.Linq;`, which FMT-UNSUP-017's row "A directive's name" refuses (answer 9A). SHARED-USING-009's spec example for this input says only that "the formatter leaves it unchanged", and a refusal leaves it unchanged too, so SHARED-USING-009 stays tagged. FMT-USING-004 was dropped, because a refused input never reaches the using phase.

### Not covered, and why

- `Analyzer.Test/Ordering/RH7203…AnalyzerTests.HashLineInCommentBetweenTokensOfDirectiveDoesNotPreventReportAndFix` (`using /*⏎# Note⏎*/ System;`, fix offered) is unchanged and passes. The RH7201–RH7207 fixes run the using phase alone (FMT-PIPE-030), which is not one of FMT-UNSUP-002's entry points. A comment does not make the block unsafe under SHARED-USING-009, so the fix is still offered.
- `Core.Test/UsingDirectiveOrderingSafetyTests.HashLineInCommentBetweenTokensOfDirectiveIsSafe` is a Core safety utility without a formatter, so it is not affected.
- `Analyzer.Test/Clarity/RH3002…DelimitedPositionTests.FixKeepsTheCommentsAroundTheParenthesesInTheRemainingPositions` (`goto case /* e */(2)`) passes: RH3002's fix does not go through the formatter's precheck.
- `Formatter.Test/Regression/Spacing/CaseKeywordSpacingTests.SpecExampleCommentInTheGapKeepsItsPlaceAndALineBreakIsKept` (FMT-SPACE-033) is **left unchanged and fails**. It is the spec example, and it holds `goto case/*d*/"x";`, which is now refused with `a comment or directive in front of the label or the value of a goto statement` (answer 16A). See spec finding 1.

## thoenissen/Reihitsu#2104

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Formatter.Test/Regression/LineBreaks/RangeOperatorJoinTests.BlockCommentBetweenTwoRangeOperatorsIsUnsupported` (was `…KeepsTheLineBreak`) | FMT-UNSUP-017 | AssertUnsupportedFor (`RangeOperatorCommentReason`, `/* c */`) | passes |
| `…RangeOperatorJoinTests.EndOfLineCommentBetweenTwoRangeOperatorsIsUnsupported` (was `…KeepsTheLineBreak`) | FMT-UNSUP-017 | AssertUnsupportedFor (`// c`) | passes |
| `…RangeOperatorJoinTests.DirectiveBetweenTwoRangeOperatorsIsUnsupported` (was `…KeepsTheLineBreaks`) | FMT-UNSUP-017 | AssertUnsupportedFor (`#if DEBUG`) | passes |
| `Formatter.Test/Unit/Precheck/UnsupportedBinaryOperatorCommentTests.CommentBehindARangeOperatorGivesTheReasonOfTheJoinedGap` (new; the row "Behind a range operator" was removed from `CommentOutsideTheShapeIsSupported`) | FMT-UNSUP-011, FMT-UNSUP-017 | AssertUnsupportedFor | passes |
| `Formatter.Test/Unit/Precheck/UnsupportedLinkDotNameCommentTests.CommentBehindARangeGivesTheRangesReason` (new; the row "Behind a range" was removed from `CommentBehindADotThatIsNoLinkIsSupported`) | FMT-UNSUP-016, FMT-UNSUP-017 | AssertUnsupportedFor | passes |
| `Formatter.Test/Unit/Precheck/UnsupportedLinkOperatorCommentTests.CommentNextToATokenWhoseGapIsJoinedGivesThatGapsReason`: rows "In front of a range" and "Behind a range" moved here from `CommentNextToATokenThatIsNoLinkOperatorIsSupported` | FMT-UNSUP-015, FMT-UNSUP-017 | AssertUnsupportedFor (`RangeOperatorCommentReason`) | passes |
| `Formatter.Test/Regression/Spacing/RangeOperatorSpacingTests.CommentOrDirectiveNextToTheRangeOperatorIsUnsupported` (replaces `CommentNextToTheRangeOperatorKeepsItsPlace` and `CommentBetweenARangeAndADotKeepsItsPlace`, and row `b` of `LineBreakBetweenARangeAndADotDoesNotGlueTheDots`; 4 rows) | FMT-UNSUP-017 | AssertUnsupportedFor (`RangeOperatorCommentReason`) | passes |
| `…RangeOperatorSpacingTests.CommentOrDirectiveBetweenASpreadAndARangeIsUnsupported` (replaces `CommentBetweenASpreadAndARangeKeepsItsGap` and row `d` of `LineBreakBetweenASpreadAndARangeIsKept`; 2 rows) | FMT-UNSUP-017 | AssertUnsupportedFor (`SpreadOrSliceCommentReason`) | passes |
| `…RangeOperatorSpacingTests.LineBreakBetweenASpreadAndARangeIsJoinedWithASpace` (row `a` of the old `LineBreakBetweenASpreadAndARangeIsKept`, tagged FMT-SPACE-001) | FMT-BREAK-072 (`..⏎..5` → `.. ..5`); the list keeps one element per line (FMT-BREAK-022) | AssertRuleResult | passes |
| `…RangeOperatorSpacingTests.LineBreakBetweenARangeAndADotDoesNotGlueTheDots` (row `a` only, unchanged) | FMT-SPACE-040, FMT-SPACE-002 | AssertRuleResult | passes |

### Not covered, and why

- `Analyzer.Test/Clarity/RH3002…SpreadOfRangeTests` (`[../* c */(..5)]`, `..⏎#if DEBUG⏎#endif⏎(..5)`) and `Analyzer.Test/Formatting/RH5038…`/`RH5049…` (a range with a comment on its own line) are analyzer-only, or RH3002's fix, which does not consult the precheck. All of them pass unchanged.
- Lines that start with a spread's or a slice's `..` (`RH5305`, `RH5306`, `PatternAnchorBehindWrapperTests`, and others) do not change: FMT-BREAK-072 joins only behind the `..`, and a slice without a pattern (`..⏎]`) has no gap. All of them pass.

## thoenissen/Reihitsu#2108

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Formatter.Test/Regression/Spacing/HorizontalSpacingRequirementTests.CommentOfTheRightTokenKeepsItsPlace` | FMT-SPACE-014, the new spec example exactly as 07-spec-author.md gives it | AssertRuleResult | passes: the code's output equals the example, so there is no spec finding |
| `Formatter.Test/Regression/Spacing/StrandedDocumentationTokenSpacingTests.TwoLineStrayDocumentationCommentInFrontOfAMemberTerminatorIsRefused` (my test from 05) | FMT-UNSUP-017 | AssertUnsupportedFor. The location is now `/// a⏎    /// b`: the parser reads both lines as one documentation-comment trivia, and the reported span is the whole trivia, as for every shape | passes |
| `Formatter.Test/Regression/Indentation/StrandedDocumentationLineStartTests.MemberTerminatorBehindStrayDocumentationCommentAndDirectiveIsRefused` (was `…TakesContinuationColumn`, FMT-INDENT-002) | FMT-UNSUP-017 (answer 15A; the directive does not matter) | AssertUnsupportedFor (`/// x`) | passes |
| `…StrandedDocumentationLineStartTests.MemberTerminatorBehindStrayDocumentationCommentAndDisabledTextIsRefused` (was `…TakesContinuationColumn`) | FMT-UNSUP-017 | AssertUnsupportedFor (`/// x`) | passes |
| `Formatter.Test/Regression/FullPipeline/TrailingDocumentationCommentPreservationTests.DelimitedDocumentationBeforeMemberSemicolonIsRefused` (was `PreservesDelimitedDocumentationBeforeMemberSemicolon`) | FMT-UNSUP-017 (answer 15A) | AssertUnsupportedFor (`/** note */`) | passes |
| `Formatter.Test/Regression/Structural/DeclarationClosingBraceSemicolonRemovalTests.SemicolonOfDeclarationWithoutBodyStaysBehindADirective` (was `…BehindACommentOrDirective`; the "comment" row was removed, and the directive and disabled-text rows are unchanged) | FMT-STRUCT-031 | AssertRuleResult | passes |
| `…DeclarationClosingBraceSemicolonRemovalTests.CommentInFrontOfTheSemicolonOfADeclarationWithoutBodyIsRefused` (new, the old "comment" row) | FMT-UNSUP-017 (answer 8A) | AssertUnsupportedFor (`// c`) | passes |
| `Analyzer.Test/Formatting/RH5110…AnalyzerTests.VerifyNoFixIsOfferedForAClassWithoutBracesWithACommentInFrontOfItsSemicolon` (was `VerifyFixIsOffered…`), LF and CRLF | RH5110-003, FMT-UNSUP-017 (change doc, question 8, RH5110 bullet) | VerifyNoCodeFixIsOffered | passes |
| `…RH5110…AnalyzerTests.VerifyNoFixIsOfferedForANestedClassWithoutBracesWithACommentInFrontOfItsSemicolon` (was `VerifyFixIsOffered…`), LF and CRLF | RH5110-003, FMT-UNSUP-017 | VerifyNoCodeFixIsOffered | passes |
| `Analyzer.Test/Formatting/RH5408…AnalyzerTests.VerifyCommentBetweenInitializerValueAndSemicolonIsReportedWithoutAFix` (was `…IsDetectedAndFixed`) | RH5408-003, RH5408-005, FMT-UNSUP-017 (decision 10) | VerifyNoCodeFixIsOffered | passes |
| `…RH5408…AnalyzerTests.VerifyInitPropertyWithTrailingInitializerCommentIsReportedWithoutAFix` (was `…IsDetectedAndFixed`) | RH5408-003, RH5408-005, FMT-UNSUP-017 | VerifyNoCodeFixIsOffered | passes |
| `…RH5408…AnalyzerTests.VerifyAccessorModifierWithTrailingInitializerCommentIsReportedWithoutAFix` (was `…IsDetectedAndFixed`) | RH5408-003, RH5408-005, FMT-UNSUP-017 | VerifyNoCodeFixIsOffered | passes |
| `…RH5408…AnalyzerTests.VerifyDocumentedPropertyWithTrailingInitializerCommentIsReportedWithoutAFix` (was `…IsDetectedAndFixed`, SHARED-FIX-006) | RH5408-005, FMT-UNSUP-017. SHARED-FIX-006 stays covered by `VerifyDocumentedPropertyWithoutTrailingInitializerCommentIsDetectedAndFixed` | VerifyNoCodeFixIsOffered | passes |
| `Analyzer.Test/Formatter/Formatting/RH5408…FormatterTests.VerifyAutoPropertyWithTrailingInitializerCommentIsReportedAndRefusedByTheFormatter` (was `VerifyFormatterFixesAutoPropertyWithTrailingInitializerComment`) | FMT-UNSUP-017 | `Verify` with the diagnostic, then `FormatSyntaxTree`: refused with the declaration-`;` reason, output unchanged (the pattern of RH5113's formatter test) | passes |
| `Analyzer.Test/Formatter/Formatting/RH6003…FormatterTests.VerifyDocumentationCommentBeforeSemicolonStaysAnalyzerClean` | none (it guards the spacing exemption; untagged before and after) | VerifyFormatter(source) | passes. The comment moved from `int Second => 2 /** Trailing note. */;` (now refused, answer 15A) to a `for` header's condition `;` (`i < 3 /** Trailing note. */;`), which FMT-UNSUP-017 lists as supported, so the test still covers the doc-comment exemption in front of a `;` |

### Not covered, and why

- The refusals of the rewritten tests are already pinned across every declaration kind and documentation mode by `UnsupportedTokenAloneGapCommentTests` (05). The rewritten tests keep their own inputs and add no new matrix.
- `RH5113…FormatterTests`, `KeptDeclarationSemicolonColumnTests`, `LabelColonSpacingTests`, `HorizontalSpacingRewriterTests`, and the other classes that step 3's scan found with `*/;` or a lone `;` were run and pass unchanged. Their comments stand in front of a statement's `;` (refused before this run), behind a `;`, or in a phase-only test that has no precheck.

## Whole run

### Spec findings (for the lead and the spec author)

1. **FMT-SPACE-033's spec example contradicts FMT-UNSUP-017 (answer 16A).** `sdd/specs/formatter/horizontal-spacing.md`, FMT-SPACE-033, the example's `goto case/*d*/"x";` → `goto case/*d*/ "x";`, and the condition *A comment in the gap* cover `goto case` too. FMT-UNSUP-017's row "A goto's label or value" now refuses a comment between a `goto case`'s `case` and its value. Its test, `CaseKeywordSpacingTests.SpecExampleCommentInTheGapKeepsItsPlaceAndALineBreakIsKept`, is left unchanged and **fails**: the input is refused with `a comment or directive in front of the label or the value of a goto statement`. The same requirement's condition *Written on one line* says "the line-break phase joins no such gap", which is now false for `goto case⏎2` (FMT-BREAK-070 joins it). It still holds for a label's `case⏎"z":`. The example needs the `goto case` line without the comment (a label's `case/*a*/"x":` stays supported), and the two conditions need to exclude `goto case`. Once the example changes, the test changes with it: no new output is in question, because FMT-SPACE-033 still decides the label.
2. **SHARED-USING-009's second example names the wrong cause** (`sdd/specs/shared/using-directive-ordering.md`, about line 620, `using⏎#pragma warning disable CS0105⏎    System.Linq;`). It reads "and so does", which points back to the first example, and that example says the formatter refuses the input "with the directive next to the `.` of a name". This one is refused by FMT-UNSUP-017's row "A directive's name" instead (`a comment or directive in front of the name of an extern alias or a using directive`). The output is unchanged either way. Only the reason the text implies is wrong.

### Open questions

_None._ Every disputed test is decided by a recorded answer or by an unchanged requirement.

### Build note (for the cleaner)

`scripts/test.sh` without `--configuration Debug` fails in the Release build on `src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs(247,37)` S3358 (nested ternary) and `(310,30)` RH2009 (cognitive complexity 17 > 15). Both are production code from e3f62e1, and I did not touch them.

### Search (step 3)

A script went through every `tests/**/*.cs` (bin and obj excluded) for: `*/;`; a lone `;` line or a `\n;`; `yield|goto|extern|global|using|alias|static|unsafe` at the end of a line; `goto case|default` at the end of a line; a comment behind one of those keywords (also `goto case/*`); a `..` at the end of a line or a line that starts with `..`; a comment next to `..`. It found 172 files (89 analyzer, 76 formatter, 2 CLI, 3 Core, 1 architecture, 1 playground). I ran every analyzer, formatter, and CLI test class among them. Core and playground were skipped because they do not run the formatter. The only failures were the three tests above: the two `UsingDirectiveHeaderDirectiveTests` (now converted) and `CaseKeywordSpacingTests` (spec finding 1).

### Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/token-alone-joins/timing.log scripts/test.sh --configuration Debug --project formatter --filter "<the 76 formatter classes of the scan plus every changed class>"
#   Failed 2 (the two UsingDirectiveHeaderDirectiveTests, since converted), Passed 4584
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=… scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~.ParenthesizedNestedConditionalLayoutTests.|FullyQualifiedName~.CaseKeywordSpacingTests.|FullyQualifiedName~.UsingDirectiveHeaderDirectiveTests."
#   Failed 1 (CaseKeywordSpacingTests spec example, spec finding 1), Passed 62
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=… scripts/test.sh --configuration Debug --project analyzer --filter "<the 89 analyzer classes of the scan, among them RH5110, RH5408 (analyzer and formatter), RH6003 formatter, RH7203, RH3002, RH5038, RH5049>"
#   Passed 5452
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=… scripts/test.sh --configuration Debug --project cli --filter "FullyQualifiedName~.CliDeclarationKeywordAndDesignationCommentEndToEndTests.|FullyQualifiedName~.CliTokenAloneGapEndToEndTests."
#   Passed 21
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=… scripts/test.sh --configuration Debug --project architecture
#   Passed 331
scripts/format.sh <every changed test file>
```

The implementer's green bar is every test above, except `CaseKeywordSpacingTests.SpecExampleCommentInTheGapKeepsItsPlaceAndALineBreakIsKept`, which waits on spec finding 1.

### Follow-up candidates

_None._ Both spec findings belong to this run's spec.
