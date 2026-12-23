Role: test implementer
Commit: 8987f53 (parent of the commit that carries the tests and this handover)
Verdict: reproduced (F1, F2); tests written

F1, F2, and the outputs of answers 1A and 2B are red on the unchanged code. Every requested output was decided; one neighbour that nobody asked for is not (*Not covered, and why*).

`09-spec-author.md` and `00-lead.md` name expected outputs. I derived each from the requirement and it agrees. No intended fix was used. `08-spec-author.md` names causes for F1 and F2, which I did not use.

## Tests

Every formatter test uses `AssertRuleResult`: the output of the first run, no change in a second run, no change by a single phase, each under LF and CRLF. "3 comments" is `/** a */ /* b */ /// c`.

### F1

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SeveralCommentsBehindCodeTests.CommentsStayBehindTheCodeInFrontOfACommentOnALineOfItsOwn` (new class; the reproduction and spec example) | FMT-DOC-014, FMT-BLANK-011 | `AssertRuleResult` | red: in front of `return`, the 3 comments leave `a++;` for a line of their own; in front of `a--;`, no blank line above `/* d */` |
| `...CommentsBehindTheBodyOfAnIfStayInsideTheInsertedBraces` | FMT-DOC-014, FMT-BLANK-011, FMT-STRUCT-026 | `AssertRuleResult` | red: the comments land behind the inserted `}` |
| `...CommentsBehindAnArgumentsCommaStayBehindTheComma` | FMT-DOC-014, FMT-BLANK-011 | `AssertRuleResult` | red: no blank line above `// d` |
| `...CommentsBehindTheLastStatementOfASwitchSectionStayThere` | FMT-DOC-014, FMT-BLANK-011 | `AssertRuleResult` | red: no blank line above `// d` |
| `...CommentsStayBehindTheCodeInFrontOfADirective` (`#pragma` behind a blank line and behind `// d`, `#if` with disabled text) | FMT-DOC-014 | `AssertRuleResult` | red: no blank line above the `// d` in front of `#pragma` |
| `...CommentsStayBehindAMemberInFrontOfAnEndRegionDirective` (also the last member of a type) | FMT-DOC-014, SHARED-BLANK-005, FMT-BLANK-011 | `AssertRuleResult` | red: no blank line above the `// d` behind the last member; the `#endregion` part already holds |
| `...BlankLineBehindABraceStaysInFrontOfACommentOrADirective` | SHARED-BLANK-011, FMT-DOC-014 | `AssertRuleResult` | green: must stay |
| `DocumentationCommentOrdinaryTwinTests.SeveralCommentsWithSingleLineDocumentationCommentLastAreLaidOutAsOrdinaryComments`, 39 rows | FMT-DOC-003, FMT-DOC-014 | twin comparison over `AssertRuleResult` | 31 red, 8 green |
| `...SeveralCommentsWithDelimitedDocumentationCommentLastAreLaidOutAsOrdinaryComments`, the same 39 rows with `/** z */` last | FMT-DOC-003, FMT-DOC-014 | twin comparison over `AssertRuleResult` | green |

The 39 rows: 25 of `SeveralCommentsPositions` (what stands in front of and behind the comments, with `// d` below) and 14 of `SeveralCommentsFollowers` (what stands below them, directives and disabled text included).

- 17 red rows fail because the second run changes the output of the first (a blank line appears above the moved comments): `Return`, `If`, `For each`, `While`, `Throw`, `Break`, `Try`, `Behind a declaration`, `Behind a block`, `Behind a block, in front of return`, `Between two switch sections`, `Lambda body`, `Delimited comment below`, `Delimited and single-line comment below`, `Delimited documentation comment below`, `Two comment lines below`, `Comment line and documentation comment below`.
- The other 14 red rows are stable and fail on the output of the first run: the comments leave the code, or the blank line above the comment line is missing.
- Green rows: `Behind the brace of a block`, `Behind a case label`, `Blank line above the comment below`, `Two blank lines above the comment below`, `Nothing below`, `Pragma below`, `Disabled text below`, `Active conditional group below`.
- The expected value of a row is the output of the same code with ordinary comments, as FMT-DOC-014 states it. I read all 39 of these outputs (from `scripts/format.sh`) against the requirements.

### F2

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `UsingDirectiveDocumentationCommentTests.BothCommentsAroundAnOrdinaryCommentArePlacedAboveTheirDirective` (the reproduction and spec example) | FMT-USING-006, FMT-DOC-015 | `AssertRuleResult` | red: `/** a */` stays behind `using System.Text;` |
| `...BothDelimitedCommentsAroundAnOrdinaryCommentArePlacedAboveTheirDirective` | FMT-USING-006, FMT-DOC-015 | `AssertRuleResult` | red: same |
| `...EveryCommentIsPlacedAboveItsDirectiveWhereOrdinaryCommentsStandBetweenThem` (three documentation comments) | FMT-USING-006, FMT-DOC-015 | `AssertRuleResult` | red: only the last one moves |
| `...BothCommentsAroundAnOrdinaryCommentArePlacedAboveTheirDirectiveInsideANamespace` | FMT-USING-006, FMT-DOC-015 | `AssertRuleResult` | red: `/** a */` stays behind |
| `...CommentLineBelowCommentsThatMoveAboveTheirDirectiveLeadsTheNextDirective` (F1 and F2 together) | FMT-USING-006, FMT-DOC-015 | `AssertRuleResult` | red: the 3 comments go to `using System.Linq;` |
| `...SeveralCommentsMoveWithTheirDirectiveInFrontOfANamespace` (F1 with using directives) | FMT-USING-006, FMT-DOC-014 | `AssertRuleResult` | red: the 3 comments go to `using System.Linq;` |
| `...CommentDetachedFromTheCommentOfTheTypeStaysWhileTheOneBehindTheOrdinaryCommentMoves` | FMT-USING-006, FMT-DOC-015 | `AssertRuleResult` | green: the other side, must stay |
| `...EveryCommentStaysBehindItsDirectiveWhenACommentLineDetachesThemFromTheCommentOfTheType` | FMT-USING-006 | `AssertRuleResult` | green: the other side, must stay |
| `RH7207...AnalyzerTests.FixPlacesBothCommentsAroundAnOrdinaryCommentAboveTheirDirective` | FMT-USING-006, FMT-DOC-015 | `Verify` | red: `/** a */` stays behind |
| `RH7207...AnalyzerTests.FixPlacesBothDelimitedCommentsAroundAnOrdinaryCommentAboveTheirDirective` | FMT-USING-006, FMT-DOC-015 | `Verify` | red: same |

