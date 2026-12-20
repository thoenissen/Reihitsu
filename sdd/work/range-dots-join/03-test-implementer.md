Role: test implementer
Commit: a07da82
Verdict: reproduced

My prompt gave no intended fix, suspected cause, or hoped-for verdict. The coordinator corrected the head from 69a4a0b to a07da82; the tree was already at a07da82. Expected values come from FMT-BREAK-031, FMT-SPACE-040 (its examples), and RH3002-008 as `02-spec-author.md` clarified them, and from `01-skeptic.md` items 1–5. The comment and directive cells keep today's output; that output was observed with `scripts/format.sh` on the unchanged code, and it is not specified by the changed requirements.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Reihitsu.Core.Test.TokenSeparationUtilitiesTests.WouldMergeReturnsTrueForTwoRangeOperators` (new class) | FMT-BREAK-031, RH3002-008 | direct call, `("..", "..")` | **fails** (returns false) |
| `…TokenSeparationUtilitiesTests.WouldMergeReturnsTrueForTheOperatorTokensOfARangeInsideARange` (token overload, from `1 .. ..2`) | FMT-BREAK-031 | direct call | **fails** |
| `…TokenSeparationUtilitiesTests.WouldMergeReturnsTrueForRangeOperatorInFrontOfRealLiteralWithoutIntegerPart` (`..` + `.5`) | FMT-BREAK-031, RH3002-008; FC-003 | direct call | passes |
| `…TokenSeparationUtilitiesTests.WouldMergeReturnsFalseForRangeOperatorInFrontOfTokenWithoutDot` (`5`, `x`, `^`) | FMT-BREAK-031, RH3002-008; FC-003 | direct call | passes |
| `Reihitsu.Formatter.Test.Unit.LineBreaks.LineBreakTriviaUtilitiesTests.JoinGapsWritesSpaceBetweenTwoRangeOperators` (LF, CRLF) — `a[1 ..⏎    ..2]` → `a[1 .. ..2]`, the phase-alone example | FMT-BREAK-031 | `JoinGaps` | **fails** (`a[1 ....2]`) |
| `…LineBreakTriviaUtilitiesTests.JoinGapsWritesSpaceBetweenRangeOperatorAndRealLiteralWithoutIntegerPart` → `a[1 .. .5]` | FMT-BREAK-031; FC-003 | `JoinGaps` | passes |
| `…LineBreakTriviaUtilitiesTests.JoinGapsWritesNoSpaceBetweenRangeOperatorAndIntegerLiteral` → `a[1 ..2]` | FMT-BREAK-031; FC-003 | `JoinGaps` | passes |
| `Reihitsu.Formatter.Test.Regression.LineBreaks.RangeOperatorJoinTests.WrapBetweenTwoRangeOperatorsIsJoinedWithASpace` — the issue's exact input → `a[1.. ..2]`, `a[.. ..]` | FMT-BREAK-031; FC-034, FC-017 | `AssertRuleResult` (LF+CRLF, second pass, per-phase stability and FMT-PIPE-021 parse check) | **fails** |
| `…RangeOperatorJoinTests.WrapBetweenTwoRangeOperatorsIsJoinedWithASpaceInEachParent` — `a[1 ..⏎..]` → `a[1.. ..]`, `a?[1 ..⏎..2]` → `a?[1.. ..2]`, `N(1 ..⏎..2)` → `N(1.. ..2)` | FMT-BREAK-031; FC-027 | `AssertRuleResult` | **fails** (all 3 rows) |
| `…RangeOperatorJoinTests.WrapBetweenRangeOperatorAndRealLiteralWithoutIntegerPartIsJoinedWithASpace` → `a[1.. .5]` | FMT-BREAK-031; FC-003 | `AssertRuleResult` | passes |
| `…RangeOperatorJoinTests.BlockCommentBetweenTwoRangeOperatorsKeepsTheLineBreak` | FC-019, FC-004 | `AssertRuleResult` | passes (characterization) |
| `…RangeOperatorJoinTests.EndOfLineCommentBetweenTwoRangeOperatorsKeepsTheLineBreak` | FC-021 | `AssertRuleResult` | passes (characterization) |
| `…RangeOperatorJoinTests.DirectiveBetweenTwoRangeOperatorsKeepsTheLineBreaks` (`#if DEBUG`/`#endif`) | FC-019, FC-020 | `AssertRuleResult` | passes (characterization) |
| `Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesSpreadOfRangeTests.FixSeparatesTheRangeFromTheSpreadOperator` (LF, CRLF) — `[..(..5)]` → `[.. ..5]` (new class, `BatchCodeFixTestsBase`) | RH3002-008; FC-016 | `VerifyCodeFixWithEndOfLine` | **fails** (`[....5]`) |
| `…SpreadOfRangeTests.FixSeparatesTheRangeFromTheSpreadOperatorInEachPosition` — `[1, ..(..5)]`, `return [..(..5)];`, `[..(..)]`, each LF and CRLF | RH3002-008; FC-027 | `VerifyCodeFixWithEndOfLine` | **fails** (all 6 rows) |
| `…SpreadOfRangeTests.FixSeparatesARealLiteralWithoutIntegerPartFromTheSpreadOperator` — `[..(.5)]` → `[.. .5]` | RH3002-008; FC-003 | `Verify` | passes |
| `…SpreadOfRangeTests.FixKeepsTheGapInFrontOfTheParenthesesOfASpreadRange` — `[.. (..5)]` → `[.. ..5]`, `[../* c */(..5)]` → `[../* c */..5]` | RH3002-008; FC-003, FC-019 | `Verify` | passes |
| `…SpreadOfRangeTests.FixKeepsADirectiveInFrontOfTheParenthesesOfASpreadRange` (LF, CRLF) | RH3002-008; FC-020 | `VerifyCodeFixWithEndOfLine` | passes |
| `…SpreadOfRangeTests.FixAllCorrectsEveryDiagnostic` (inherited; scenario `[..(..5), 1, ..(..3)]` → `[.. ..5, 1, .. ..3]`, 2 diagnostics) | FC-007, FC-008 | `BatchCodeFixTestsBase` | **fails** (`[....5, 1, ....3]`) |

