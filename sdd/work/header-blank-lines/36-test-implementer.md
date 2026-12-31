Role: test implementer
Commit: 406c0d1a (tests; spec as of dfaf9c0d, production code as of 2234c62d)
Verdict: tests written

Repair round 3, decisions 25 and 26. The expected values come from the decisions, SHARED-USING-009, FMT-USING-004, FMT-BLANK-011, FMT-BLANK-026, FMT-BLANK-013, and FMT-BREAK-064.

**Check that the expectations hold together.** After the values were written, the tests ran once on a disposable copy, now removed, with the trailing trivia read in `CanSafelyReorder` and the exception for using directives dropped in `BlankLineTriviaBoundaryRewriter`. All pass there. The run showed one wrong row (code behind a `/* c */` on the line of the last directive); its value was corrected from FMT-BREAK-064, which keeps the comment behind the `;`.

## Tests

`AssertRuleResult` runs LF and CRLF, with a second pass where the output differs from the input. All `UsingDirectiveSkippedTextTests` and the RH7207 class `...SkippedTextTests` are new files.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `UsingDirectiveSkippedTextTests.CodeOnTheLineOfTheLastDirectiveIsLaidOutInOnePass` (6 rows) | SHARED-USING-009, FMT-PIPE-004; FC-010 | `AssertRuleResult` | all fail |
| `....WhatStandsAroundTheSkippedTextDoesNotMatter` (4) | SHARED-USING-009, FMT-PIPE-004; FC-001 | same | all fail |
| `....BlockOfEveryScopeKeepsItsOrder` (5) | SHARED-USING-009, FMT-PIPE-004; FC-027 | same | all fail |
| `....BlockWithSkippedTextBetweenItsDirectivesIsLeftAsWritten` (12) | SHARED-USING-009, FMT-USING-004; FC-001 | same | all fail |
| `....UsingDirectiveIsNotMovedAcrossADirectiveNextToSkippedText` (6; `#if` group, `#pragma warning`, `#nullable`) | SHARED-USING-009; FC-004, FC-020 | same | 3 fail; the 3 with a directive in leading trivia too pass |
| `....BlockWithSkippedTextBehindItsLastDirectiveIsLeftAsWritten` (5) | SHARED-USING-009; FC-001 | same | all fail |
| `....DirectivesSharingALineAreOnlySeparated` | SHARED-USING-009, FMT-USING-004 | same | fails |
| `....SkippedTextInOneBlockDoesNotKeepTheOrderOfAnother` | SHARED-USING-009; FC-003 | same | fails (first block) |
| `....BlockBehindSkippedTextIsReordered` (4), `....BlockAboveTheSameDirectiveWithoutSkippedTextIsReordered` | SHARED-USING-009; FC-003 | same | pass |
| `SkippedTextBlankLineTests.SpecExampleCommentBelowSkippedTextBetweenUsingDirectivesGetsNoBlankLine` (changed) | FMT-BLANK-026, FMT-BLANK-011 | same | fails |
| `....CommentBelowSkippedTextAndAboveADirectiveBetweenUsingDirectivesGetsNoBlankLine` (changed, 20) | FMT-BLANK-026, FMT-BLANK-011 | same | all fail |
| `....RegionDirectiveBelowACommentAndSkippedTextBetweenUsingDirectivesGetsItsBlankLines` (changed, the 4 region rows of the test above) | FMT-BLANK-026, FMT-BLANK-011, FMT-BLANK-013 | same | all fail |
| `....CommentBelowSkippedTextInFrontOfALaterUsingDirectiveGetsNoBlankLine` (changed, 8) | FMT-BLANK-026, FMT-BLANK-011 | same | all fail |
| `....CommentBelowALineOfNothingButSkippedTextAndAboveADirectiveBetweenUsingDirectivesIsLeftAsWritten` (rows unchanged; now tagged, summary rewritten) | FMT-BLANK-026, FMT-BLANK-011 | same | passes |
| `....CommentAboveSkippedTextBetweenUsingDirectivesGetsNoBlankLine` (new, 4) | FMT-BLANK-026, FMT-BLANK-011 | same | 1 fails |
| `....CommentInAnotherGapOfTheUsingBlockGetsItsBlankLine` (new) | FMT-BLANK-026, FMT-BLANK-011; FC-003 | same | fails (first gap) |
| `UsingDirectiveOrderingSafetyTests.DirectiveWithSkippedTextBetweenDirectivesIsUnsafe`, `....DirectiveWithSkippedTextBehindTheLastDirectiveIsUnsafe` (new, LF and CRLF) | SHARED-USING-009; FC-001 | direct call | all 4 fail |
| `....DirectiveWithSkippedTextInFrontOfTheBlockIsSafe` (new, LF and CRLF) | SHARED-USING-009; FC-003 | direct call | passes |
| `BlockWithADirectiveNextToSkippedTextIsReportedWithoutCodeFix` (new, one per rule RH7201 to RH7207, LF and CRLF) | <rule>-001, <rule>-004, SHARED-USING-009; FC-009 | `VerifyNoCodeFixIsOffered` | all 14 fail: a fix is offered |
| RH7207 `...SkippedTextTests.BlockWithSkippedTextBehindItsLastDirectiveIsReportedWithoutCodeFix` (LF and CRLF) | RH7207-001, RH7207-004, SHARED-USING-009 | same | both fail |
| `....BlockWithADirectiveNextToSkippedTextIsNotReportedForABlankLineInsideAGroup`, `....BlockWithAUsingDirectiveOnTheLineOfTheSkippedTextIsNotReported` | RH7207-001, SHARED-USING-009; FC-013 | `Verify` | both fail: reported |
| `....BlockWithADirectiveNextToSkippedTextIsNotReportedForAMissingBlankLine` | RH7207-001, SHARED-USING-009 | `Verify` | passes |
| `....SpecExampleBlockAboveTheSameDirectiveWithoutSkippedTextIsReportedAndFixed` (LF and CRLF); `BlockBehindSkippedTextIsReportedAndFixed` (RH7203 and RH7207, LF and CRLF); the Fix All scenario of the RH7207 class | <rule>-001, <rule>-004, SHARED-USING-009 (the Fix All scenario carries no tag); FC-003 | `VerifyCodeFixWithEndOfLine` | pass |
| `RH7207...FormatterTests.FormatterKeepsAReportedBlockWithADirectiveNextToSkippedText` | SHARED-USING-009; FC-013 | `VerifyFormatterKeepsReportedShape` | fails |

