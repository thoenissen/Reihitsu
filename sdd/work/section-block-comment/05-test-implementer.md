Role: test implementer
Commit: ca9a531 (production code as on `main` at c0c1e29)
Verdict: tests written

No existing test was changed. `SBC` is the new class `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/SwitchSectionBlockBehindCommentTests.cs` (29 test cases, 13 red). Its helper, `AssertRuleResult`, checks LF and CRLF, a second pass, and every phase run alone on the output (FMT-PIPE-027).

## Tests

"Red" means that the test fails on the brace that stays behind the `*/`, unless stated otherwise.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SBC.BlockBehindCommentsOfTheLabelsLineStartsTheLineBelow` (first example) | FMT-BREAK-103, FMT-BREAK-008, SHARED-COMMENT-012 | `AssertRuleResult` | red |
| `SBC.BlockBehindALineBreakBelowTheLabelStaysWhereItStands` (second example) | FMT-BREAK-103 | `AssertRuleResult` | green |
| `SBC.BraceStartsTheLineBelowTheCommentsOfTheLabelsLine`, 9 rows | FMT-BREAK-103; FC-003, FC-021 | `AssertRuleResult` | 5 red: one-line comments then a tail, documentation comment then a tail, two comments over several lines, tail that touches the brace, tabs; 4 green: one-line comment that touches the brace, tail then `//`, tail then `///`, `///` |
| `SBC.BraceBehindALineBreakOutsideTheCommentsStays`, 9 rows | FMT-BREAK-103; FC-003, FC-005, FC-012, FC-019, FC-020 | `AssertRuleResult` | 7 green; 2 red on the phase check, see below: `/** a */ {` below the label, and below `// c` |
| `SBC.BlankLineInFrontOfTheBraceGoesAndTheBraceKeepsItsPlace`, 3 rows | FMT-BREAK-103 | `AssertRuleResult` | green |
| `SBC.BraceInTheActiveBranchOfAConditionalGroupStaysBehindTheComment` | FMT-BREAK-103; FC-020 | `AssertRuleResult` | green |
| `SBC.LaidOutBlockBehindACommentTailStartsTheLineBelow` (input is the output of `main`) | FMT-BREAK-103; FC-027 | `AssertRuleResult` | red |
| `SBC.CommentBehindTheLastLabelDecidesForEveryKindOfLabel` (three labels, comment behind an earlier label, `when`, comment in front of the colon, `default`) | FMT-BREAK-103; FC-003 | `AssertRuleResult` | red |
| `SBC.BlockIsPlacedWhateverItHoldsAndWhateverFollowsIt` | FMT-BREAK-103; FC-002 | `AssertRuleResult` | red |
| `SBC.BlocksOfNestedSwitchesStartTheirLinesInOneRun` | FMT-BREAK-103; FC-027 | `AssertRuleResult` | red |
| `SBC.WrittenAndInsertedBlocksGetTheSameLines` | FMT-BREAK-103, FMT-SWITCH-015 | `AssertRuleResult` | red |
| `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyFixPlacesSwitchSectionBlockBelowCommentOfTheLabelsLineInLambdaOfMethod`, LF and CRLF (change doc, entry 2) | SHARED-BODY-003, FMT-BREAK-103; FC-032 | `Verify` | red, both |

**Two rows are red for another reason than the handovers name.** For `case 1:⏎/** a */ {` and `case 1: // c⏎/** a */ {` the final text on `main` is the expected one. The line-break phase alone, however, inserts a blank line above the comment, and the blank-line phase removes it again in every pass:

- `LineBreakPhase changes the final output … (FMT-PIPE-027). First difference at line 8: expected "/** a */ {", phase returned ""`; `scripts/trace.sh` shows the same two changes.
- FMT-BREAK-103 asks the phase to leave the brace where it stands, so the rows belong to it. No final output changes when they turn green.
- It occurs when the first comment on the brace's line is a one-line `/** */`. `/* a */ {`, `/* a */ /** b */ {`, a `/** */` over two lines, `/** a */⏎{`, and `/** a */ A();` do not show it.

All inputs and expected outputs of the `SBC` tests that have a full source text, except the conditional group, compile (`scripts/compile-fixture.sh`).

## Not covered, and why

- **No comment in the gap:** pinned by `SwitchSectionLineStartTests.BlockAsFirstStatementStartsItsOwnLine` and `LineBreakRequirementTests.SwitchStatementSectionBlockAndSwitchExpressionBracesStartTheirOwnLines`.
- **`A(); /* a⏎b */ {`, `; /* a⏎b */ {`, and the block's `}` behind a tail:** FMT-BREAK-103 does not decide them, and today's output contradicts the requirements that do (FMT-BREAK-002, SHARED-COMMENT-012). A test would pin a known defect (`squad/deferred/line-start-token-behind-multi-line-comment-tail.md`).
- **`case 2: [X] { A(); }`:** never compiles (CS7014), as the skeptic states.
- **RH5104 on the new output:** the rule does not change. `RH5104CommentsMustBeOnTheirOwnLineAnalyzerTests` already holds a comment behind another comment's tail on a line without code.
- **RH5111, RH7101, and the other fixes that lay out the block; the block in a lambda; Fix All:** each fix hands its node to the same pipeline, so the RH3202 test stands for them, and its block stands in a lambda. Its Fix All is pinned by the class's `GetFixAllScenario`.
- **Fixes that keep the block as a part, such as RH5403 and RH5417:** they do not lay out the gap, so the change does not reach them.
- **Existing tests of the changed output:** a multi-line `rg` over `tests/` for a comment that opens behind a label's colon and closes in front of `{` finds none.
- **Other matrices and classes:** no token is removed, no type is read, no walk is added, no shape is declared unsupported (as in `03-skeptic.md`).

## Commands

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~SwitchSectionBlockBehindCommentTests"`: 13 failed, 16 passed
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests"`: 2 failed (the new test), 156 passed
- `scripts/test.sh --no-build --project formatter --filter "FullyQualifiedName~SwitchSectionLineStartTests|FullyQualifiedName~BracedSwitchSectionCommentLayoutTests|FullyQualifiedName~SwitchSectionBehindMultiLineCommentTests"`: 84 passed
- `scripts/test.sh --project architecture`: 368 passed, `EveryRequirementOfAnEnforcedSpecIsCovered` included

## Follow-up candidates

- **A blank line appears above a one-line `/** */` that shares its line with the `{` of an `if`, a `while`, or a `switch` statement.** `if (x == 1)⏎/** a */ {` becomes `if (x == 1)⏎⏎/** a */ {`; a second run is stable. With `/* a */` in place of `/** a */`, `00-lead.md` records the brace as staying, without a blank line. Run with `scripts/format.sh` and `scripts/trace.sh` (LF); only the line-break phase writes the line, against FMT-BREAK-030. No code is damaged. No corpus hit in `src/`; `thoenissen/Scruffy` not searched. `squad/deferred/rh5403-doc-comment-between-header-and-brace.md` shows the same blank line through RH5403, so this is a sighting there: `register`.
