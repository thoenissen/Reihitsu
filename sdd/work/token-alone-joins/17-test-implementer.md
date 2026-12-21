Role: test implementer
Commit: 1a31dd9 (tests written on top of it; the commit holding this handover follows)
Verdict: tests written

Repair round 1: audit 1 findings #1 and #2 (15-auditor.md), the lead's decisions 16 and 17, and the cells of 16-spec-author.md. The prompt asked for tests and carried no intended fix, suspected cause, or hoped-for verdict; none was used.

## thoenissen/Reihitsu#2104 (finding #1: the slice exception through `and`/`or`, FMT-BREAK-022, FMT-BREAK-072, FMT-PIPE-027)

All tests are in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/SpreadAndSliceJoinTests.cs`, on `AssertRuleResult`. That helper checks LF and CRLF, a second pass, and the per-phase check of FMT-PIPE-027 (`PhaseStabilityCheck`). Expected outputs come from the spec example of FMT-BREAK-072 (cells 1 and 2, exact text) and from the auditor's fixtures `/tmp/aud/s1`, `/tmp/aud/s6`, `/tmp/aud/s8` (cells 3 to 7). The inputs derived for cells 3 to 7, and for the two cells I added, were formatted with `scripts/format.sh` in `/tmp/ti/slice.cs`. The final outputs match the auditor's files and the reach FMT-BREAK-022 now states. `scripts/trace.sh` on that output shows `LineBreakPhase` writing `..{` and `HorizontalSpacingPhase` writing `.. {` back, for exactly the cells listed as failing below.

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleBraceOfTheLeftOperandOfASlicesOrPatternJoinsAndTheBraceBehindNotKeepsItsLine` (cells 1 `or null`, 2 `not` boundary) | FMT-BREAK-072, FMT-BREAK-022, FMT-PIPE-027 | `AssertRuleResult` | fails: `LineBreakPhase changes the final output under LF line endings when it runs alone (FMT-PIPE-027) … expected ".. {", phase returned "..{"` |
| `BraceOfTheLeftOperandOfASlicesAndPatternJoinsTheRangeOperator` (cell 3, `and not null`) | FMT-BREAK-072, FMT-BREAK-022, FMT-PIPE-027 | `AssertRuleResult` | fails, same message |
| `BraceOfTheLeftOperandOfANestedLeftOperandJoinsTheRangeOperator` (`{…} or null or []`: the left operand of the left operand, the "and so on" of FMT-BREAK-072) | FMT-BREAK-072, FMT-BREAK-022, FMT-PIPE-027 | `AssertRuleResult` | fails, same message |
| `BraceOfTheRightOperandOfASlicesOrPatternStartsItsOwnLine` (cell 4: the left brace joins, the right operand's brace sits on its own line under `or`) | FMT-BREAK-072, FMT-BREAK-022, FMT-PIPE-027 | `AssertRuleResult` | fails, same message (on the left brace) |
| `BraceOfTheRightOperandBehindNullOrStartsItsOwnLine` (`.. null or⏎{`, the FMT-BREAK-022 example text) | FMT-BREAK-072, FMT-BREAK-022 | `AssertRuleResult` | passes |
| `BraceOfTheLeftOperandOfASlicesOrPatternJoinsInACaseLabel` (cell 5) | FMT-BREAK-072, FMT-BREAK-022, FMT-PIPE-027 | `AssertRuleResult` | fails, same message |
| `BraceOfTheLeftOperandOfASlicesOrPatternJoinsInASwitchExpressionArm` (cell 6) | FMT-BREAK-072, FMT-BREAK-022, FMT-PIPE-027 | `AssertRuleResult` | fails, same message |
| `ParenthesisOfTheLeftOperandOfASlicesAndPatternJoinsTheRangeOperator` (cell 7, `..(⏎not null⏎)⏎and not []`) | FMT-BREAK-072, FMT-BREAK-022 | `AssertRuleResult` | passes (the separator the join writes equals the spacing phase's) |
| `BraceInsideASlicesParenthesizedPatternStartsItsOwnLine` (`..(⏎{…} or null)`: the walk stops at a parenthesized pattern) | FMT-BREAK-072, FMT-BREAK-022 | `AssertRuleResult` | passes |

FMT-PIPE-027 is tagged only on the tests whose failure is the per-phase check, because that is the requirement the bug violates. The passing boundary cells test the reach of the exception and carry only FMT-BREAK-022 and FMT-BREAK-072. The failures show under LF, which the helper runs first. The auditor recorded the same failure under CRLF, and after the fix the same test runs CRLF too.

### Not covered, and why
- `..⏎not⏎{` (the auditor's cell `d`, output `..not`): it is not among the cells 16-spec-author.md lists, the change does not reach it (no brace is the slice's first token), and FMT-BREAK-041 decides the brace behind `not`. The `.. not⏎{` boundary is pinned by the spec-example test.
- A brace in a subpattern behind the `..` (`.. { P: {⏎…} }`): the inner brace is the walk's other stop. Its own-line layout comes from FMT-BREAK-022's general rule, and the change does not move it. The walk goes up through `BinaryPatternSyntax` left operands only, so a subpattern cannot reach it. The parenthesized-pattern stop is tested instead.
- Comment or directive cells: FMT-UNSUP-017 refuses a comment or directive behind the `..` (existing tests in `UnsupportedTokenAloneGapCommentTests`). The change does not touch that gap.

## thoenissen/Reihitsu#2108 (finding #2: the `;` behind a kept method expression body, FMT-BREAK-009)

The tests are in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/DeclarationSemicolonJoinTests.cs`, on `AssertRuleResult`. They cover behavior that exists today, so they pass on this head. To show that they cover the branch the auditor named, I ran a mutation outside the repository: a `git archive HEAD` copy in `/tmp/ti/wt` with `or JoinedGap.ExpressionBodySemicolon` removed from `DeclarationSemicolonLineBreakRewriter.cs` line 77. In that copy the first two tests below fail and the directive boundary passes.

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SemicolonBehindTheKeptExpressionBodyOfAnAsyncMethodOfAnUnknownTaskTypeJoins` (aliases `T` and `V`, a blank line before the `;`, an expression over two lines, custom `MyTask`, an arrow below a constraint clause) | FMT-BREAK-009, FMT-STRUCT-025 | `AssertRuleResult` | passes; fails under the mutation |
| `SemicolonBehindAnExpressionBodyKeptForAConditionalGroupJoins` (a method, a constructor, a finalizer, an operator, and a conversion operator, each kept because an `#if`/`#else` in the span from the arrow to the `;` has its `#endif` behind the `;` (FMT-STRUCT-007); the active `#else` branch holds `+ 2⏎;`, joined to `+ 2;`) | FMT-BREAK-009, FMT-STRUCT-007 | `AssertRuleResult` | passes; fails under the mutation |
| `DirectiveInFrontOfTheSemicolonOfAKeptExpressionBodyKeepsItBelow` (an `async T` method whose balanced `#if DEBUG` group closes in front of the `;`: unchanged) | FMT-BREAK-009, FMT-BREAK-001 | `AssertRuleResult` (no expected value: unchanged) | passes |

Constructors, finalizers, operators, and conversion operators cannot be `async`, so FMT-STRUCT-025 never keeps their bodies. FMT-STRUCT-007 is the only reason the formatter keeps one, and in every such shape the token in front of a joinable `;` stands on a line below the directive. In the second test I wrote the `+ 2` continuation lines at the columns the formatter writes, so that the test asserts only the join of the `;`. Those columns put the `+` under the left operand, the same layout shown for the other members (an existing requirement this run does not change).

### Not covered, and why
- The directive boundary for a body kept by FMT-STRUCT-007: this is the `;` below `#endif` in `MemberArrowJoinTests.SpecExampleArrowOfAMemberKeptForAConditionalGroupJoinsInTheCompiledBranch`, already pinned there.
- A comment in front of such a `;`: FMT-UNSUP-017 refuses it (`ExpressionBodySemicolonCommentReason`, existing precheck tests).
- An `async` local function of an unknown task type: its `;` ends a statement, which is FMT-BREAK-051's gap, not this branch.

## thoenissen/Reihitsu#2103

No tests in this round. Neither finding reaches it.

## Commands
```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/token-alone-joins/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.SpreadAndSliceJoinTests|FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.DeclarationSemicolonJoinTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/token-alone-joins/timing.log scripts/test.sh --project architecture
```
Results on this head: the formatter filter ran 19 tests, 6 failed (the six marked above) and 13 passed. Architecture ran 331 tests, all passed. `scripts/format.sh` on both files reported 0 of 2 files changed.

## Follow-up candidates
_None._
