Role: auditor
Commit: 55257406bf26c99dd97c501a0e6b0ff394313f56
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Nothing was ignored for that reason.

## Scope

- Head: 55257406bf26c99dd97c501a0e6b0ff394313f56 on `claude/kind-planck-4jp4qb`. The checkout is that SHA and the tree is clean.
- Base: `origin/main` at 4c09463ae5d87cd4332b43b04514415a94ef3d83. It is an ancestor of the head, so main is merged.
- `scripts/lane-check.sh bug-fix --base 4c09463`: confirmed.
- This audit covers the repair delta against 2cd19c3448a155e0faf3f14259f1febfbd5ee1e7, the head that audit 08 checked. The delta is what handovers 09–13 describe:
  - `cleanup.md` FMT-CLEAN-010 gains a carve-out paragraph and a boundary example, and its `Uses` header gains four IDs (decision 11);
  - `BlockWrapTriviaUtilities.GetCarriedTrailingTrivia`'s `endsLine: true` branch now uses `TakeWhile(not EndOfLine)` and then adds the line break (decision 10);
  - two inline comments in `SwitchCaseBraceRewriter` change;
  - the `<remarks>` of `EndOfLineWhitespace.StripBeforeFollowingLineBreak` changes (decision 12);
  - 16 tests and the helper `AssertPhaseOutput` are added in `EndOfLineWhitespaceOwnerTests`.
- The repair did not grow into an unrelated surface. The only change to the spec is the carve-out that decision 11 ordered.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 (a) switch-case brace phase | closed | At its output, the phase now keeps the whitespace behind the last label, the last block statement, and the terminal `break`, with and without a comment. Tests pin this, and I traced it on my own fixtures (see *Assertion adequacy*). A new trace scan over a switch-heavy fixture finds no `SwitchCaseBracePhase` hunk where a line lost its ending whitespace. |
| 1 (b) FMT-STRUCT-031 vs FMT-CLEAN-010 | closed | The carve-out states the boundary by cause, the removed token's own trivia and the whitespace its removal takes from the gap in front of it. That covers members 4–7 of audit 08, member 5 included (whitespace behind `}` in front of a `;` on a later line). The example shows both sides, and `StructuralPhaseKeepsTheSpacesBehindAClosingBraceOnlyWhereItRemovesNoSemicolon` pins it exactly. |
| 2 `EndOfLineWhitespace` remark | closed | The remark now names the same two exceptions as FMT-CLEAN-010. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | medium | `tests/Reihitsu.Formatter.Test/Regression/Cleanup/EndOfLineWhitespaceOwnerTests.cs`, the switch-case phase-level tests | FC-003, FC-017 | – | same requirement | The new branch `TakeWhile(trivia => not EndOfLine)` has two sides. In the first, the trailing list holds its line break, as in `case 1:···⏎`. In the second, it holds none, because the line-break phase put the line break into the next token's leading trivia. Every switch phase-level test exercises only the first side. The second side is reached whenever the input writes the next token on the same line, for example `case 1:··· K(2);` or `K(3);··· break;` in a section that gets braces. Before the repair that side removed the whitespace too (`Take(lastCommentIndex + 1)` dropped `[···]`), and it now keeps it. I confirmed this by trace: the switch phase output has `case 1: ` and `K(2); ` from `case 1: K(1); …` and `K(2); break;`. No test pins it, though. A change that again cuts whitespace when the list has no line break would pass every phase-level test. The only final-output coverage is a single space in `SpacesBehindATerminalBreakInFrontOfALabelOnItsLineAreNotLeftAtTheEndOfTheLine` (`K(3); break;`). | Add phase-level FMT-CLEAN-010 tests at `SwitchCasePhaseName` for that side. (a) The last label with the first statement on its line: `case 1:··· K(2);`, expect `case 1:` + `···`. (b) The last block statement with the terminal `break` on its line: `K(3);··· break;`, expect `K(3);` + `···`. (c) Optionally, a comment on such a line, such as `case 1: /* l */··· K(2);`. |
| 4 | low | `src/Reihitsu.Formatter/Pipeline/SwitchCaseBraces/Rewriter/SwitchCaseBraceRewriter.cs`, `GetBlockStatements` XML summary (line 602–603) | FC-031 | – | PR-introduced | The summary still says "the last statement's line ends behind its comments". The repair changed the inline comment in the same method to "ends behind its trailing trivia as written" because the line now also ends behind the whitespace. The summary describes the previous behavior. | Align the summary with the inline comment. This is comment-only; prove it with `scripts/verify-text-only.sh`. |

