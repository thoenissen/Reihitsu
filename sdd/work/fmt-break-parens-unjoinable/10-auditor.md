Role: auditor
Commit: 8964209
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the adjacent fix of the thoenissen/Reihitsu#2127 class, which is decision 6 in `00-lead.md`, so there was nothing to ignore.

## Scope

- Full audit of the run's diff `47eb0e4...8964209` for thoenissen/Reihitsu#1442, with the thoenissen/Reihitsu#2127 class taken in as an adjacent fix (decision 6).
- `origin/main` is `47eb0e4913d9aa164765a7d071d97a008a88779e`, as the prompt said. It is an ancestor of the head, so it is merged.
- The branch head at audit time was `5d9a7e2` (lead commit "audit stage"). It differs from `8964209` only in `sdd/work/fmt-break-parens-unjoinable/00-lead.md`, so the code, specs, and tests are those of `8964209`.
- The diff matches the handovers:
  - 4 production files in `LineBreakPhase`;
  - the specs line-breaks, indentation, pipeline, and RH5308;
  - the change doc;
  - 3 new formatter test files, plus changed tests in 4 formatter files and 3 analyzer files.
- `scripts/lane-check.sh behavior-change` confirmed the lane.

**Method.** I added a temporary worktree of `origin/main` (since removed) and ran the same fixtures through `scripts/format.sh` on `main` and on the head, two passes each. The fixtures live under `/tmp/audit1442/`. They cover:
- about 60 parents of a bare and a parenthesized nested conditional;
- odd author line breaks around each joined gap;
- the trivia matrix around the inner and outer operators and the parentheses;
- `case`-label chains;
- key/value cells.

What I checked against:
- For the bare form, the head's first pass must equal `main`'s second pass, which is `main`'s fixed point.
- For the parenthesized form, `main` is stable on one line. The head must give the bare form's layout in one pass and be stable.
- `scripts/apply-fix.sh RH5308` reported no diagnostic on the head's output, under LF and CRLF.