### Answer 1A

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5022...FormatterTests.VerifyFormatterRemovesBlankLineBelowOrdinaryCommentThatFollowsDocumentationComment`, 5 rows (updated: blank line and RH5022 markup are back in the class and the enum) | unchanged tags: FMT-BLANK-007, FMT-BLANK-012, FMT-DOC-001, FMT-DOC-002, FMT-DOC-003, FMT-DOC-014, SHARED-BLANK-010 | `VerifyFormatter` | red, 5 rows: the blank line stays in the class and the enum |
| `CommentBehindOpeningBraceTests.BlankLineBelowCommentsMovedOffTheBraceIsRemoved` (spec example, `#region` and own-line comment included) | FMT-BLANK-007, FMT-BLANK-010, FMT-DOC-001, FMT-DOC-002 | `AssertRuleResult` | red: the blank line stays in `C` and `E` |
| `...NoBlankLineStandsBelowCommentsMovedOffTheBrace`, 9 rows: 3 comments, 0 to 2 blank lines; namespace, struct, enum, a comment line below, a `#pragma` below | FMT-BLANK-007, FMT-DOC-001 | `AssertRuleResult` | red, 4 rows: `/** a */ // b` and `/** a */ /* b */` with 1 or 2 blank lines, where one stays; the other 5 green |
| `RH5404...AnalyzerTests.VerifyFixRemovesTheBlankLineBelowCommentsMovedOffTheBrace`, LF and CRLF | RH5404-003, FMT-BLANK-007, FMT-DOC-001 | `VerifyCodeFixWithEndOfLine` | red: the blank line stays |

### Answer 2B

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `UsingDirectiveDocumentationCommentTests.OneSpaceStaysWhereACommentMovesAwayInFrontOfAnOrdinaryComment`, 6 rows | FMT-USING-006 | `AssertRuleResult` | red, 4 rows: `Single-line comment behind it`, `Delimited comment behind it`, `Ordinary comments on both sides` (two spaces), `Two comments that move` (three spaces); the 2 rows with a space on one side only are green |
| `RH7207...AnalyzerTests.FixKeepsOneSpaceInFrontOfTheOrdinaryCommentBehindACommentThatMoves` | FMT-USING-006 | `Verify` | red: two spaces |

No assertion was dropped or weakened.

## Scenarios

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| F1 | LF (the assertion stops there; CRLF runs behind it) | formatter | reproduced | the first-run output is that of `08-spec-author.md`, not that of FMT-DOC-014 |
| F2 | LF (same) | formatter | reproduced | `/// c` moves alone |
| F2 | LF | RH7207 fix | reproduced | same |

The second-run change of F1 shows in the 17 twin rows named above, which check stability first. All other red tests stop at the output of the first run; their second-run assertion takes effect once that output is right.

## Not covered, and why

- `using System.Text;    /** a */ // b` (several spaces): an open question, as the task states.
- Undecided, no test: the 3 comments behind the brace of a **type**, a blank line, then `// d` or a directive in front of a member. `/// c` moves onto its own line; FMT-BLANK-010 removes the blank line below it, while SHARED-BLANK-011, read on the source, keeps it, and no text says which form it is read on. The branch removes it, and `--check` on that output reports nothing:

  ```csharp
  class C
  { /** a */ /* b */
      /// c
      // d
      int _a;
  }
  ```

  With `#pragma` in place of `// d`, the same. It damages nothing, and no corpus was searched.
- A directive directly below the 3 comments, without a blank line or comment line between: compiler error CS1040 (SHARED-BLANK-011), so the formatter leaves such input unchanged.
- `/// d` directly below `/// c`: one comment with it (FMT-DOC-003), pinned by `CommentsBehindStatementsStayAsWritten`.
- A region directive below a comment moved off the brace, with 0 to 2 blank lines: pinned by `CommentBehindOpeningBraceTests.OneBlankLineStandsBetweenDocumentationCommentMovedOffTheBraceAndRegionDirective`.
- Fix All: no new scenario; the RH7207 and RH5404 classes hold theirs, and the repair changes one block or one type at a time.

## Commands

All in Release, on the final tests:

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~SeveralCommentsBehindCodeTests|FullyQualifiedName~DocumentationCommentOrdinaryTwinTests|FullyQualifiedName~UsingDirectiveDocumentationCommentTests|FullyQualifiedName~CommentBehindOpeningBraceTests"`: 52 failed, 253 passed
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5022OpeningBraceMustNotBeFollowedByBlankLineFormatterTests|FullyQualifiedName~RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzerTests|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineAnalyzerTests"`: 9 failed, 325 passed
- `scripts/test.sh --project architecture`: 367 passed

Every failure is a red test named above.

## Follow-up candidates

_None._