Every failing test was watched fail on the issue's own difference:
- the predicate returns false;
- the joined text is `a[1 ....2]`;
- the pipeline reports `The output of LineBreakPhase does not parse back to its tree (FMT-PIPE-021) … CS8635`;
- the RH3002 diff reads `+ int[] a = [....5];`.

None of them failed on a compile error or on unrelated layout. The RH3002 fixtures compile before the fix: the verifier compared text only.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Issue input `a[1 ..⏎..2]`, `a[..⏎..]` | LF, CRLF | formatter, full pipeline | reproduced | `a[1....2]` / `a[....]` vs `a[1.. ..2]` / `a[.. ..]` |
| `a[1 ..⏎..]`, `a?[1 ..⏎..2]`, `N(1 ..⏎..2)` | LF, CRLF | formatter | reproduced | `....` vs `.. ..` |
| `..` + `..` join | LF, CRLF | `LineBreakTriviaUtilities.JoinGaps` | reproduced | `a[1 ....2]` vs `a[1 .. ..2]` |
| `..` + `..` | — | `TokenSeparationUtilities.WouldMergeIntoOneToken` | reproduced | false vs true |
| `[..(..5)]`, `[1, ..(..5)]`, `return [..(..5)];`, `[..(..)]` | LF, CRLF | RH3002 code fix | reproduced | `[....5]` vs `[.. ..5]` |
| Two such pairs in one document | LF | RH3002 Fix All | reproduced | `[....5, 1, ....3]` vs `[.. ..5, 1, .. ..3]` |
| `..` + `.5` (join, fix, predicate) | LF, CRLF | all three | holds | — |
| Comment or directive in the gap | LF, CRLF | formatter, RH3002 fix | holds | the break or trivia is kept; the predicate is not consulted |

## Not covered, and why