#4 alone would be `pass, text cleanup`. #3 is a missing test and is not text-only, so the verdict is `findings`.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| How much trailing trivia the switch phase carries when it ends the line (`GetCarriedTrailingTrivia`, `endsLine: true`) | The trailing trivia list up to its first `EndOfLineTrivia`; everything behind it is dropped | `CleanupPhase.CleanWhitespaceBeforeEndOfLine` (whitespace directly in front of an EOL in the same list) removes the kept `[…, ws, EOL]` | Agree. The output shape `[…, ws, written EOL]` is exactly the shape cleanup's same-list predicate removes. | ok |
| What lies behind the first EOL of a trailing list (dropped by `TakeWhile`, kept by the old `Take(lastComment+1)` when a comment followed) | The rest of the list behind the first EOL | Roslyn ends trailing trivia at the first EOL. The phases in front of the switch phase only append EOLs at the end: the documentation phase's `previousTokenRelocationCounts`, `EndLineInFrontOf`. `ControlFlowBraceTransform` gives an inserted `}` only `[]`/`[EOL]`. `TrailingCommaRemovalUtilities` appends to an element's last token, which is never the `;`, `:`, or `}` the switch phase reads. | Agree. No caller produces a comment behind an EOL in these lists. Fixtures with `/* */`, `/** */`, `//`, `///`, multi-line comments, and tabs on every switch member keep every comment, and the output is byte-identical to `main`'s CLI. | ok |
| `endsLine: false` branch (`ControlFlowBraceTransform`, the terminal `break` whose line the next label ends) | Unchanged | – | – | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Removing whitespace in front of a line break that stays, inside the pipeline (FMT-CLEAN-010) | `CleanupPhase.CleanWhitespaceBeforeEndOfLine` / `StripTrailingWhitespaceAtEndOfLine` → `EndOfLineWhitespace.StripBeforeFollowingLineBreak` (owner); `UsingTrailingTriviaBuilder.StripTrailingLayoutTrivia` (named exception); `DeclarationClosingBraceSemicolonRemovalTransform.BuildRemainingTrivia` (now inside the carve-out, FMT-STRUCT-031). `BlockWrapTriviaUtilities.GetCarriedTrailingTrivia` no longer removes anything. | ok |
| The same removal outside the pipeline | `TargetWriteBackUtilities` lines 133, 183, 233 (named exception) | ok |
| Out of class | Unchanged from audit 08: joins (`LineBreakTriviaUtilities`:227, `TernaryLineBreakRewriter`:156/194, `EmptyTypeDeclarationSemicolonTransform`:65); whitespace that starts a line (`ChainLineBreakRewriter`:200, `ArrayInitializerBraceLineBreakRewriter`:118, `ExpressionBodyToBlockConverter`:140); comment text (`DocCommentElementNormalizer`) | ok |

