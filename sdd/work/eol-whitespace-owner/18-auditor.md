Role: auditor
Commit: 723f6c791b45c3ec373739481c78df8f5aae521e
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Nothing was ignored for that reason.

## Scope

- Head: 723f6c791b45c3ec373739481c78df8f5aae521e on `claude/kind-planck-4jp4qb`. The checkout is that SHA and the tree is clean.
- Base: `origin/main` at 4c09463ae5d87cd4332b43b04514415a94ef3d83, confirmed by fetch. It is an ancestor of the head, so main is merged.
- `scripts/lane-check.sh bug-fix --base 4c09463…`: confirmed.
- This audit covers the repair delta against 55257406bf26c99dd97c501a0e6b0ff394313f56, the head that audit 14 checked. The delta is what handovers 15–17 describe:
  - six phase-level tests added to `tests/Reihitsu.Formatter.Test/Regression/Cleanup/EndOfLineWhitespaceOwnerTests.cs` (decision 13);
  - the XML summary of `SwitchCaseBraceRewriter.GetBlockStatements` changed (decision 14);
  - handovers and `00-lead.md`.
- `scripts/verify-text-only.sh --base 55257406 --head 723f6c7` classifies `SwitchCaseBraceRewriter.cs` as text-only: 2911 tokens identical, changed trivia is documentation only. The only file carrying compiled behavior is the test file. No production behavior changed in this round.
- The repair did not grow into an unrelated surface, and it did not change the spec. All evidence from audit 14 that concerns production code is reused unchanged.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 (a), 1 (b), 2 | closed | Closed in audit 14. The production code and spec they concern are byte-identical since then. |
| 3 missing phase-level tests for the side with no line break | closed | Five new tests reach that side: the last label, the label with a comment, the last statement, the statement with a comment, and a `return` that ends the block. The sixth test, `break;···}`, pins the `endsLine: false` boundary. I checked this independently in a separate worktree at the head. I applied a mutant to `GetCarriedTrailingTrivia` that strips the ending whitespace only when the list holds no `EndOfLineTrivia`, which is the regression #3 described. Exactly those five tests failed and the other 44 passed. Without the mutant, all 49 pass. |
| 4 stale `GetBlockStatements` summary | closed | The summary now says "the last statement's line ends behind its trailing trivia as written". That matches the inline comment and the `endsLine: true` branch, which keeps the list up to its first line break and then writes the line break. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| _None._ | | | | | | | |

## Guard scope

_N/A — the repair changes no predicate, guard, or exemption. `BlockWrapTriviaUtilities.GetCarriedTrailingTrivia` is unchanged since audit 14, whose guard-scope table still holds._

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Removing whitespace in front of a line break that stays, inside the pipeline (FMT-CLEAN-010) | Unchanged from audit 14. No production code changed in this round, as `verify-text-only.sh` shows. | ok |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SwitchCasePhaseKeepsTheSpacesBehindTheLastLabelWhenTheFirstStatementStandsOnItsLine` (`case 1:···K(2);`) | The switch phase keeps the whitespace behind the last label when its trailing list holds no line break | The `case 1:` line ends with other whitespace under LF or CRLF | `AssertPhaseLineEndsWith`: exact ending whitespace, both line endings, `AssertUsesLineEnding` | adequate; fails under the mutant |
| `…ACommentBehindTheLastLabelWhenTheFirstStatementStandsOnItsLine` (`case 1: /* l */···K(2);`) | The same, with a comment kept in front of the whitespace | same | same | adequate; fails under the mutant |
| `…TheLastStatementWhenTheTerminalBreakStandsOnItsLine` (`K(3);···break;`) | The last block statement keeps its whitespace when its list holds no line break | same | same | adequate; fails under the mutant |
| `…ACommentBehindTheLastStatementWhenTheTerminalBreakStandsOnItsLine` (`K(3); /* n */···break;`) | The same, with a comment | same | same | adequate; fails under the mutant |
| `…AReturnThatEndsTheBlockWhenTheNextLabelStandsOnItsLine` (`return;···case 2:`) | A last statement with no `break`, ended by the next label, keeps its whitespace | same | same. The lookup matches the first `return;`, which is section 1's, the one under test (FC-026). | adequate; fails under the mutant |
| `…TheTerminalBreakWhenTheCloseBraceOfTheSwitchStandsOnItsLine` (`break;···}`) | The `endsLine: false` boundary for a `break` that the switch's `}` ends keeps its whitespace | same | same | adequate as a boundary pin. It passes with and without the mutant because the line-break phase puts `}` on its own line through its leading trivia, which handover 15 states and the mutant run confirms (FC-003, other side). |

The new tests cover both sides of the `endsLine: true` branch, with and without a comment, for all three callers. Handover 15 shows the terminal `break` unreachable on the side with no line break, and I agree. `default` goes through the same `labels.Last()` call as `case`, so the label kind is not a condition there.

Check 10, visible output: the new tests assert only internal phase outputs (decision 3). No final-output expected value was added or changed in this round. Nothing is undecided.

## Failure classes dismissed

- FC-001–FC-016, FC-018–FC-030, FC-036, FC-038–FC-044, and every matrix: no compiled production code changed in this round, so none of these classes can reach the repair. Audit 14's dismissals still hold for the unchanged production delta.
- FC-017, FC-033–FC-035: checked under *Assertion adequacy*.
  - The helper asserts the exact whitespace under LF and CRLF through the production pipeline (`ObservedPipeline`).
  - Expected values come from FMT-CLEAN-010's text, not from a patched copy.
  - The mutant shows that the tests discriminate.
- FC-031: the one changed summary now describes the code (#4 closed). The new test summaries describe their inputs and assertions accurately, including the `}` case.
- FC-032: I ran the focused tests myself on the head.
- FC-037: the text-only claim for `SwitchCaseBraceRewriter.cs` rests on `scripts/verify-text-only.sh`, which the cleaner ran and I ran again over the whole round.

## Architecture findings

_None._

## Hints

_None._ Audit 14's hint on `RemoveBraces` was decided by decision 15. This round did not touch it.

## Follow-up candidates

_None._