- **Existing tests whose asserted output changes:** none. `rg '\.\.\.\.' tests --glob '*.cs'` finds only the two doc comments of my own new tests. `RangeOperatorSpacingTests` (40 tests, one-line forms, FMT-SPACE-040) runs green on this head and already pins `a[1 .. ..2]` → `a[1.. ..2]` on one line. So the spacing phase's half of the expected value is pinned, and I wrote no one-line test.
- **RH3002 no-space boundary** `[..(xs)]` → `[..xs]`: already pinned by `RH3002StatementMustNotUseUnnecessaryParenthesesDelimitedPositionTests.FixSeparatesTheContentFromKeywordsWrittenDirectlyAroundTheParenthesesInTheRemainingPositions`.
- **RH3002 right side** (replacement's last token + next token): `01-skeptic.md` cell 11 found no reported input there (`a[(1..)..2]` gives no diagnostic). No test.
- **`ExpressionBodyToBlockConverter`:** not reached, because its left token is always `return` (`rg WouldMergeIntoOneToken src`, line 100 of the converter). No test.
- **Skeptic cells 4, 7, 8, 12:** no join, or no RH3002 diagnostic, so the predicate is not consulted. Cells 4/7/8 are layout that the run does not change. No tests.
- **`/** */` comment in the gap:** the separator is consulted only when the gap has no trivia (`CollapseTokenToSameLine` refuses any comment; `CreateReplacement` requires empty trivia on both sides). The block-comment and end-of-line-comment tests already cover that branch. A doc-style comment reaches the same refusal.
- **Comment on the next line** `a[1 ..⏎/* c */ ..2]`: observed to keep the break (`a[1..⏎                  /* c */ ..2]`). I did not add a test, because it reaches the same refusal as the block-comment test.
- **FC-046 cost:** the change sits in a predicate over two token texts. No walk over nodes changes.
- **Naming (FC-018), FC-022–026, FC-029, FC-036, FC-045, unsupported shapes (FC-038–043):** none of them can reach a two-token separator decision.
- **FC-013 analyzer/formatter parity:** no layout rule reports this gap.
- **FC-028 node-level entry points:** the join is the same `LineBreakPhase` code at every entry point. Not added.
- **FC-031:** the XML summary of `TokenSeparationUtilities.WouldMergeIntoOneToken(string, string)` is production text, so it is the implementer's and the auditor's concern.
- **FC-032:** the RH3002 tests rely on the analyzer reporting `(..5)` before and after the change. The diagnostic markup in each test asserts this.

## Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/range-dots-join/timing.log scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.TokenSeparationUtilitiesTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/range-dots-join/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.RangeOperatorJoinTests|FullyQualifiedName~Reihitsu.Formatter.Test.Unit.LineBreaks.LineBreakTriviaUtilitiesTests|FullyQualifiedName~Reihitsu.Formatter.Test.Regression.Spacing.RangeOperatorSpacingTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/range-dots-join/timing.log scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesSpreadOfRangeTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/range-dots-join/timing.log scripts/test.sh --project architecture
```

Results on a07da82:
- core: 2 failed, 4 passed;
- formatter: 6 failed, 25 passed (the two new classes), and RangeOperatorSpacingTests 40 passed;
- analyzer: 9 failed, 6 passed;
- architecture: 331 passed.

## Follow-up candidates

_None_ beyond those in `01-skeptic.md`.

## Amendment — wording correction after the implementer

Commit: ad45dc7

The lead asked for this correction after `04-implementer.md` and the amendment in `02-spec-author.md`: CS8635 for `....` comes from the parser, which composes touching dots across the gap, and not from the lexer. I changed only the wording of my new tests:
- **Doc comments:** the `TokenSeparationUtilitiesTests` method summary, the `JoinGapsWritesSpaceBetweenTwoRangeOperators` summary, the `RangeOperatorJoinTests` class summary, and the `RH3002…SpreadOfRangeTests` class summary.
- **Assertion messages:** two messages in `TokenSeparationUtilitiesTests`. They now say "do not parse back as the same two tokens" and "parse back as the same two tokens".

Asserted values, inputs, and requirement tags are unchanged. `scripts/verify-text-only.sh --base HEAD --head worktree`:
- three files are text-only (documentation trivia);
- `TokenSeparationUtilitiesTests.cs` differs only in those two message string literals.

The test names, requirement IDs, and helpers in *Tests* stand as written. The `Expected now` column describes a07da82, so it is historical. In the table and in *Scenarios*, read "lexer error" as "parser error (CS8635)".

Results on ad45dc7 with the wording change:
- core `TokenSeparationUtilitiesTests`: 6 passed;
- formatter `RangeOperatorJoinTests` and `LineBreakTriviaUtilitiesTests`: 31 passed;
- analyzer `RH3002…SpreadOfRangeTests`: 15 passed;
- architecture: 331 passed.

The commands are those in *Commands*.