The commands were `rg -n "RemoveTrailingWhitespace|StripBeforeFollowingLineBreak|CleanWhitespaceBeforeEndOfLine|StripTrailing|TrimEnd\(" src/Reihitsu.Formatter` and `rg -n GetCarriedTrailingTrivia src`, plus the phase-by-phase trace scan (`/tmp/aud-tools/eolscan2.py` over `/tmp/aud14/a.trace`). `SwitchCaseBraceRewriter` and `BlockWrapTriviaUtilities` have no consumer outside `FormattingPipeline`, so no code-fix or node-level path runs the switch phase without `CleanupPhase` behind it.

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SwitchCasePhaseKeeps…` (9 that failed before the repair: last label, label with comment, `default`, last statement, statement with comment, only statement, `return`, terminal `break`, `break` with comment) | The switch phase keeps the exact whitespace in front of the line break it writes | The line has different ending whitespace under LF or CRLF | `AssertPhaseLineEndsWith`: first line whose trimmed text ends with the code text, exact whitespace | adequate for the side where the list holds its EOL. That the phase braced the section is shown by the 9 pre-repair failures (10). The side without an EOL is untested (#3). |
| `SwitchCasePhaseKeepsTheSpacesBehindATerminalBreakWhoseLineTheNextLabelEnds`, `…AnEarlierLabelAndTheFirstStatement` | Members the repair does not move keep their whitespace (`endsLine: false`; not rebuilt) | Whitespace lost | same | adequate (boundary) |
| `SwitchCasePhaseAddsNoWhitespaceBehindALabelStatementOrBreakWrittenWithoutIt` | The other side: no whitespace invented | Any whitespace at those line ends | same | adequate (FC-003, whitespace axis) |
| `SpacesBehindTheMembersOfABracedSwitchSectionAreNotLeftAtTheEndOfALine`, `SpacesBehindATerminalBreakInFrontOfALabelOnItsLineAreNotLeftAtTheEndOfTheLine` | The final output is exact | Any byte | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | adequate |
| `StructuralPhaseKeepsTheSpacesBehindAClosingBraceOnlyWhereItRemovesNoSemicolon` | The structural phase's whole output for the boundary example | Any byte | `AssertPhaseOutput` (new; exact, LF and CRLF, `AssertUsesLineEnding`) | adequate |
| `FinalOutputOfTheBoundaryExampleHoldsNoWhitespaceBehindAClosingBrace` | The final output is exact | Any byte | `AssertRuleResult` | adequate |

Check 10, visible output: every new final-output expected value is the unchanged output of `main`. FMT-CLEAN-001, FMT-SWITCH, and FMT-BLANK demand it, and handover 10 reports these tests green before the production change. I also confirmed it directly: fixtures `/tmp/aud14/fx` and `/tmp/aud14/fy` (LF and CRLF) formatted by `main`'s CLI (worktree at 4c09463) and by the head's CLI are byte-identical, and a second pass changes 0 of 2 files. Only internal phase outputs changed (decision 3). Nothing is undecided.

## Failure classes dismissed

- FC-001, FC-002: the changed guard is `TakeWhile(not EOL)`. Its span is analyzed under *Guard scope*, and no qualifier was dropped.
- FC-004, FC-019, FC-020, FC-021, and the *Both sides of a removed token* and *Trivia in a gap* matrices:
  - No token is removed. The only gaps rebuilt are the label's, the last statement's, and the `break`'s trailing trivia.
  - A directive in these gaps refuses the bracing (`SectionCarriesDirectives`).
  - The fixtures put `/* */`, `/** */`, `//`, `///`, a two-line `/* */`, and a tab-indented comment on each member, both on its own line and on one line with the next token. All comments survive, and the output matches `main`.
- FC-005: no comment guard was added.
- FC-006, FC-022–FC-027, FC-029, FC-036: no token, identifier, or literal changes. Only whitespace in front of a line break survives one phase longer.
- FC-026 and *Picking the last element*: the last label and statement are taken by node identity (`labels.Last()`, `stmt.GetLastToken()`), not by text. Tests cover one statement, two or more, and two labels.
- FC-007–FC-009, FC-013, FC-014, FC-018, FC-030, FC-043: no analyzer or code fix changed. The analyzer suite passed after the production commit (11).
- FC-010, FC-012: a second pass changes nothing (my fixtures, and `AssertRuleResult`). `BlankLinePhase`, `HorizontalSpacingPhase`, and `IndentationPhase` do not react to whitespace in front of an EOL, as FMT-BREAK-029's `Why:` states and as the formatter suite (8628 passed, 11) and the identical outputs show.
- FC-011: no loop.
- FC-015, FC-016: see *Policy ownership*. The class enumeration of audit 08 #1 is closed, and its unnamed sibling, a trailing list without an EOL, holds by trace (#3 covers its missing test).
- FC-028: only `FormattingPipeline` runs the switch phase, and `CleanupPhase` always follows it. The switch statement's `}`, not a kept-whitespace token, is the last token of any target that holds the switch.
- FC-031: #4. The other changed summary, `GetCarriedTrailingTrivia`, and both inline comments describe the new code.
- FC-032: the suite results in 11 were taken after b31d9f5.
- FC-033–FC-035: the phase-level tests run the production pipeline through `ObservedPipeline` under LF and CRLF. Their expected values come from FMT-CLEAN-010's text, and 9 of them failed before the fix.
- FC-037: `SwitchCaseBraceRewriter` and `EndOfLineWhitespace` carry comment-only edits in a commit that also changes behavior, so no text-only claim rests on them.
- FC-038–FC-042: no unsupported shape is declared or checked.
- FC-044: the guard models no computed result.

## Architecture findings

_None._ The repair removed the second owner that audit 08 found, and the carve-out makes FMT-CLEAN-010 and FMT-STRUCT-021/026/028/031 one consistent statement. #3 is a missing test for a member that holds, not a failing member, so it does not repeat #1's class.

## Hints

- `RemoveBraces` (switch phase) drops a brace together with its trailing trivia, and FMT-CLEAN-010's carve-out covers only the structural phase. Handover 10 reports it unreachable for a braced block with whitespace in the pipeline, because the line-break phase makes the section multi-line first. I did not re-trace this, since the repair did not touch it.

## Follow-up candidates

_None._
