Role: test implementer
Commit: fdbf45d (parent of the commit that carries the tests and this handover; the spec texts of the fifth answer and of decision 14 were read in the working tree, uncommitted)
Verdict: tests written

Two rows are red, both for the fifth answer and both on the wanted difference (four spaces in front of `// b` where one is expected). Everything else is green on the unchanged code, since `12-spec-author.md` found the code to give both answers of the fourth batch.

Every formatter test asserts the first run, an unchanged second run, and that no single phase changes the output, each under LF and CRLF.

## thoenissen/Reihitsu#962

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `UsingDirectiveDocumentationCommentTests.SpacesInFrontOfACommentThatMovesAwayGoWithIt`, row `Several spaces in front only` (spec example of the fifth answer) | FMT-USING-006 | `AssertRuleResult` | **red** |
| the same, row `Several spaces between two comments that move only`: `/** a */    /** b */// c` | FMT-USING-006 (*at least one of those moving comments, however much it is*) | `AssertRuleResult` | **red** |
| the same, row `No space`: `/** a */// b` | FMT-USING-006 | `AssertRuleResult` | green |
| the same, 7 rows named `Several spaces ...`: the table of answer 1 in `12-spec-author.md` | FMT-USING-006 | `AssertRuleResult` | green |
| `RH7207...AnalyzerTests.FixKeepsOneSpaceInFrontOfTheOrdinaryCommentBehindACommentThatMoves`, new row `Several spaces` | FMT-USING-006 | `Verify` | green |
| `NonVerbatimInterpolationLineBreakTests.SpacesNextToDocumentationCommentInInterpolationDependOnTheLanguageVersion`, 6 rows, each under C# 10 and C# 11 | FMT-BREAK-044, FMT-SPACE-014, FMT-SPACE-045 | `AssertRuleResult` through `AssertResult` | green |
| `...SpacesNextToDocumentationCommentAtTheBracesOfTheInterpolationStayInCSharp10` (no spacing rule decides the pair) | FMT-BREAK-044 | `AssertRuleResult` through `AssertKept` | green |

The first test is `OneSpaceStaysWhereACommentMovesAwayInFrontOfAnOrdinaryComment` of `10-test-implementer.md`, renamed because its new rows keep several spaces; its 6 old rows are unchanged. The RH7207 test became data-driven; its old input is the row `One space`.

Decision 14 as `00-lead.md` words it ("the whitespace around a comment ... stays as written") holds only for the whitespace in front of the comment. Behind it, C# 10 gives `F(1, /** d */    2)` as `F(1, /** d */ 2)` and `F(/** d */ 2, 1)` as `F(/** d */2, 1)`. For nine statements with several spaces on either side, this branch and `main` (dedcf313) gave the same output with `scripts/format.sh --lang-version 10`. The text of FMT-BREAK-044 in the working tree states exactly this, and the tests follow that text.

### Not covered, and why

- One space in front of the moved comment and none behind it: pinned by the row `Space in front only`.
- The fifth answer through the RH7207 fix: one new fix test was asked for; the fix writes the output of the same phase (FMT-PIPE-030).
- A single space around such a comment in an interpolation in C# 10: pinned by `NonVerbatimInterpolationLineBreakTests` (`K(1, /** d */ 2)`).
- The spaces at the braces of the interpolation in C# 11: decision 14 changes nothing there.

## thoenissen/Reihitsu#1533

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `BlankLineThatDirectiveNeedsTests.BlankLineBelowCommentThatMovesOffTheBraceIsRemoved`, 5 rows, each in a class and an enum: the table of answer 2 | FMT-BLANK-007, FMT-BLANK-010, SHARED-BLANK-011 | `AssertRuleResult` | green |
| `...BlankLineBelowCommentThatStaysBehindTheBraceOfATypeStays` (type without members; `// d` and `/// e` in front of the member) | FMT-BLANK-007, SHARED-BLANK-011 | `AssertRuleResult` | green: the other side |
| `...BlankLineBelowCommentThatStartsItsOwnLineAboveAMemberIsRemoved`, 2 rows (no brace) | FMT-DOC-002, FMT-BLANK-010, SHARED-BLANK-011 | `AssertRuleResult` | green |

### Not covered, and why

- The other side in the block of a method: pinned by `SeveralCommentsBehindCodeTests.BlankLineBehindABraceStaysInFrontOfACommentOrADirective`.
- RH5022 on the two spec examples of SHARED-BLANK-011, and the RH5404 fix: the task asked for the formatter. The report without a fix is pinned for the same comments behind a block's brace (`RH5022OpeningBraceMustNotBeFollowedByBlankLineKeptBlankLineTests`); no test pins it behind the brace of a type.

## thoenissen/Reihitsu#2111

Nothing changed for this issue: neither batch touches a comment between query clauses.

## Whole run

### Commands

Release, on the final tests:

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~UsingDirectiveDocumentationCommentTests|FullyQualifiedName~BlankLineThatDirectiveNeedsTests|FullyQualifiedName~NonVerbatimInterpolationLineBreakTests"`: 2 failed (the two red rows), 159 passed
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzerTests"`: 131 passed
- `scripts/test.sh --project architecture`: 367 passed

### Follow-up candidates

_None._