Every head output was stable on its second pass.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/NestedConditionalListLayoutTests.cs` (no test); `TernaryLineBreakRewriter`/`LineBreakPhase` early run | FC-016, FC-027 | – | same requirement | The run changes one more container of the decision-6 class than the tests and the change doc name: **an accessor list whose accessor carries an attribute that holds a nested conditional** (FMT-BREAK-024, second sentence). Example: `int Q { get; [A(T ? F ? 1 : 2 : 3)] set; }`, with `T` and `F` constants.<br>**Bare form.** `main`'s first pass keeps `int Q { get; [A(T⏎? F⏎…⏎: 3)] set; }`. Its second pass spreads the property to `int Q⏎{⏎get;⏎[A(T⏎…⏎: 3)]⏎set;⏎}`, so `main` needs two passes. The head gives the second-pass layout in one pass, which is correct.<br>**Parenthesized form.** `int Q { get; [A(T ? (F ? 1 : 2) : 3)] set; }` stays one line on `main` and is stable there. On the head it becomes the spread property in one pass, which is correct by FMT-BREAK-018 (answer 2A) and FMT-BREAK-024.<br>**What is missing.** No test pins either form, so the one-pass behavior can regress unnoticed.<br>**Members that hold** (one pass, equal to `main`'s fixed point, stable):<br>- argument lists: nested `N(N(…, 4), 5)`, `this(…)`, a primary-constructor base `B(…, 4)`, named arguments, `d?.M(…, 4)`, a delegate invocation, a chain argument;<br>- parameter lists: a record, a lambda with default values, a local function, a parameter with an attribute;<br>- attribute argument lists;<br>- complex element initializers: key multi-line, value multi-line, and both (FC-029);<br>- a collection-expression spread element `[.. (…), 4]`;<br>- object, anonymous-object, and collection initializers, `[cond] = 1` index initializers, a `stackalloc` initializer;<br>- a bracketed argument list (FMT-BREAK-014), a tuple, an array initializer, switch-expression arms;<br>- `for` declarators, query clauses, an enum member, several declarators;<br>- an indexer or event accessor with a body and an attribute (FMT-BREAK-025). | Add `AssertRuleResult` tests for both forms of this cell, tagged FMT-BREAK-024, FMT-BREAK-018, and FMT-PIPE-004, with the expected value derived from the requirements. |
| 2 | medium | `ParenthesizedNestedConditionalLayoutTests.ParenthesizedNestedConditionalInATupleAndAnArrayInitializerIsSpreadAndStable`; `…CommentsInsideTheParenthesesOfASpreadNestedConditionalAreKept` | FC-017 | – | same requirement | Both tests check only `AssertSecondPassIsStable` plus line-prefix counts and `Contains`, but the specs decide their exact output.<br>**Tuple and array test.** The handover calls the layout unspecified, but it is decided: tuple expressions keep the author's line breaks (`line-breaks.md`, *Non-goals*), and FMT-BREAK-046 puts a multi-line array initializer's braces on lines of their own while its element list keeps the author's layout. The head gives `(a⏎? (b⏎? 1⏎: 2)⏎: 3, 4)` and `new[]⏎{⏎a⏎…⏎: 3, 4⏎}`. The test would still pass if `4` moved to its own line, if the braces stayed on the `new[]` line, or if a column were wrong.<br>**Comment test.** FMT-SPACE-013 decides the spacing; its own example is `M( /* four */a)`. The head gives `? ( /* e */b⏎…⏎: 2 /* f */)`. The test would still pass if `/* e */` or `/* f */` moved to another line (FC-004), because it only checks that the comment text exists somewhere. | Replace both with `AssertRuleResult(input, expected)`, with expected values derived from the Non-goal, FMT-BREAK-046, FMT-SPACE-013, FMT-INDENT-020, and FMT-INDENT-022/-023. |
| 3 | low | `sdd/changes/2026-12/parenthesized-conditionals-and-case-patterns.md`, *Visible output changes* | – | – | same requirement | The list of visible changes misses cells that the parenthesized form now changes:<br>- the accessor-list cell of #1;<br>- containers that keep the next element on the spread conditional's last line, because they keep the author's layout: a tuple `(a⏎…⏎: 3, 4)`, an array initializer whose braces now move per FMT-BREAK-046 (`new[]⏎{⏎a⏎…⏎: 3, 4⏎}`), and switch-expression arms written on one line (`1 => a⏎…⏎: 3, _ => 0`, a Non-goal tracked in thoenissen/Reihitsu#956).<br>Each output is demanded by an unchanged requirement or by answer 2A, so none is undecided.<br>Text only: it cannot reach compiled behavior, diagnostics, or rule metadata. | List these cells in the change doc, or state the class they belong to. |
| 4 | low | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs`, class remark (second paragraph, around lines 38–42) | FC-031 | – | PR-introduced | The remark says the second run comes "before the list, binary-operator, chain, and conditional rewriters, so they decide on the joined lines". The phase now runs `TernaryLineBreakRewriter(context, true, …)` before that run, at position 3 in `LineBreakPhase.CreateRewriters`, so the sentence holds only for the conditional rewriter's later run. A comment only, so it cannot reach compiled behavior. | Say "the conditional rewriter's second run" (or its run that judges lines). |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A branch holds a nested conditional (FMT-BREAK-018) | `TernaryLineBreakRewriter.GetNestedConditional`: the branch with only `ParenthesizedExpressionSyntax` layers stripped | `ConditionalExpressionContributor` (`Parent is ConditionalExpressionSyntax`, bare only) and the RH5308 analyzer (`WhenTrue`/`WhenFalse is ConditionalExpressionSyntax`, bare only) | They differ on purpose. FMT-INDENT-020 and RH5308-001, both clarified in this run, state that a parenthesized conditional is a stair of its own. Checked: the head's columns are the condition's first token + 4 in every stair, paren-in-paren, and condition cell. `apply-fix.sh RH5308` finds no diagnostic on the head's output. Casts, `!`, operands, arguments, conditions, and lambda bodies are not nested (spec bullets, and the test `CastNegationOrMemberAccess…`). | holds |
| Whether the early run spreads | `NormalizeTernaryOperatorPosition` with `_spreadsOnlyNestedConditionals`: `HasNestedConditional` only | The late run checks `HasNestedConditional \|\| IsMultiLine` | The nested part is the same predicate. The late run is a no-op on a conditional the early run spread, because its `?` and `:` already have a leading line break. The joins between the two runs never join a conditional's `?`/`:` gaps (`ListElementInteriorJoinRewriter.IsOwnedGap`, line 267). I checked joins around a cast, `return`, `await`, a lambda `=>`, an assignment, an attached argument list, an element access, a `new` initializer, and comma-first lists: one pass, equal to `main`'s fixed point. | holds |
| Breaking the nested conditional through its parentheses | `BreakNestedConditional`: recurses through `ParenthesizedExpressionSyntax` only and rebuilds it with `WithExpression` | `GetNestedConditional` | Same span. The parentheses' tokens and their trivia are kept: the trivia cells x1–x8 in `/tmp/audit1442/fx3`, covering `//`, `/* */`, `#pragma`, `#if` with disabled text, and comments next to `(` and `)`, all keep their trivia. | holds |
| The opening `(` of a case-label pattern stays where it is written (FMT-BREAK-022) | `LineBreakInitializerRewriter.VisitParenthesizedPattern`: `IsIntroducedByCaseLabel` on the original node, before the rewrite | `PatternLineStartUtilities.StartsOwnLine`, `OpenParenToken` arm (`SpansMultipleLines` plus the same `IsIntroducedByCaseLabel`), read by `ContinuationJoinRewriter` (behind `not`) and `BinaryOperatorLineBreakRewriter` (behind a combinator, with the `chainConstruct` captured before the rebuild) | Same owner and same condition as the brace arm. I constructed and checked these, each in one pass and stable: `case (` with `//`, with `#if`, with a comment in front of `or`; the left operand `(…) or 9`; `(10 or 11) or (…)`; `not not (`; `(…) and not (`; property patterns inside the parentheses; a parenthesized left operand before `and { … }`. The parenthesis behind the `is` of a `when` clause and the one in a subpattern stay below; `case⏎(` stays below. A comment between `not` and `(` is refused (FMT-UNSUP-017). | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| FMT-BREAK-018 "nested conditional" for line breaks | `TernaryLineBreakRewriter.GetNestedConditional` (the only formatter owner). Other places that test for a conditional are `ConditionalExpressionContributor` (columns, bare by spec), `ConditionalOperatorSpacingRule` (token parent only), `PrecheckPhase` (FMT-UNSUP-008 gaps), `ListElementInteriorJoinRewriter.IsOwnedGap` (gap ownership), and `Core/GetOnlyMemberExpressionBodyRewriteUtilities` (unrelated). The parenthesis strippers `CognitiveComplexityWalker.StripParentheses` and `RH3002…GetUnparenthesizedExpression` are analyzer policies the formatter cannot reference. | one owner; no list rewriter restates the rule (the early run reuses the owner) |
| FMT-BREAK-022 case-label condition | `PatternLineStartUtilities.IsIntroducedByCaseLabel`, called from `ReihitsuFormatterHelpers` (line 174), `BinaryOperatorLineBreakRewriter` (line 265), `LineBreakInitializerRewriter` (lines 430 and 473), and `StartsOwnLine` (lines 55 and 58) | one owner |
| A pattern's first token keeps its own line (FMT-BREAK-017/-041 exception) | `PatternLineStartUtilities.StartsOwnLine`, read by `ContinuationJoinRewriter` (lines 117 and 119) and `BinaryOperatorLineBreakRewriter` (line 222) | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ParenthesizedNestedConditionalLayoutTests` (15 tests with an expected value, 1 no-change) | FMT-BREAK-018/FMT-INDENT-020 layout over the parents, nesting levels, and trivia | any different line or column; a second-pass change; a phase changing its own output alone | `AssertRuleResult` (LF and CRLF, two passes, phase stability) | adequate |
| `…InATupleAndAnArrayInitializerIsSpreadAndStable`, `…CommentsInsideTheParenthesesOfASpreadNestedConditionalAreKept` | exact output decided by the Non-goal, FMT-BREAK-046, and FMT-SPACE-013 | `4` moved to its own line, array braces kept on the `new[]` line, a comment relocated to another line | `AssertSecondPassIsStable` plus `HasCount`/`Contains` on line prefixes | weaker than the guarantee — finding #2 |
| `NestedConditionalListLayoutTests` (14) | one element per line on the **first** pass, for both forms and five containers | the container left on the conditional's last line after pass 1 | `AssertRuleResult` compares pass 1 against the expected value | adequate; the accessor-list container is missing (finding #1) |
| `CaseLabelParenthesizedPatternLayoutTests` (14 with an expected value, 1 no-change, 2 refusals) | FMT-BREAK-022/-017/-041 and FMT-INDENT-026 for introduced and not-introduced parentheses, and the refusals | any different line or column; a refusal not raised | `AssertRuleResult`; `AssertUnsupportedFor` | adequate |
| `ReihitsuFormatterNodeColumnTests.CaseLabelNotPatternTarget…` (2) | the FMT-PIPE-024 fact decides the `(` for a parentless `not` root | the document and the node-level target giving different output | `AssertFormatsTarget` (LF/CRLF, space/tab, two passes) plus `AssertRuleResult` | adequate |
| RH3202, RH5205, RH5308 fix tests | the fix result delegates to the formatter, converges, and leaves no diagnostic | a fix left with another iteration or a diagnostic | `VerifyCodeFixWithEndOfLine` (LF and CRLF, iterative) | adequate |
| Changed tests: `PatternAnchorBehindWrapperTests` (5), `ConditionalOperatorSpacingTests.NestedConditionalsAreSpaced`, `LongExpressionLayoutTests.ParenthesizedChainOnOneLineIsSpreadAtEveryLevel`, `RH5308…VerifyOperatorThatDoesNotStartItsLineIsReported` | the updated spec examples and outputs | as above | `AssertRuleResult`; analyzer `Verify` | adequate. I recomputed the columns: the `(` + 4 for the content, the `)` under the label pattern's first token, the condition + 4 for `?` |

