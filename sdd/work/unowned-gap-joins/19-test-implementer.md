Role: test implementer
Commit: 419f5b0
Verdict: tests written

Repair round 2. Worklist from the lead: FMT-SPACE-030 (answers 16A and 17B, decisions 18 and 19), decision 16 (FMT-BREAK-015 postfix exception), and the RH5403 rows of the change doc. My prompt carried no intended fix, suspected cause, or hoped-for verdict. I changed no production code. Expected values come from FMT-SPACE-030, FMT-BREAK-015, and the change doc's *A query keyword next to punctuation*, *A query clause behind punctuation*, and *Code fixes*, not from the code.

## thoenissen/Reihitsu#1927

### Tests

New file: `tests/Reihitsu.Formatter.Test/Regression/Spacing/QueryKeywordSpacingTests.cs`. All tests in it use `AssertRuleResult`, which checks LF and CRLF, a second pass, and phase stability, unless the Helper column says otherwise.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleKeywordsInsideAClauseGetOneSpace` (FMT-SPACE-030 example 1) | FMT-SPACE-030 | `AssertRuleResult` | fails: `where!b`, `F(x)descending`, `select(x, x)`, `F(x)equals`, `select-x`, `by(x, x)`, `from(int, int)` stay glued |
| `SpecExampleJoinedKeywordGapsGetTheSpace` (example 2) | FMT-SPACE-030, FMT-BREAK-048 | `AssertRuleResult` | fails: the joins are already made, only the spaces are missing |
| `SpecExampleGapsBetweenClausesGetTheSpaceAndTheFirstFromKeepsItsGap` (example 3, the same as the change doc's *A query clause behind punctuation* except the comment line) | FMT-SPACE-030 | `AssertRuleResult` | fails: the clause-boundary spaces are missing |
| `QueriesWithOneSpaceNextToEveryKeywordStayUnchanged` (other side: already spaced, word and punctuation neighbours) | FMT-SPACE-030 | `AssertRuleResult(input)` | passes |
| `KeywordInFrontOfPunctuationGetsOneSpace` (14 rows: `where(`, `select~`, `select"`, `select'`, `select@"`, `select$"`, `select"""`, `orderby(`, `orderby-`, `group(`, `join(int, int)`, `on(`, `equals(`, `equals-`) | FMT-SPACE-030; FC-016, FC-022 | `AssertRuleResult` | fails on each row |
| `KeywordBehindPunctuationGetsOneSpace` (7 rows: `)ascending`, `]descending`, `"a"descending`, `)by`, `)on`, `)equals`, `)into` of a join) | FMT-SPACE-030; FC-016 | `AssertRuleResult` | fails on each row |
| `JoinedGapNextToPunctuationGetsOneSpace` (11 rows: both sides of every keyword the examples do not show joined next to punctuation, including the audit's finding-1 inputs `group F(x)⏎by`, `equals F(y)⏎into g`, `from⏎(int, int) t`, `on (x)⏎equals (y)`, `select⏎"a"`, `where⏎(x > 0)`) | FMT-SPACE-030, FMT-BREAK-048; FC-012 | `AssertRuleResult` | fails on each row: the join is made, the space is missing |
| `KeywordStartingAClauseBehindPunctuationGetsOneSpace` (11 rows: `)orderby`, `)group`, `]let`, `)from`, `"a"select`, `$"{s}"select`, `)into` of a continuation, `++where`, `--where`, `s!into` (decision 19), and `F(y)select` behind a nested query) | FMT-SPACE-030 | `AssertRuleResult` | fails on each row |
| `RunNextToAKeywordBecomesOneSpace` (4 rows: tab or run of spaces inside a clause and between two clauses) | FMT-SPACE-030 | `AssertRuleResult` | passes (FMT-SPACE-002 already collapses runs) |
| `NestedQueryGapsGetTheSpaceWhileItsFirstFromStaysTight` (`.Any()select` → `.Any() select`, the nested query's own `where(`/`)select`, `select(from` → `select (from`, `(from` tight) | FMT-SPACE-030; FC-026, FC-027 | `AssertRuleResult` | fails |
| `QueryWhereverItStandsGetsTheSpaces` (5 rows: argument, lambda body, interpolation hole, parenthesized expression, return statement) | FMT-SPACE-030; FC-027 | `AssertRuleResult` | fails on each row |
| `QueryInAFieldInitializerAndAnExpressionBodyGetsTheSpaces` | FMT-SPACE-030; FC-027 | `AssertRuleResult` | fails |
| `ContextualKeywordUsedAsANameOutsideAQueryStaysTight` (`select(where[0])`, where `select` is a method and `where` is a local) | FMT-SPACE-030 (*The clause's own keyword*) | `AssertRuleResult(input)` | passes |
| `CommentBetweenTwoClausesKeepsItsPlaceAndTheKeywordGetsTheSpace` (4 rows: `)/*c*/select`, `) /*c*/select`, `)  /*c*/select`, `F(x)/*c*/into`; decision 18) | FMT-SPACE-030; FC-019, FC-021 | `AssertRuleResult` | fails on each row: only the space between the comment and the keyword is missing; the run in front of the comment already collapses |
| `ClauseOnItsOwnLineBehindPunctuationStaysUnchanged` (a clause behind `)` on its own line, and with an `#if DEBUG`/`#endif` group between the clauses) | FMT-SPACE-030; FC-020 | `AssertRuleResult(input)` | passes |
| `EndOfLineCommentBetweenTwoClausesKeepsTheLineBreak` | FMT-SPACE-030; FC-021 | `AssertLineBreakIsKept` | passes |
| `CommentInAGapInsideAClauseNextToPunctuationIsUnsupported` (3 rows: `select/* c */(`, `where/* c */!b`, `F(x)/* c */descending`) | FMT-SPACE-030, FMT-UNSUP-017; FC-019 | `AssertUnsupportedFor(QueryKeywordCommentReason, …)` | passes |
| `DirectiveInAGapInsideAClauseNextToPunctuationIsUnsupported` (`select⏎#if false⏎junk⏎#endif⏎(x, x)`) | FMT-SPACE-030, FMT-UNSUP-017; FC-020 | `AssertUnsupportedFor` | passes |
| `FormatNodeOnAQueryExpressionWritesTheSpaces` (a detached `QueryExpressionSyntax` target, LF and CRLF) | FMT-SPACE-030; FC-028 | `ReihitsuFormatter.FormatNode` | fails: `from x in xs where(x > 0)select(x, x)` is returned |

