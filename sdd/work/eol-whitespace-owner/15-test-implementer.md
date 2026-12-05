Role: test implementer
Commit: 0330f7b (head the tests ran on; the commit that adds them follows it)
Verdict: tests written

This is repair round 2, decision 13 (auditor 14, finding #3). My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I ignored nothing for that reason. I derived the members from the code below and did not copy the auditor's suggestion.

The tests are in `tests/Reihitsu.Formatter.Test/Regression/Cleanup/EndOfLineWhitespaceOwnerTests.cs`. Each one reads `SwitchCaseBracePhase` through `ObservedPipeline` with `AssertPhaseLineEndsWith`, which checks the exact ending whitespace under LF and CRLF and asserts the line ending of the phase output. No production code was changed.

## Members derived

`GetCarriedTrailingTrivia(…, endsLine: true)` has two sides: the trailing list holds a line break, or it holds none. It holds none when the input writes the next token on the same line, because the line-break phase then puts the line break into that token's leading trivia. The callers that pass `endsLine: true` are in `SwitchCaseBraceRewriter`:
- the last label (line 672);
- the last block statement (line 629), whose next token is either the terminal `break` or, with no `break`, the next label or the switch's `}`;
- the terminal `break` (line 718), only when `IsLastLineEndedByFollowingToken` is false.

A `//` comment takes the rest of the line into its own text, so the comment variants use `/* */`.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SwitchCasePhaseKeepsTheSpacesBehindTheLastLabelWhenTheFirstStatementStandsOnItsLine` (`case 1:···K(2);`) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | pass |
| `SwitchCasePhaseKeepsTheSpacesBehindACommentBehindTheLastLabelWhenTheFirstStatementStandsOnItsLine` (`case 1: /* l */···K(2);`) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | pass |
| `SwitchCasePhaseKeepsTheSpacesBehindTheLastStatementWhenTheTerminalBreakStandsOnItsLine` (`K(3);···break;`) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | pass |
| `SwitchCasePhaseKeepsTheSpacesBehindACommentBehindTheLastStatementWhenTheTerminalBreakStandsOnItsLine` (`K(3); /* n */···break;`) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | pass |
| `SwitchCasePhaseKeepsTheSpacesBehindAReturnThatEndsTheBlockWhenTheNextLabelStandsOnItsLine` (`return;···case 2:`, last statement with no `break`) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | pass |
| `SwitchCasePhaseKeepsTheSpacesBehindTheTerminalBreakWhenTheCloseBraceOfTheSwitchStandsOnItsLine` (`break;···}`) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | pass (boundary, see below) |

How I checked that the tests discriminate:
- **Pre-repair code.** I temporarily restored `BlockWrapTriviaUtilities.cs` to its state before b31d9f5 and then restored it again. The first 5 tests fail on their whitespace alone: expected `"···"`, actual `""`. The 9 tests from handover 10 fail the same way.
- **Targeted mutant.** I temporarily changed the code to strip ending whitespace only when the list holds no line break, which is the regression the auditor described, and then restored it. Exactly the first 5 tests fail. All 44 others pass, including every earlier phase-level test, so the new tests close the gap that finding #3 names.
- **The `break;···}` test.** It passes on both variants. The line-break phase puts the switch's `}` on its own line through its leading trivia, so `IsLastLineEndedByFollowingToken` is true and the `break` goes through `endsLine: false`. No input reaches the no-line-break side for the terminal `break`. I kept the test because it pins the `}` variant of that boundary next to the existing `case 2:` variant (`SwitchCasePhaseKeepsTheSpacesBehindATerminalBreakWhoseLineTheNextLabelEnds`).

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Next token on the same line as the last label, the last statement, or the `return` | LF, CRLF | `SwitchCaseBracePhase` output | as specified on this head | `···` kept |

## Not covered, and why

- **The `default` label on the no-line-break side.** `case` and `default` go through the same call (`labels.Last()` at line 672, `rg -n "GetCarriedTrailingTrivia" src/Reihitsu.Formatter`). The label kind is not a condition there, and `default` is already covered on the line-break side.
- **The terminal `break` on the no-line-break side.** It is unreachable, as shown above: `endsLine` is `IsLastLineEndedByFollowingToken == false`, and a token on the `break`'s line gets its line break into its own leading trivia first.
- **Final output.** The final outputs are unchanged and byte-identical to `main` (audit 14, check 10). `SpacesBehindATerminalBreakInFrontOfALabelOnItsLineAreNotLeftAtTheEndOfTheLine` covers a same-line case through `AssertRuleResult`. Decision 13 asks for phase-level tests only.
- **A directive in the gap.** A section that carries a directive stays unbraced (`SectionCarriesDirectives`).
- **Other failure classes.** These are unchanged from handover 10.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~EndOfLineWhitespaceOwnerTests"
scripts/test.sh --project architecture
```

Results on this head:
- formatter filter: 49 passed;
- architecture: 282 passed.

## Follow-up candidates

_None._