Check 10 (visible output decided):
- Item 17's outputs are covered by answer 2A, and their columns by the option outputs the maintainer chose (FMT-INDENT-020, clarified to today's columns, as recorded in the change doc's *Decisions*).
- Item 18 is covered by round 9 item 18 (b) and the unchanged FMT-INDENT-026.
- The list layouts are covered by the unchanged FMT-BREAK-013/-022 and FMT-PIPE-004.
- The RH5308 `w` line is today's behavior.

No test expectation is undecided.

## Failure classes dismissed

- **FC-001, FC-002:** the qualifier "the branch itself, through parentheses only" is an explicit condition (`GetNestedConditional`). The case-label condition has one owner; see *Guard scope*.
- **FC-003:** both sides are tested. For item 17: parenthesized against an operand, an argument, a cast, the condition, and a lambda body. For item 18: introduced against not introduced, and a one-line parenthesized pattern.
- **FC-004, FC-005, FC-019, FC-020, FC-021:** I constructed the trivia matrix around the inner `?`/`:`, the `(`, the `)`, and the outer operators: `//`, `/* */`, `#pragma`, `#if` with disabled text, own-line and same-line. All of it is kept and stable. The gaps behind `?`/`:` and behind `not` or a combinator are refused (FMT-UNSUP-008, FMT-UNSUP-017). `/** */` in front of `:` is dropped by decision 9.
- **FC-006, FC-022–FC-026, FC-036:** only line-break trivia changes; no token, literal, identifier, or declaration is rewritten. The language version is covered by the C# 10 interpolation test.
- **FC-007, FC-008, FC-009, FC-018, FC-030, FC-043:** no code fix changed. Fix results change only through delegation, and they are tested for convergence.
- **FC-010:** CRLF is covered by every `AssertRuleResult`.
- **FC-011:** no loop was added.
- **FC-012:** every corpus output was stable, and the phase-stability check runs in the helpers.
- **FC-013:** `apply-fix.sh RH5308` reports nothing on the head's outputs. No analyzer reports a parenthesized pattern (`rg ParenthesizedPattern src/Reihitsu.Analyzer/Rules` finds only RH3006, whose fix does not format). RH6006 reports no parenthesis followed by a line break.
- **FC-014:** no new rule.
- **FC-015:** see *Policy ownership*.
- **FC-016, FC-027:** enumerated in finding #1.
- **FC-017:** finding #2.
- **FC-028:** the node-level `not` target tests and the RH3202/RH5205 fix tests.
- **FC-029:** checked key multi-line, value multi-line, and both in a complex element initializer, plus the `[key] = v` initializer: all one pass and stable. The value-side cell is also tested.
- **FC-031:** finding #4.
- **FC-032:** the implementer re-ran the analyzer, formatter, and CLI suites after the compiled change.
- **FC-033, FC-034:** the issue's own inputs (`x`, `f`, `case (1 or⏎2)`) are tested verbatim, under CRLF too.
- **FC-035:** I recomputed every column from FMT-INDENT-020/-026, and they agree.
- **FC-037:** no text-only claim.
- **FC-038–FC-042:** the run declares no shape. No join carries trivia into a refused gap.
- **FC-044:** no modelled result; the early run executes the real owner.
- **Matrices.** These apply to the change: *Trivia in a gap* (checked above) and *Parents of the handled node* (checked above, about 60 parents for both forms). These do not apply, because no token is removed, no declaration or documentation comment is moved, no tab handling changes, no code fix builds a node, and no element is picked: *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, *Picking the last element*, and *Tab width*.

## Architecture findings
_None._ The adjacent fix is a rewriter-order change inside `LineBreakPhase` that runs the single owner of FMT-BREAK-018 earlier. It has no prediction and no second statement of the rule, and it follows the precedent of `ContinuationJoinRewriter`'s two runs.

## Hints

- **The tuple/array follow-up candidate in `00-lead.md` is not a spec gap.** Its source is `05-test-implementer.md`, and it says no requirement lays out a tuple or an array initializer once an element spans several lines. Both are decided:
  - tuple expressions keep the author's line breaks (`line-breaks.md`, *Non-goals*);
  - FMT-BREAK-046 keeps an array initializer's element list as written ("The element lists themselves keep the author's layout", a maintainer decision).

  Switch-expression arms are the same kind of case, and one arm per line is already tracked in thoenissen/Reihitsu#956. I recommend dropping that candidate rather than asking it as an output question.
- **`( /* e */b` is spec output, not a defect.** A spread parenthesized conditional with a leading comment prints `( /* e */b`; this is FMT-SPACE-013's specified output (`M( /* four */a)`), and `main` prints the same.

## Follow-up candidates
_None._
