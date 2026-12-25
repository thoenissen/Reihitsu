Role: auditor
Commit: c3766aea7b9348c41fa5d85845d3bc4c8c1cade4
Verdict: pass

No new finding. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope
Repair round 1: the delta against `7ac4d4dfacbe22a8b3d4676a9d1c42f6a85d6b99`, up to head `c3766aea7b9348c41fa5d85845d3bc4c8c1cade4`. Base `0aabc44b78e88d7ecf2ffe66cc9b58f5d5e6fbfe`, which `git ls-remote origin refs/heads/main` still gives and which is the merge base. The working tree was clean, and the delta is what 11 to 15 describe: one production method, one spec sentence with one example, one sentence and one case in the change doc, two test classes changed, and one test added to the cost test class. The scope did not grow: the changed spec text records the output of `main` (compared by 15-spec-checker.md, not repeated here). `scripts/lane-check.sh behavior-change`: confirmed.

Previous findings:

| # | Status | Evidence |
|---|---|---|
| 1 | closed | The phase is linear in every member the finding listed (measurements below), and the new cost test fails on the old code (ratio 55.3, bound 7, 12-test-implementer.md) and passes on the new. |

The two hints of 10-auditor.md are done as well: FMT-BLANK-026 names the blank line of FMT-BLANK-011, and no test name says "DirectiveRun" any more.

The Release builds of both commits were loaded into one throwaway program outside the repository, which ran them on the same inputs:

| Check | Inputs | Result |
|---|---|---|
| The blank-line phase alone, 7ac4d4d against head: text, trivia kinds, and trivia spans. All four gaps; every sequence of up to 3 of 17 lines (restoring and switching directives, `//`, `///`, `/* */`, `#if`, `#endif`, whole disabled group, region directives, blank line, a glued comment, indentation) and 60,000 random ones of 4 to 13; LF and CRLF; also with the first line of the gap on the line of the code in front | 85,064 | no difference; 67,466 inputs changed by the phase; on the inputs without a syntax error, a second pass changes nothing |
| `FormatSyntaxTree`, 7ac4d4d against head, on the inputs of that set without a syntax error | 27,241 | no difference; a second pass changes nothing |

Time of the phase alone, shortest of three runs, idle machine, Release:

| Repetitions of | 2,000: 7ac4d4d / head | 4,000: 7ac4d4d / head | 16,000: head | 64,000: head |
|---|---|---|---|---|
| restoring, switching directive; between members | 644 / 43 ms | 2,941 / 15 ms | 81 ms | 323 ms |
| the same behind the using block | 671 / 15 ms | 2,482 / 15 ms | 66 ms | 315 ms |
| the same behind the namespace head | 569 / 16 ms | 2,452 / 13 ms | 63 ms | 368 ms |
| the same in front of a switch section | 601 / 13 ms | 2,623 / 22 ms | 62 ms | 345 ms |
| switching directive, whole group | 2,726 / 11 ms | 11,222 / 20 ms | not run | not run |
| restoring directive, comment | 817 / 5 ms | 2,885 / 14 ms | not run | not run |
| whole groups | 846 / 6 ms | 3,300 / 14 ms | not run | not run |

The last three shapes were quadratic on `main` too and are linear in this phase now.

## Findings
_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The range check of `InsertBlankLinesAtSeparationPoints` | the line indexes from `FindLinesMissingBlankLine` | the bounds of its three callers, unchanged | same condition as before; the lines come in source order with rising start indexes, which the forward copy needs | ok |
| Nothing is missing: `newTrivia.Count == 0` instead of `isChanged` | the new list before the rest is copied | – | an insertion always adds at least the line break, also at index 0 | ok |

The other guards are byte-identical to the first audit.

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Inserting the blank lines at the separation points | `BlankLineEditor.InsertBlankLinesAtSeparationPoints`, called only by the three `Ensure…` methods of the same class | one owner |
| The blank line above a comment directly behind the last using directive | FMT-BLANK-011; FMT-BLANK-026 and the change doc point to it | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `BlankLinePhaseDirectiveGapCostTests.ManyAlternatingDirectivesAreSeparatedAtLinearCost` | inserting is linear in the gap | one list copy per inserted blank line: ratio 55 to 73 against the bound 7; linear: 0.2 to 0.6, also under load | `AssertLinearCost`: exact output of the large file and the ratio of the shortest of three measurements | as strong as the guarantee; the three other gaps use the same method |
| `BlankLinePhaseDirectiveGapCostTests.ManyDirectivesBelowOneCommentArePlacedAtLinearCost` | reading the gap is linear | a search back per line | the same; size, input, and bound unchanged | not weaker than before |
| `HeaderGapDirectiveBlankLineTests.CommentDirectlyBehindUsingBlockGetsBlankLineAboveItInFrontOfWholeGroup` | the spec example | the blank line above the comment missing, or one next to the group | `AssertRuleResult`: exact text, LF and CRLF, second pass | as strong as the guarantee |
| The three renamed tests of `MemberGapDirectiveBlankLineTests` | unchanged | – | – | names fit their inputs |

Visible output (check 10): the only new expected value is demanded by FMT-BLANK-011, which the run does not change, and by FMT-BLANK-024 for the blank line behind `namespace N;`. No rule page changes.

## Failure classes dismissed
- FC-046 — reaches the change and holds, measured above in every gap. FC-017 — see *Assertion adequacy*.
- FC-004, FC-005, FC-010, FC-012, FC-019, FC-020, FC-021 and the matrix *Trivia in a gap* — reach the edit and hold: same output as 7ac4d4d on both sets, and a second pass changes nothing.
- FC-001, FC-002, FC-003, FC-015, FC-016 — no guard changes its span; see the two tables above. FC-011 — no loop until stable.
- FC-031 — the method's summary and its new comment describe the new code; the comment about the backward order is gone. The summaries of the cost test class describe both tests.
- FC-032 — the output is the same; the validator's full run follows. FC-033, FC-034, FC-035 — the new expected value comes from the spec example.
- FC-006 to FC-009, FC-013, FC-014, FC-018, FC-022 to FC-030, FC-036, FC-044, FC-045 — the repair changes no token, name, type, fix, rule, or entry point, and models nothing computed elsewhere.
- FC-037 to FC-043 — no text-only claim, and no shape is declared unsupported (FC-040 is retired).

## Architecture findings
_None._

## Hints
- The new sentence of FMT-BLANK-026 says the blank line above that comment "is not one of these". Without a group below the comment, the place is a separation point by the definition above, so both requirements ask for the same blank line. The output is the same either way.

## Follow-up candidates
_None._
