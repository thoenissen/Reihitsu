Role: test implementer
Commit: d76b6885
Verdict: tests written

Repair round 2, item 1 of the worklist. Only test files changed.

Every expected value comes from RH5120-009 or its examples, which a script copied from the spec file. The failures below were seen on this commit, each on the expected text and none on a compile error or a helper. For the kinds of body and the comment line, `apply-fix.sh RH5120` gives the same layout today for the same body behind `while (a)`, LF and CRLF. No test was run against an implementation of RH5120-009.

## Tests

Class names stand in bold above their tests. The tests of the three RH5120 classes run under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| **`RH5120EmbeddedStatementsMustStartOnTheirOwnLineLaterLinesTests`** (new) | | | |
| `LinesWrittenFromTheDoAreLaidOut` | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `LinesWrittenFromTheBodyKeepTheirCode` | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | passes |
| `ColumnOfTheBodyAndNotTheOwnersKindDecides` | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `LinesLeftOfTheBodyAreLaidOutBehindOtherOwners` | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `OwnerThatDoesNotStartItsLineIsMeasuredFromBothColumns` | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `OnlyLinesThatMoveWithTheBodyCount` | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `ElseBelowTheColumnOfTheDoIsLaidOut` | RH5120-009 | `VerifyCodeFixWithEndOfLine` | fails |
| `BracesOfEveryKindOfBodyInTheColumnOfTheDoAreLaidOut` | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `LambdaBlockInTheColumnOfTheDoIsLaidOut` | RH5120-009 | `VerifyCodeFixWithEndOfLine` | fails |
| `UnbracedBodyOfAnIfOneLevelRightOfTheDoIsLaidOut` | RH5120-009 | `VerifyCodeFixWithEndOfLine` | fails |
| Fix All scenario | – | `GetFixAllScenario` | fails |
| **`RH5120EmbeddedStatementsMustStartOnTheirOwnLineLaterLineColumnTests`** (new) | | | |
| `LineOfADoInAColumnWrittenFromItIsLaidOut` | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `LineOfADoInAnotherColumnKeepsItsCode` | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | passes |
| `LineAWholeNumberOfLevelsRightOfTheBodyKeepsItsCode` | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | passes |
| `LeftmostLaterLineDecidesAndNotTheFirst` | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `LinesOfADoBehindALabelAreMeasuredFromTheDo` | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `LinesOfADoBehindAStatementAreMeasuredFromTheDo` | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `BracesBehindAShortHeaderAreMeasuredFromTheBody` | RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `CommentLineOfTheBodyCounts` | RH5120-009 | `VerifyCodeFixWithEndOfLine` | fails |
| `BlankLineDirectiveAndCommentInColumnZeroDoNotCount` | RH5120-009 | `VerifyCodeFixWithEndOfLine` | passes |
| `LaterLineOfTheHeaderOneLevelRightOfTheOwnerKeepsItsCode` | RH5120-004, RH5120-009 | `VerifyCodeFixWithEndOfLine` | passes |
| Fix All scenario | – | `GetFixAllScenario` | fails |
| **`RH5120EmbeddedStatementsMustStartOnTheirOwnLineLaidOutBodyTests`** | | | |
| `LaterLineLeftOfTheBodyLaysItOutWhereverTheMoveWouldPutIt` (changed) | RH5120-005, RH5120-009 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `ResultForADoDoesNotDependOnWhetherTheOuterOrTheInnerBodyIsFixedFirst` (new) | RH5120-005, RH5120-009 | `ApplyCodeFixesAtInOrderAsync` | fails |
| **`EmbeddedStatementRuleOrderTests`** | | | |
| `IfWithABlockBehindADoGetsOneLayoutInEveryOrder` (new) | RH5120-004, RH5120-009, RH5403-003 | `VerifyEveryOrderAsync` | passes |
| **`ReihitsuFormatterLayoutOnlyModeEmbeddedStatementTests`** | | | |
| `BodyThatIsAPartWithALineWrittenFromTheDoIsLaidOut` (new) | FMT-PIPE-045, RH5120-009 | `AssertFormats` | fails |
| `BodyThatIsAPartWithALineWrittenFromItselfKeepsItsCode` (new) | FMT-PIPE-045, RH5120-009 | `AssertFormats` | passes |

The tests that pass now hold the side on which the statement keeps its code, apart from the rule-order test. That one passes because the RH5204 fix corrects the braces the RH5120 fix leaves one column off, and without RH5204 the RH5403 fix leaves the braces under the `if`. The state in between, braces one level right of the `do`, is in `LinesWrittenFromTheDoAreLaidOut`, which fails.

Existing test changed (decision 11): `LaterLineInTheColumnOfTheOwnerDecidesWhetherTheBodyKeepsItsLines` is now `LaterLineLeftOfTheBodyLaysItOutWhereverTheMoveWouldPutIt`. Its input is unchanged; its first loop is now expected to be laid out like the second. The boundary of a `while`, one column left of the body and in its column, is in `LinesLeftOfTheBodyAreLaidOutBehindOtherOwners`.

No other existing test asserts an output RH5120-009 changes: the spec author's prototype run of the RH5120, RH5121, rule-order, and layout-only tests failed on this test alone (`13-spec-author.md`).

## Scenarios (bug fix)

_N/A — behavior change._

## Not covered, and why

- **A comment in front of the owner on its line, as the start of the columns:** on a line of ordinary code SHARED-FIX-017 withholds the fix. In an interpolation, the shortest comment, `/**/`, puts a `do` and its body so far right that a line one or two levels right of the comment stands left of the body, in its column, or in a level of the `do`, unless the body follows the `do` without a space (`do(x).M();`). Each of those is tested without the comment.
- **`foreach`, `fixed`, `await` owners with lines of each column:** their headers are wider than two levels, so only "left of the body" can apply; `BodyWrittenFromTheOwnersLineIsLaidOut` and `CodeInsideALaidOutBodyGetsNoBraces` have `while`, `using`, and `foreach`.
- **The code from the `while` of a `do` under RH5120-009:** it keeps the condition of FMT-PIPE-035 alone, which `WhileOfADoThatCannotKeepItsLinesIsLaidOut` pins; where the owner starts its line, the two conditions give the same result (`13-spec-author.md`).
- **`#if` and disabled text in the body:** they keep their column as the `#pragma` line does (FMT-PIPE-035), which has a test.
- **Cost (FC-046):** `EmbeddedStatementRuleCostTests` measures the analysis and the registration; the condition is read when the fix is applied.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5120|FullyQualifiedName~EmbeddedStatementRuleOrder"
scripts/test.sh --project formatter --filter "FullyQualifiedName~LayoutOnlyModeEmb"
scripts/test.sh --project architecture
```

On this commit: 36 failed and 107 passed, 1 failed and 6 passed, and 375 passed. The architecture run preceded an edit of one comment and one call in the rule-order test.

## Follow-up candidates

_None._

The prompt carried no intended fix, cause, or hoped-for verdict.
