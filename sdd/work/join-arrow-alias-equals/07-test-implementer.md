Role: test implementer
Commit: 254eeb2
Verdict: #1648: tests written (one existing test updated); #1863: no change; #1646: no change

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The expected value comes from maintainer answer batch-2 1A and FMT-UNSUP-017's row "A lambda's parameter list", which refuses `x /* c */ => x` on one line. Decision 4 in `00-lead.md` points to the same answer.

## thoenissen/Reihitsu#1648

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ArrowSpacingTests.CommentInFrontOfTheArrowOfALambdaIsUnsupported` (was `CommentInFrontOfTheArrowKeepsItsPlace`, tagged FMT-SPACE-017 and FMT-SPACE-013) | FMT-UNSUP-017 | `AssertUnsupportedFor(LambdaParameterListCommentReason, input, "/* a */")` | passes on this head. It fails on `d229b26` (before the implementation) for the right reason: `AssertUnsupportedFor` line 416 shows the input was formatted, not returned unchanged |

The input stays `Func<int, int> f = y/* a */=>y;`. Only the assertion changed: the old one expected formatting to `y/* a */ => y`, and the new one expects the input refused and unchanged. Its form follows the refusal test next to it in the same class, `CommentBehindTheArrowOfASwitchArmIsUnsupported`.

### Do FMT-SPACE-017 and FMT-SPACE-013 stay covered? (coverage first)
- **A supported input for the old test's intent no longer exists.** The intent was a comment that the token in front of an arrow carries, followed by the arrow after one space. Every kind of arrow now refuses a comment in front of it:
  - a lambda's arrow, under FMT-UNSUP-017's new row: `UnsupportedLambdaArrowLeadingCommentTests`, including the row "Comment without whitespace around it", `x/* c */=> x`;
  - the arrow of a member's, accessor's, or local function's expression body, under FMT-UNSUP-013: `UnsupportedExpressionBodyArrowLeadingCommentTests`, `ExpressionBodyArrowCommentTests`;
  - a switch arm's arrow, under FMT-UNSUP-017's arm row: `UnsupportedJoinedGapCommentTests` line 307 (`1 /* c */ => 2,` on one line), and `UnsupportedSwitchArmExpressionCommentTests` line 227.

  The combination of the two spacing rules at an arrow cannot be reached, so no replacement test was written. Neither spec example of FMT-SPACE-017 or FMT-SPACE-013 has a comment in front of an arrow.
- **FMT-SPACE-017** stays pinned by eleven other tests in `ArrowSpacingTests`, covering every kind of arrow, joined arrows, and already-spaced arrows. Further pins: `SameLineGapRulePhaseTests` (lines 34, 218, 508, among them `DocumentationCommentBehindTheArrowKeepsItsPlace`) and `ReihitsuFormatterSameLineGapTests`.
- **FMT-SPACE-013** stays pinned by:
  - its spec example: `HorizontalSpacingRequirementTests` line 779, whose `a/* two */  + 1` is the same "no whitespace in front of the comment" shape;
  - `SameLineGapRulePhaseTests.CommentsBehindTheBraceAndBetweenAccessorsKeepTheirPlace`;
  - `MultiLineCommentGapSpacingTests` (4 tests);
  - the tagged tests in `RelationalPatternSpacingTests`, `DeclaredNameSpacingTests`, `ConstraintClauseColonSpacingTests`, `WhenSpacingTests`, and `HoleAnchorOnUnmovedLineAlignmentTests`.

### Search for other existing tests with trivia in front of a lambda's arrow
All searches ran over `tests/` (every project and file type, excluding `bin/` and `obj/`) and over `src/` for self-hosting:
- `rg -e '\*/\s*=>'`: a block comment directly in front of an arrow, with or without whitespace. This is the spelling the earlier search missed.
- `rg -U -e '(//[^\n]*|\*/|#[a-z]+[^\n]*|#endif|#endregion)\s*\n\s*=>'`: a line comment, block comment, or directive at the end of a line, with the arrow starting the next line, blank lines in between included.
- `rg -e '(//[^"\\]*|\*/|#[a-z]+[^"\\]*)(\\r)?\\n\s*=>'`: the same in escaped `\n` and `\r\n` strings.

The hits outside `ArrowSpacingTests` fall into four groups:
- **Member, accessor, constructor, operator, indexer, local-function, or switch-arm arrows.** These were refused before this run or are analyzer-only. Among them: `ExpressionBodyArrowCommentTests`, `ExpressionBodiedMethodTests`, `ExpressionBodiedIndexerTests`, `ExpressionBodiedConstructorTests`, `ExpressionBodyDirectiveGuardTests`, `GetOnlyMemberExpressionBodyTests`, `CliHiddenCodeEndToEndTests`, and the analyzer tests for RH5040, RH5110, RH5401, RH5419, RH3202, RH3209, RH3210, and RH7101.
- **Lambda arrows written by this run.** These already assert the refusal: `UnsupportedLambdaArrowLeadingCommentTests`, `UnsupportedExpressionBodyArrowLeadingCommentTests.CommentInFrontOfTheArrowOfALambdaGivesTheReasonOfTheLambda`, `RH5205….NoFixIsOfferedForALambdaWithACommentInFrontOfItsArrow`, and `RH5417….NoFixIsOfferedForAMemberThatHoldsALambdaWithACommentInFrontOfItsArrow`.
- **Inside `#if` disabled text.** `RH7101` line 2662 has a lambda-hosted local function's arrow, which is a member arrow and not in the gap.
- **`src/`.** No hits.

No other existing test asserts a supported output for a comment, directive, or disabled text in front of a lambda's `=>`.

### Not covered, and why
- No new test. The refusal of the one-line form without whitespace is pinned by `UnsupportedLambdaArrowLeadingCommentTests` row "Comment without whitespace around it". The updated test keeps the old input, so the old test's case stays pinned.
- The other failure classes are covered by `05-test-implementer.md`. Only one assertion of one existing test changed.

## thoenissen/Reihitsu#1863
No change in this round.

## thoenissen/Reihitsu#1646
No change in this round.

## Commands
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~ArrowSpacingTests"`
- `scripts/test.sh --configuration Debug --project formatter`: `Passed! - Failed: 0, Passed: 8097` on this head plus this change.

## Follow-up candidates
_None._
