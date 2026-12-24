Role: test implementer
Commit: the merge commit of e810b12 (origin/main) into 22bdc70; the tests ran on its tree
Verdict: tests written; no test is red

Every expected value comes from the merged specs. No production code changed. The prompt carried no intended fix.

## Whole run

The merge concerns thoenissen/Reihitsu#962, #1533, and #2111 alike, so this handover has one section.

### The eight red tests

Paths under `tests/Reihitsu.Formatter.Test/Regression/`. All are green now.

| Test | Requirement / failure class | Helper | New value |
|---|---|---|---|
| `DocumentationCommentThatDocumentsNothingTests.WhitespaceInFrontOfTheCommentBecomesOneSpaceInAGapOnOneLine` | FMT-DOC-014, FMT-SPACE-014, FMT-SPACE-046 | `AssertRuleResult` | `N(1, /** z */ 2);`. The two lines the spec example gained (`a++;/** g */`, `a--;/// h`) are added; summary corrected |
| `DocumentationCommentThatDocumentsNothingTests.SpacesBetweenTwoCommentsAreCollapsed` | FMT-SPACE-014, FMT-SPACE-046 | `AssertRuleResult` | `N(1, /** z */ 2);`; summary corrected |
| `UsingDirectiveDocumentationCommentTests.SpacesInFrontOfACommentThatMovesAwayGoWithIt`, row `No space` | FMT-USING-006, FMT-SPACE-046 | `AssertRuleResult` | ` // b`; summary corrected |
| `HeaderElementLineStartTests.AttributeListBehindDelimitedDocumentationCommentLeavesTheDirectivesLine` | FMT-DOC-014, FMT-DOC-003, FMT-BREAK-064, FMT-PIPE-002, FMT-SPACE-046 | `FormatWithPipeline`, `AssertSecondPassIsStable` | `using System; /** c */`; summary corrected. Its later search for the comment holds with the space |
| `NonVerbatimInterpolationLineBreakTests.SpacesNextToDocumentationCommentInInterpolationDependOnTheLanguageVersion`, rows `Behind an opening parenthesis` and `Several spaces behind an opening parenthesis` | FMT-BREAK-044, FMT-SPACE-014, FMT-SPACE-045, FMT-SPACE-046 | `AssertResult` | C# 10: `(/** d */ 2, 1)` and `(    /** d */ 2, 1)`; summary corrected |
| `CommentTouchesCodeSpacingTests.CommentOfDocumentationStyleInsideCodeGetsItsSpaces` (main) | FMT-SPACE-046, FMT-SPACE-014, FMT-DOC-014 | `AssertRuleResult` | `M(/** c */ a, b);`, and `M(a, b); /** c */` with `a = b;` on the next line; summary corrected |
| `LabelColonSpacingTests.DocumentationCommentThatAnotherPhaseMovesOffTheLabelsLineKeepsItsGap` (main), now `DocumentationCommentOnTheLineBelowTheLabelKeepsItsLine` | FMT-SPACE-042, FMT-SPACE-046, FMT-BLANK-011 | `AssertRuleResult` | The input changed, the expected value did not. No phase moves the comment any more, and the run's test pins that input. The test now writes the comment on the line below the label, so it still covers a gap with a line break |

### New tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DocumentationCommentThatDocumentsNothingTests.CommentThatTouchesCodeGetsOneSpace`: statements, argument lists, braces, and using directives, both comment forms | FMT-DOC-014, FMT-SPACE-046 | `AssertRuleResult` | green |
| `NonVerbatimInterpolationLineBreakTests.SpacesNextTo...`, rows `No space in front of the comment` and `No space behind the comment` | FMT-BREAK-044, FMT-SPACE-014, FMT-SPACE-045, FMT-SPACE-046 | `AssertResult` | green |
| `RH6025CommentsMustNotTouchCodeFormatterTests.VerifyFormatterFixesCommentOfDocumentationStyleThatDocumentsNothing` | FMT-DOC-014, FMT-SPACE-046, SHARED-DIAG-010 | `VerifyFormatter` | green |
| `DocumentationCommentThatDocumentsNothingTests.CommentInFrontOfAThreeStarCommentStaysAsWritten` (decision 18, formatter) | FMT-DOC-003, SHARED-COMMENT-001, SHARED-TOUCH-001 | `AssertRuleResult` | green |
| `RH8301DocumentationLinesMustBeginWithSingleSpaceAnalyzerTests.VerifyCommentThatAThreeStarCommentDetachesIsNotReported` (decision 18, analyzer) | RH8301-002, SHARED-COMMENT-001 | `Verify` | green |

The helpers for whole documents check LF, CRLF, and a second run.

The code was there before the tests, so none was seen red here. Instead, the formatter of d0a822e, exported and built apart, was run on two shortened inputs: it rewrites `///x` to `/// x` in front of the `/*** */` comment, and it leaves `a++;/// f`, `M(1/** h */, 2)`, `{/// e`, and `using System;/// a` without a space. Both formatter tests would therefore fail on it. The two analyzer tests were not run against older code.

### The two conflicted test files

Compared with `git show d0a822e:<path>` and `git show origin/main:<path>`:

- `RH3202...ParenthesisCommentTests.cs`: only additions against either side; every test of both is there.
- `LabelColonSpacingTests.cs`: as staged, only additions against main; against d0a822e also the two lines main changed itself (`E:// c` and `D:// c` get a space). Every test and row of both sides is there; the last row of the first table names the one that changed.

## Not covered, and why

- `a++;/** f */a--;`, `a/** c */+b`, `M(/** c */a, b)`: pinned by `CommentOfDocumentationStyleInsideCodeGetsItsSpaces`.
- `{a,  /** d */5}` in a C# 10 interpolation, a sentence of FMT-BREAK-044: no test holds it. The prompt limited the new tests.
- The fixes of RH7201 to RH7207 leaving `using System.Text;// b` (FMT-USING-006): no test found; outside the prompt's list as well.
- `/*** */` next to code: pinned by RH6025's formatter test `VerifyFormatterKeepsTheCommentThatDocumentsADeclaration`.

## Commands

Debug, after `scripts/build.sh --configuration Debug` (no warning):

- `--project formatter`, the six classes above: 216 passed.
- `--project analyzer`, `RH6025CommentsMustNotTouchCodeFormatterTests`, `RH8301DocumentationLinesMustBeginWithSingleSpaceAnalyzerTests`, `RH3202ExpressionStyleMethodsShouldNotBeUsedParenthesisCommentTests`: 68 passed.
- `--project architecture`: 367 passed.

## Follow-up candidates

_None._
