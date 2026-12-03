Role: auditor
Commit: b91b67dfa9b471a2b22d50d94ede53ba0b283f0c
Verdict: findings

One issue, thoenissen/Reihitsu#1278. My prompt gave only the head, the base, the branch, and the build state. It carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- This is a full audit of head `b91b67d` against base `origin/main` `2cd52bd`. `git fetch` confirms the base, and `git merge-base --is-ancestor` confirms that it is merged.
- The checkout is the head, and the working tree is clean.
- The diff matches the handovers:
  - `src/`: the RH3002 and RH3003 analyzers only.
  - `tests/`: the RH3002 and RH3003 test classes, plus the new helper `VerifyEachCodeFixWithEndOfLine`.
  - Specs: `RH3002.md`, `RH3003.md`, `requirement-ids.txt`, and the change doc.
  - `sdd/work/` of this run.
- `scripts/lane-check.sh behavior-change` confirms the lane.
- Evidence came from these runs, all outside the repository:
  - Fixtures in `/tmp/aud/*`, run through `scripts/compile-fixture.sh` and `scripts/apply-fix.sh RH3002`.
  - Probe tests in a throwaway worktree of the head (`/tmp/aud/wt`, since removed), run with `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Probe"`.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.IsUnnecessary` → `IsOperandOrReceiverPosition` / `IsWholeExpressionPosition` (`AttributeArgumentSyntax`), against `RH3002TypeArgumentListUtilities.WouldJoinTypeArgumentListAcrossArguments` (handles `ArgumentSyntax` pairs only) and `ParsesAsWrittenWithoutParentheses` (removes the pair plus the reported pairs *inside* it, never a sibling) | FC-008, FC-016, FC-044 (FC-001) | – | PR-introduced | Two pairs can each parse as written when removed alone but join into a generic name when removed together. The analyzer reports both in one pass, which breaks RH3002-004 ("of two pairs, the pair that keeps the parser's reading MUST stay unreported"). Fix All removes both in one rewrite (`ApplyFixAllAsync`), and the result re-parses as a generic invocation that does not compile. Counterexample: `F(a < (b), (c) > (d + 1));` (fields `int a, b, c, d`, `void F(bool, bool)`) reports `(b)` and `(c)`. Fix All writes `F(a < b, c > (d + 1));`, which gives CS0307/CS0246. The probe with `BatchFixedState` fails in "Fix all in document" because the written tree is two relational arguments while the parsed text is `InvocationExpression(GenericName a<b, c>)`. The single-fix path converges safely (`apply-fix.sh`: `fixed`, 1 iteration), because each fix re-runs the parse check. See *Class enumeration* below for every member. | Refuse the class by its cause, not by cells. A cheap option that reads the parser's answer (FC-044): the parse check also removes the pairs already reported in the same argument list, attribute argument list, tuple, or `<`/`>` chain. Pairs are visited right to left, so the left pair stays unreported. The other option is to leave an operand pair of `<`/`>`, or an attribute argument holding `<`/`>`, unreported when another reported pair stands behind the opposite angle bracket in the same list or chain. Either way, RH3002-004 already decides which pair stays, so no output is in question. Add Fix All tests for the failing members. |
| 2 | low | `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.IsSafeChainExpression` | – | – | PR-introduced | The method now decides the primary-expression content check for every operand position: binary, `is`/`as`, prefix unary, and directive operands. Its name still says "chain", that is, receivers only. Its summary was updated, but the name no longer states the decision. | Rename it to state the decision, for example `IsPrimaryContent`. |

### Class enumeration for #1

The axes:
- **Opener:** the pair whose removal leaves `name <`. It is an argument-level pair `(a < b)`, an operand pair `a < (b)`, or an operand pair `(a) < b`.
- **Closer:** the pair whose removal leaves `type > (`. It is an argument-level pair `(c > (…))` or an operand pair `(c) > (…)`.
- **Container:** an invocation argument list, an object-creation argument list, an element-access argument list, a tuple, an attribute argument list, or a single `<`/`>` chain.

In every failing probe, both pairs are reported in one pass:
- P1: `F(a < (b), (c) > (d + 1))`, operand/operand in an invocation.
- P2: `F((a) < b, (c) > (d + 1))`, left operand/operand in an invocation.
- P3: `[A((G < X), (B > (Y + 1)))]`, argument/argument in an attribute. Fix All writes `[A(G < X, B > (Y + 1))]`, which gives CS0307/CS7036.
- P4: tuple `(a < (b), (c) > (d + 1))`.
- P5: chain `(a) < (b) > (c ?? a)` with user-defined `<`/`>`. Fix All writes `a < b > (c ?? a)`, which gives CS0307.
- P6: element access `this[a < (b), (c) > (d + 1)]`.
- P9: attribute operand/operand `[A(G < (X), (B) > (Y + 1))]`.
- P10: attribute operand/argument `[A(G < (X), (B > (Y + 1)))]`.
- P11: object creation `new Test(a < (b), (c) > (d + 1))`.

The members that hold report only one pair, because the `ArgumentSyntax` guard keeps the argument-level pair:
- P7: `F((a < b), (c) > (d + 1))` reports `(c)` only.
- P8: `F(a < (b), (c > (d + 1)))` reports `(b)` only.

Every input compiles. Before this run, operand pairs and attribute arguments were never reported, so every failing member is new.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Unary-minus literal keeps its type (`KeepsNegatedLiteralALong`) | The pair's direct parent is `UnaryMinusExpression`. The content goes through pairs to a `NumericLiteralExpression`, whose token `Value is uint 2147483648` and whose last text char is not `u/U/l/L` | Roslyn's special case applies only when the literal token directly follows `-`, is `uint` 2147483648, and has no `u`/`U`/`l`/`L` in the text. I checked that `int i = -0x80000000;`, `-0b1000…`, `-2_147_483_648`, and `-0x0080000000` compile (`/tmp/aud/hex`). The `ulong` value has no compiling parenthesized input (CS0023). | Agree. Hex digits contain no suffix letter, so a last-char check equals Roslyn's contains check. | ok |
| New whole-expression slots (`IsWholeExpressionPosition`) | The child slot of each parent: `Condition`, `Expression`, `ExpressionBody`, and `YieldReturnStatement` only. `WhenClauseSyntax`/`CatchFilterClauseSyntax` have a single expression child. `CommonForEachStatementSyntax.Expression` covers the deconstructing form and `await foreach`. | RH3002-001 list | Agree | ok |
| Operand slots (`IsOperandOrReceiverPosition`) | `is`/`as` `Left` only. `IsPatternExpression.Expression`. Prefix kinds `! - + ~ ++ --`. `ConditionalAccess.Expression`. | RH3002-002 list and its unspecified positions (`& * ^`, postfix, range) | Agree | ok |
| Directive condition (RH3002-011) | The same operand arms. The whole-condition pair has an `If`/`ElifDirectiveTrivia` parent, which no arm lists. | RH3002-011. `ParsesAsWritten` compares no trivia, so it always passes in a directive. The directive grammar has only `! && \|\| == !=`, names, `true`/`false`, and pairs, so removing a pair around a primary content cannot regroup. | Agree | ok |
| Fix All composition of sibling pairs (`WouldJoinTypeArgumentListAcrossArguments` versus the new positions) | Pairs whose parent is `ArgumentSyntax` | Any pair whose removal opens or closes a type argument list: operand pairs and attribute arguments too | **Disagree**: the guard's span is narrower than the decision it protects | finding #1 |
| RH3003 case label `when` (`ShouldSkip`) | `CasePatternSwitchLabel` ancestor, skipped unless `WhenClause.Span` contains the literal. A pattern inside the `when` stays skipped by the `ConstantPatternSyntax` ancestor. | RH3003-002 constant positions. Lambda default values (`EqualsValueClause{Parent: Parameter}`), `const` locals, and attributes inside a `when` are still skipped by the other arms. A nested `switch` inside the `when` is skipped by its own label ancestors. | Agree | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| The primary-expression content list | `rg "or ThisExpressionSyntax\|IsPrimary"`: only `RH3002…Analyzer.IsSafeChainExpression` (line 431) | one owner |
| The 2147483648 special case | `rg "2147483648\|0x80000000"`: only `KeepsNegatedLiteralALong` | one owner |
| Positions that need a constant (RH3003) | `rg -l ConstantPatternSyntax src`: RH3003 analyzer (owner), RH3002 analyzer (pattern trailing expression, unrelated), RH3001 code fix (unrelated) | one owner |
| Generic-name reading across siblings | `RH3002TypeArgumentListUtilities.WouldJoinTypeArgumentListAcrossArguments` (model, `ArgumentSyntax` only) and `ParsesAsWrittenWithoutParentheses` (parser, one pair at a time) | two partial owners; see #1 and *Architecture findings* |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerifyEachCodeFixWithEndOfLine` (new helper) and its 3 callers (OP `FixSeparatesTheContentFromAKeywordWrittenDirectlyBehindTheParentheses`, OP `FixKeepsTheDirectivesInFrontOfTheParenthesesOfAnOperand`, WEP `FixSeparatesTheContentFromAKeywordWrittenDirectlyInFrontOfTheParentheses`) | Every marked diagnostic is reported. Fix All and incremental reach the expected text. Each single fix, applied in turn to raw text, keeps the line ending, and the raw end state equals the expected text exactly. | Any fix that inserts another line break, or leaves a pair | `Verify` plus a per-fix `ApplyCodeFixAsync` loop. It asserts more than one marked span (`Assert.IsGreaterThan(1, count)`). | adequate; stronger than the single-fix helper it replaces |
| RH3002-012 tests (OP `…NegatedLiteral2147483648…`, `…NextTo2147483648…`, `NestedParenthesesAroundTheNegatedLiteral2147483648KeepTheOutermostPair`) | Exact diagnostics on both sides of the value and suffix boundary (2147483647/2147483649, `u`, `L`, hex, binary, separators) | A reported `-(2147483648)`, or a missed `-(2147483648L)` | `Verify` exact | adequate (FC-003) |
| DIR tests | Exact diagnostics, no fix offered, `#elif` with and without a taken branch | A whole-condition pair reported, or a fix offered | `VerifyNoCodeFixIsOffered` (exact diagnostics and no action), plus Fix All `MarkupMode.Allow` | adequate |
| GR / AMB generic-reading tests | One pair of a generic-reading pair stays per pass. Iteration counts are explicit. | Both reported | `Verify` with explicit iteration counts | adequate for the cells they hold. No test has two sibling pairs that each parse alone (the #1 members). The missing test is part of #1. |
| WEP / OP / AN / RCV position and content tests, FixAll scenarios | Exact diagnostics and the fixed text per position and content | A missing or extra diagnostic | `Verify` / batch base | adequate |
| R3 tests (RH3003 `when` clause) | `""` in a label `when` is reported. A pattern inside the `when` and the label pattern are not reported. | A skipped `when` literal, or a reported constant pattern | `Verify` exact | adequate |

## Visible output decided (check 10)

- RH3002 whole-expression positions are covered by answer 1A.
- Operands, `is`/`as`, `?.`/`?[]`, `await`, and the added contents are covered by answers 2A, 3A, B2-1A, B2-2A, and B2-3A.
- The directive outputs are covered by B2-4A and its `#elif` follow-up.
- The AMB/GR `(7)` cells and their final `M(G < A, B > 7)` are covered by batch 3, plus Decision 7. That end result follows from the unchanged RH3002-001/-004.
- The RH3003 `when` outputs are covered by answer 4A.
- `NestedParenthesesAroundInterpolatedStringReceiverAddNoSpace` is covered by answer 3A.
- RH3002-012, the not-reported cells: see *Hints*.
- The rule pages are unchanged (Decision 3).

## Failure classes dismissed

- FC-010, FC-011, FC-012, FC-013, FC-014, FC-028, FC-029: no formatter phase is involved. Neither code fix calls `ReihitsuFormatter` (`rg`), and RH3002 is not a layout rule.
- FC-038 to FC-043: no unsupported shape is declared or checked.
- FC-018, FC-036: no rename.
- FC-024, FC-025: no member is rewritten.
- FC-009: fix registration is unchanged. For a directive pair, `FindNode` returns no `ParenthesizedExpressionSyntax`, so no action is registered. DIR tests pin this.
- FC-004, FC-005, FC-019, FC-020, FC-021: `CreateReplacement` and `IsFixable` are parent-independent and unchanged. The new parents get comment and directive cells: `!/* c */(c)`, `when /* c */(c)`, `#pragma`, and `#if` with disabled text in front of an operand.
- FC-006: checked, and holds apart from #1:
  - `-(2147483648)` (RH3002-012).
  - `(s?.Length)` is excluded.
  - Lambda, switch-arm, and `when` bodies are delimited.
  - `switch ((a))` keeps its own paren tokens.
  - Interpolated string, `default`, `typeof`, `sizeof`, `checked`: binding is transparent through parentheses.
- FC-022, FC-023: raw and interpolated literals are `LiteralExpression`/`InterpolatedStringExpression` contents, and the fix keeps their text. Verbatim identifiers pass through the token text.
- FC-026: `ParenthesesAroundTheSameOperandThreeTimesOnOneLineAreReportedAndFixed` covers it.
- FC-027: multi-line conditions are covered with LF and CRLF. Nested pairs are covered by RH3002-006 tests.
- FC-007: checked and holds. Removing an operand pair raises no new RH diagnostic in the span: RH3001 on `!c` already reported `!(c)`, and the change doc records this.
- FC-002, FC-003: these hold; see *Guard scope* and *Assertion adequacy*.
- FC-015: one owner per policy, apart from the generic-reading pair in #1.
- FC-017: the helper got stronger.
- FC-031: the changed summaries describe the new code. Only the method name lags (#2).
- FC-032: the implementer ran self-hosting after the code change. Later commits changed tests only.
- FC-033: LF and CRLF are both covered.
- FC-034: the issue's seven instances are in AN `RedundantParenthesesInConditionsLambdaBodiesArmsAttributesOperandsAndTypeofReceiversAreReportedAndFixed`, and the RH3003 instance is in R3.
- FC-035: the tests were written before the implementation.
- FC-037: no text-only claim.
- FC-001, FC-008, FC-016, FC-044: these reach the change. See #1.
- No `TODO`, no tracker numbers, and no commented-out code in the changed source or tests.

## Architecture findings

**Components:**
- `RH3002TypeArgumentListUtilities.WouldJoinTypeArgumentListAcrossArguments` models the parser's generic-name reading across sibling arguments. It only considers pairs whose parent is `ArgumentSyntax`.
- `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.ParsesAsWrittenWithoutParentheses` asks the parser, but only about one pair together with the reported pairs inside it.

**Shared decision:** whether the code that Fix All writes, with every reported pair removed at once, still parses as written.

**Input that shows them disagreeing:** `F(a < (b), (c) > (d + 1))`, and the members listed under #1. Neither component covers two sibling pairs that are not argument-level.

**Structural cause:** this is FC-044, a guard that models a result the parser computes. This run's new positions, operands and attribute arguments, fall into the gap between the model and the per-pair parse check. The lead decides under `findings.md`, *Architecture findings*. The class is rare, so *refuse the class first* applies.

## Hints

- **RH3002-012 rests on a lead decision (#4), not a maintainer answer.** Its not-reported cells, such as `-(2147483648)` and `N(-(2147483648))`, go against the literal wording of answer 2A ("literal operands of prefix `-` reported"). I count them as decided, for two reasons:
  - The rule's unchanged scope sentence (`RH3002.md` line 14: parentheses "that change neither the meaning nor the parsing") demands them.
  - Batch-1 answer 3 applied the same principle to `(s?.Length)`.
  
  SHARED-DIAG-011 does not decide either way, because the removal can be written. If the lead reads that differently, it is an output question (skeptic's question 1, A or B), not a defect.
- **The cost of the parse check grows with the operands.** It compares the whole enclosing member once per reported pair, so a member with *n* reported operand pairs costs O(n × member size). The mechanism already exists for arguments; this run extends it to operands. Long chains of parenthesized operands are rare, so this is not a finding.

## Follow-up candidates

_None._ The candidates already in `00-lead.md` stand.