Changed: `tests/Reihitsu.Analyzer.Test/Formatting/RH5403StatementMustNotBeOnSingleLineAnalyzerTests.cs`. Both tests cover the change doc's RH5403 rows under *Code fixes*.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixWritesTheSpaceBehindAQueryKeywordInFrontOfPunctuation` (LF, CRLF): `if (b) { var a = from x in xs select(x, x); }` → `select (x, x)` in the block | RH5403-003, FMT-SPACE-030; FC-007 | `Verify` (one pass, then re-analysis) | fails: `select(x, x)` |
| `VerifyFixWritesTheSpaceInFrontOfAQueryClauseBehindPunctuation` (LF, CRLF): `where (x > 0)select x` → `where (x > 0) select x` | RH5403-003, FMT-SPACE-030; FC-007 | `Verify` | fails: `(x > 0)select x` |

All 58 failing formatter tests (in `QueryKeywordSpacingTests`) fail on spaces alone. I compared each failure's expected and actual text with every space removed, and they are equal in all 58. The four RH5403 failures show only the missing space in the diff.

Existing tests checked against the changed outputs. I ran `rg` over `tests/` and `src/` for a query keyword glued to punctuation, on both sides and in every file type:
- `RH3001NotOperatorShouldNotBeUsedAnalyzerTests.NegationsTouchingAWordAreReportedWithoutACodeFix` and `NegationWhoseOperandTouchesSelectBehindItIsReportedWithoutACodeFix` have `where !(w)select w`, but only as no-fix inputs under RH3001-009. They assert no formatter output. Left unchanged.
- `RH3002…AnalyzerTests.ThrowExpressionWithoutSpaceAfterParenthesesKeepsTheTokensSeparate` already expects `throw exception into grouped`. It agrees with the spec. Left unchanged.
- `QueryClauseKeywordJoinTests` has only word neighbours, so it agrees with the spec. Left unchanged.
- `PrefixKeywordSpacingTests` (`in(xs)` → `in (xs)`) and `HorizontalSpacingRequirementTests` (`in(xs)`, `int?i`) cover FMT-SPACE-024 and agree. Left unchanged.
- No test asserts a glued keyword as output, so no existing test needed a change.