Failing: 72 of 649 (formatter filter below), 19 of 660 (RH7201 to RH7207), 4 of 70 (core). Only tests marked above fail. `Reihitsu.ArchitectureTests` passes (375).

The tests with a new expectation keep every input they had. Names that said "gets the blank line" were changed with the expectation. The tests of RH7207 stand in a class of their own because the existing class reaches the limit of RH2111; the class of RH7203 is below it.

## Scenarios (bug fix)

_None._ Not a bug-fix lane.

## Not covered, and why

- **A directive with skipped text between the tokens of one using directive:** the parser reports an error for the three positions tried (in front of the name, behind the name, in front of a `.`), and the formatter skips the file (run).
- **Blocks with a directive in leading trivia, in front of the block, or behind it without skipped text:** pinned by `UsingDirectiveHeaderDirectiveTests`, `UsingDirectiveOrderingSafetyTests`, and the `BlockWithPreprocessorDirective...` tests of each rule.
- **RH5020 and RH8303 on the comment the formatter now leaves between two using directives:** no test. SHARED-DIAG-010 covers the gap through FMT-BLANK-026, and the two rules do not change; their tests of that example use the gap behind the block and between members.
- **The other rules for skipped text behind the last directive or in front of the block:** all seven fixes ask `UsingDirectiveCodeFixUtilities.CanOrganizeScopeUsings`, which asks `CanSafelyReorder` (`rg CanSafelyReorder src`); the core tests pin both.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~SkippedTextBlankLineTests|FullyQualifiedName~UsingDirective"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH720"
scripts/test.sh --project core --filter "FullyQualifiedName~UsingDirectiveOrderingSafetyTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
