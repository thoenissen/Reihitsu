Role: test implementer
Commit: ec2ae24
Verdict: tests written

Repair round 1, decision 10, plus the FMT-CLEAN-010 boundary example that spec author 09 added. The prompt carried no intended fix, suspected cause, or hoped-for verdict, so nothing was ignored for that reason.

The new tests are in `tests/Reihitsu.Formatter.Test/Regression/Cleanup/EndOfLineWhitespaceOwnerTests.cs`. The class summary now names the switch-case brace phase. Phase-level tests read `SwitchCaseBracePhase` (or `StructuralTransformPhase`) through `ObservedPipeline` under LF and CRLF. A new helper, `AssertPhaseOutput`, compares a whole phase output exactly under LF and CRLF. Final-output tests use `AssertRuleResult`, which covers LF, CRLF, a second pass, and each phase alone.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SwitchCasePhaseKeepsTheSpacesBehindTheLastLabelOfASectionItBraces` (`case 1:···`) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | fail: no whitespace behind `case 1:` |
| `SwitchCasePhaseKeepsTheSpacesBehindACommentBehindTheLastLabelOfASectionItBraces` (`case 1: /* note */···`) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | fail |
| `SwitchCasePhaseKeepsTheSpacesBehindTheDefaultLabelOfASectionItBraces` (`default:···`) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | fail |
| `SwitchCasePhaseKeepsTheSpacesBehindTheLastStatementOfTheBlockItWrites` (`K(3);···`) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | fail |
| `SwitchCasePhaseKeepsTheSpacesBehindACommentBehindTheLastStatementOfTheBlockItWrites` (`K(3); /* n */···`) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | fail |
| `SwitchCasePhaseKeepsTheSpacesBehindTheOnlyStatementOfTheBlockItWrites` (first and last statement at once, braced because another section is multi-line) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | fail |
| `SwitchCasePhaseKeepsTheSpacesBehindAReturnThatEndsTheBlockItWrites` (no terminal `break`) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | fail |
| `SwitchCasePhaseKeepsTheSpacesBehindTheTerminalBreakOfASectionItBraces` (`break;···`) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | fail |
| `SwitchCasePhaseKeepsTheSpacesBehindACommentBehindTheTerminalBreakOfASectionItBraces` (`break; /* b */···`) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | fail |
| `SwitchCasePhaseKeepsTheSpacesBehindATerminalBreakWhoseLineTheNextLabelEnds` (`break;···case 2:`, the `endsLine: false` side) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | pass |
| `SwitchCasePhaseKeepsTheSpacesBehindAnEarlierLabelAndTheFirstStatement` (members the phase does not rebuild) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | pass |
| `SwitchCasePhaseAddsNoWhitespaceBehindALabelStatementOrBreakWrittenWithoutIt` (other side: no whitespace) | FMT-CLEAN-010 | `AssertPhaseLineEndsWith` | pass |
| `SpacesBehindTheMembersOfABracedSwitchSectionAreNotLeftAtTheEndOfALine` (every member above in one switch) | FMT-CLEAN-001 | `AssertRuleResult` | pass |
| `SpacesBehindATerminalBreakInFrontOfALabelOnItsLineAreNotLeftAtTheEndOfTheLine` | FMT-CLEAN-001 | `AssertRuleResult` | pass |
| `StructuralPhaseKeepsTheSpacesBehindAClosingBraceOnlyWhereItRemovesNoSemicolon` (boundary example: `}` behind `D`, `}···` behind `E`) | FMT-CLEAN-010 | `AssertPhaseOutput` | pass |
| `FinalOutputOfTheBoundaryExampleHoldsNoWhitespaceBehindAClosingBrace` | FMT-CLEAN-010 | `AssertRuleResult` | pass |

Expected values:
- Phase-level values come from FMT-CLEAN-010: the input's whitespace stays in front of the line break the phase writes or keeps.
- Final-output values are the unchanged current output (decision 3), which FMT-CLEAN-001 and the switch-case brace requirements demand.

Each of the 9 failing tests fails only on its ending whitespace: expected `"   "`, actual `""`, under LF first.

Existing tests that encode the removal: none. I checked with a throwaway worktree in `/tmp`, deleted afterwards and used only to list affected tests. In it, `GetCarriedTrailingTrivia`'s `endsLine: true` branch kept every trivia up to the line break. The results there:
- formatter suite: 8628/8628 passed, including all the new tests;
- analyzer suite: 13870/13870 passed;
- CLI suite: 482 passed, 1 skipped.

So no phase-level expected value had to change (decision 3 was not needed), and no final, entry-point, or code-fix output moves.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Auditor 08 members 1 to 3 (last label, last statement, terminal `break`, each with and without a trailing comment) | LF, CRLF | `SwitchCaseBracePhase` output (`ObservedPipeline`) | reproduced | observed `case 1:` / `K(3);` / `break;` with no whitespace; expected `···` kept |
| Siblings: `default:`, a single-statement block, `return;` ending the block | LF, CRLF | phase output | reproduced | same difference |
| The same shapes, final output | LF, CRLF, second pass | whole document | as specified | no whitespace at a line end |

## Not covered, and why

1. **Class enumeration.** These are the switch-case brace phase's trailing-trivia rebuilds (`rg -n "GetCarriedTrailingTrivia" src/Reihitsu.Formatter` lists them):
   - the last label (line 672), covered for `case`, `default`, and a label with a comment;
   - the last block statement (line 629), covered for the last of several, the only one, a `return`, and one with a comment;
   - the terminal `break` (line 718), covered with and without a comment, and on the `endsLine: false` side.

   The open and close braces get fresh trivia. The first statement's and the `break`'s leading trivia (`GetCarriedLeadingTrivia`) hold whitespace that starts a line, which FMT-CLEAN-010 excludes. `ControlFlowBraceTransform` uses `endsLine: false`, and the auditor confirmed it keeps the whitespace.
2. **`RemoveBraces`.** It drops the braces with their own trivia and rebuilds no trivia of a kept token. In the pipeline it appears unreachable for a braced block with whitespace: the line-break phase first puts a block's statements on their own lines, which makes the section multi-line (fixture `{ K(2); }···` traced). It is not a member of the class. FMT-CLEAN-010's carve-out names only the structural phase for whitespace removed together with a token, but since `RemoveBraces` removes nothing in front of a kept line break, I see no conflict.
3. **A comment or directive in the gap.** A directive-bearing section stays unbraced (`SectionCarriesDirectives`). Comments are covered (`/* note */`, `/* n */`, `/* b */`). A `//` comment's trailing whitespace is part of the comment text, which FMT-CLEAN-010 excludes.
4. **Code-fix and node-level surfaces.** Every entry point runs the same `FormattingPipeline.Execute`, which ends in `CleanupPhase` (`rg -n "FormattingPipeline\.Execute" src/Reihitsu.Formatter/ReihitsuFormatter.cs`, as in 03). The worktree run showed the analyzer and CLI suites unchanged.
5. **Failure classes.** Matrices for elements picked by position do not apply: the last label and last statement are picked by position, but the fixtures hold two or more labels and statements, plus the one-element cell (single statement). FC-004, FC-019 to FC-021 do not apply because no join is made and no comment is moved. FC-007 to FC-009, FC-013, FC-014, FC-018, and FC-030 do not apply because no analyzer or code fix changes. FC-038 to FC-043 do not apply because no unsupported shape is involved. The rest is as in 03.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~EndOfLineWhitespaceOwnerTests"
scripts/test.sh --project architecture
```

Results on this head:
- formatter filter: 43 tests, 9 fail (the switch-case phase-level tests listed as failing), 34 pass;
- architecture: 282 passed.

## Follow-up candidates

_None._