### Not covered, and why

- **The first-`from` side beyond example 3.** `(from`, `new[] {from`, and `$"{from` are pinned by `SpecExampleGapsBetweenClausesGetTheSpaceAndTheFirstFromKeepsItsGap`, and `(from` also by the nested test. FMT-SPACE-030 says `= from` and `=> from` are decided by FMT-SPACE-010 and FMT-SPACE-017. Those rules' own tests pin that, and the field-initializer and expression-body test shows the result.
- **`in` and `let`.** The space behind `in` is FMT-SPACE-024's, pinned by `PrefixKeywordSpacingTests`. In front of `in` and behind `let`, the neighbour is always a name. These are word neighbours, covered by `QueryClauseKeywordJoinTests`.
- **A `/** */` comment between two clauses** (the *Trivia in a gap* cell). `where (x > 0)/** c */ select x` is moved onto a line of its own behind a blank line, both at HEAD and on `main` c9a7d5d (checked with a worktree and `format.sh`). That move is documentation-comment handling, not a spacing decision. So no FMT-SPACE-030 test asserts it, and it is listed under *Follow-up candidates*. Inside a clause, a `/** */` comment is refused like every comment. The `UnsupportedUnownedGapCommentTests` documentation-mode rows pin that refusal.
- **FC-013, FC-014.** No analyzer reports the spacing of query keywords. The spec author ran `apply-fix.sh` RH6001–RH6024 on these outputs (`17-spec-author.md`, `18-spec-author.md`), so no `VerifyFormatter` parity test applies.
- **FC-008 Fix All.** The query spacing does not change how RH5403 batches fixes. The existing `GetFixAllScenario` covers Fix All. Each new RH5403 test checks one-pass convergence through `Verify`.
- **FC-006, FC-023.** The rule only writes whitespace between existing tokens and never changes a token. An identifier next to a keyword (`@select` and the like) is a word neighbour, which already has its space.
- **FC-038 closure.** The rule writes no comment and moves no token, so it cannot carry trivia into a refused gap. Every test's second pass also exercises this.
- **Other matrices.** *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, and *Picking the last element* do not apply: nothing is removed, moved, or built, and nothing is picked by position.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.Spacing.QueryKeywordSpacingTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineAnalyzerTests.VerifyFixWritesTheSpace"
```

### Follow-up candidates

- A `/** */` comment in the middle of a line in front of a query clause (`from x in xs where (x > 0)/** c */ select x`) is moved onto its own line with a blank line above it. The same holds on `main` c9a7d5d. Outside the run.

## thoenissen/Reihitsu#1905

Nothing in this round. The RH5419 sentence of decision 17 is already pinned by `RH5419…VerifyFixJoinsALineBreakBetweenAnExplicitInterfaceNameAndThis` / `…AndItsDot`, as `17-spec-author.md` states.

## thoenissen/Reihitsu#1875

### Tests

File: `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ListElementInteriorJoinTests.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RangeWrappedBehindAPostfixOperatorKeepsItsLineBreak` (new, 3 rows: `values[start++⏎..end]`, `values[start--⏎..]`, `values[index!⏎..end]`) | FMT-BREAK-015; FC-003 | `AssertLineBreakIsKept` | passes (main's output, decision 16) |
| `RangeWrappedBeforeRangeOperatorIsJoinedWithoutSpace` (existing; tag `FMT-BREAK-015` added: the `xs[i⏎..j]` side of the example) | FMT-BREAK-015 | `AssertRuleResult` | passes |

### Not covered, and why

The column of `..end` under `start++` is not asserted. FMT-BREAK-015 decides only that the line break stays. The alignment belongs to the continuation rules, which have their own tests.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.ListElementInteriorJoinTests.RangeWrapped"
```

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1876

Nothing in this round.

## Whole run

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~QueryKeywordSpacingTests"`: 58 failed, 12 passed (70). The 58 failures are the FMT-SPACE-030 spaces that are not built yet.
- `…ListElementInteriorJoinTests`: 59 passed.
- `…RH5403StatementMustNotBeOnSingleLine…`: 4 failed (the two new tests, under LF and CRLF), 43 passed.
- `scripts/test.sh --project architecture`: 282 passed. `EveryRequirementOfAnEnforcedSpecIsCovered` now finds FMT-SPACE-030 covered.
- Files formatted with `scripts/format.sh`.
