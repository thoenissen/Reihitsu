Role: auditor
Commit: 6c356948daa7ed8addd5c92bf33a38e623f64d45
Verdict: pass

One issue, thoenissen/Reihitsu#1278. My prompt gave the head, the base, the branch, the build state, and the scope: the change made for the second audit's finding #3, which decision 13 handled as an architecture finding. It carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head `6c35694`, base `origin/main` `2cd52bd`. The checkout is the head, the working tree is clean, the base is merged (`git merge-base --is-ancestor`), and the local `origin/main` matches the SHA in my prompt. `scripts/lane-check.sh behavior-change` confirms the lane.
- This is the repair delta against the second audited head `fa52f0f`. It covers commits `5e6465e` to `6c35694`.
- The diff matches handovers 19 to 23:
  - `RH3002TypeArgumentListUtilities.cs`: `GetOperatorRange` is removed, and `GetSpanHolder`, `GetInnermostOpeningBracket`, and `GetEnclosingOpeningBracket` are added. `HasJoiningOperator` is rewritten on top of them.
  - The new class `RH3002StatementMustNotUseUnnecessaryParenthesesTypeArgumentListSpanTests`.
  - Two spec-example tests in the join class are updated verbatim to the spec, and two summaries are reworded.
  - RH3002-004 (second paragraph, Why, and three example blocks) and the change doc (RH3002-004 summary, a new *Visible output changes* section, a new *Decisions* section, and three *Alternatives*).
  - This run's `sdd/work/`.
- Scope did not grow. No other production file and no other spec is touched. Evidence from the earlier audits that this change does not touch is reused: RH3003, RH3002-001/-002/-011/-012, the first paragraph of RH3002-004, the code fix, and the token set behind `>`.
- How I gathered evidence, all outside the repository:
  - 15 probe tests (`AnalyzerTestsBase<RH3002…Analyzer>`, expecting no diagnostic and reading the actual ones from the failure output) in a throwaway worktree of the head, `/tmp/aud24/wt`, since removed. Run with `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Probe"`.
  - `scripts/compile-fixture.sh /tmp/aud24/fx` on the removed forms of every cell the probes report.
  - The two type-argument-list classes run in the same worktree: `Passed! - Failed: 0, Passed: 63`.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Closed in the second audit. The members it listed still hold: they are lines of the updated spec example `PairsThatALessThanAndALaterGreaterThanCouldJoinAreNotReported` and of the join class, which pass. |
| 2 | closed | Closed in the second audit. Unchanged. |
| 3 | closed | Every listed failing member (F1 to F7) has its own not-reported test in the span class. `FixAllKeepsPairsOfOneSpanInCollectionsQueriesAndArraySizes` removes exactly the three unrelated pairs next to F1 to F7, the list initializer, and the lambda body, and the verifier compiles the result. The holding members stay as follows. The list initializer and the lambda body in an argument are not reported (tested). `>>` is reported and the fix compiles (tested). The switch arms and declarators are now not reported: this is decision 13's accepted over-refusal, stated in the spec and tested. Named attribute arguments, anonymous-object members, and lambda parameter defaults are now in one span, so they are over-refused the same way. The spec's "outermost expression" is gone. The range is now stated by tokens, so the second container list (`GetOperatorRange`) no longer exists. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| – | – | – | – | – | – | None. | – |

### Class enumeration for the span (check 3, against finding #3's class)

The decision is which `<` and `>` a type argument list can span once every reported pair is gone. For a join, the tokens between the two operators may hold only balanced pairs and must lie within one statement or declaration. So a defect here would be two operators of different spans, by the new definition, that can still join. I traced the definition against that.

- **Different innermost pair:** then a `)`, `]`, or `}` of the one, or a `(`, `[`, or `{` of the other, stands unbalanced between the operators, so they cannot join.
- **Different holder:** a statement, member, accessor, or attribute ends with `;` or `}`, or the operators stand in different brackets.
- **The one exception, parenthesized-expression pairs:** these can disappear under Fix All. They are left out of the span, which only merges spans, so it can only refuse more.

So the definition can under-refuse only if the tree's bracket ownership and the token-level nesting disagree, and they do not: the node that owns a pair as its child tokens is always an ancestor of every token between them.

These cells were constructed and run (probe) along the axes holder × bracket owner. Every cell matched the definition:

| Cell | Holder / opener of `<` and of `>` | Observed | Verdict |
|---|---|---|---|
| Primary-constructor base arguments `class D() : B(S.a < (S.b), (S.c) > (S.d + 1))` | class / one argument list | not reported | holds (joins otherwise) |
| Constructor initializer `: base(a < (b), (c) > (d + 1))` | constructor / one argument list | not reported | holds |
| `F(a < (b), ((c) > (d + 1)))` and `F((a < (b)), (c) > (d + 1))` | parenthesized-expression pair skipped | not reported | holds |
| Tuple, and a tuple with a wrapped element; named arguments | one pair | not reported | holds |
| `for (var i = a < (b) ? 0 : 1; (c) > (d + 1); )`; object initializer `{ X = a < (b), Y = (c) > (d + 1) }`; switch-statement `case … when` labels | one holder and pair | not reported | over-refusal, the kind decision 13 accepts (rare) |
| Lambda block body `L(x => { return a < (b); }, (c) > (d + 1))` | return statement vs. expression statement | both reported; removed form compiles | holds |
| Parameter default vs. arrow body `bool M(bool x = A < (B2)) => (C) > (E + 1);` | parameter list `(` vs. none | both reported; compiles | holds |
| Two enum members | two members | both reported; compiles | holds |
| Property initializer vs. expression-bodied property | two members | both reported; compiles | holds |
| `e[a < (b) ? 0 : 1] == (c) > (d + 1)` | `[` vs. none | both reported; compiles | holds |
| Local function `bool G() => a < (b);` then `var q = (c) > (d + 1);` | two statements | both reported; compiles | holds |

The removed forms of every reported cell are `/tmp/aud24/fx/removed.cs`: `COMPILE-FIXTURE: 1 fixture(s) — 1 compiled`.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Holder of an operator (`GetSpanHolder`) | Ancestors of the operator token, up to the first `StatementSyntax`, `MemberDeclarationSyntax`, `AccessorDeclarationSyntax`, or `AttributeSyntax`, else the root | RH3002-004 condition 1 ("innermost statement, member or accessor declaration, or attribute") | Agree. The same four kinds. | ok |
| Innermost pair (`GetInnermostOpeningBracket`, `GetEnclosingOpeningBracket`) | Each ancestor's own child tokens, from the operator up to and including the holder, skipping `ParenthesizedExpressionSyntax`. It picks the last `(`, `[`, or `{` before the operator that is not closed by a later own `)`, `]`, or `}` before it. | RH3002-004 condition 2, the parenthesized-expression exclusion included | Agree. Pairs above the holder are not read. Equal holders share them, so this matches the spec's "innermost pair around the one" under condition 1. Child-token pairs are never nested inside one node, so one tracked opener is enough. Pinned on both sides: `K2([a < (b)], …)` and interpolations are different pairs; collections, argument lists, and the `orderby` clause share a pair; the lambda-body pair is not counted. | ok |
| Search region (`HasJoiningOperator`) | `bracketOwner.DescendantNodesAndSelf()`, filtered by equal holder and equal opener | The span definition | Agree. Every operator of the same pair is a descendant of the node that owns it. With no pair, every operator of the same holder is a descendant of the holder. | ok (cost: see *Hints*) |
| Opener and closer, and the token behind `>` | Unchanged since the second audit | – | – | ok (evidence reused) |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| The span of a `<` and a `>` | `rg "GetSpanHolder\|GetInnermostOpeningBracket\|GetEnclosingOpeningBracket\|GetOperatorRange" src tests`: only `RH3002TypeArgumentListUtilities`. `GetOperatorRange` is gone. `rg "StatementSyntax or MemberDeclarationSyntax" src` also finds `FluentChainCodeFixHelper.cs:80` (a chain anchor) and `ContinuationLineContributor.cs:95` (indentation), which make other decisions. | one owner. The second container list from the second audit is gone. `GetArguments` still lists argument lists, tuples, and attribute argument lists, but only for the first paragraph (argument joins). That paragraph is complete for the reported whole-expression positions: collection and initializer elements are no whole-expression position (`IsWholeExpressionPosition`). |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 15 not-reported tests in the span class (F1 to F7, initializer, lambda body, `&&`, declarators, switch arms on several lines, `when` and arm, receivers, the spec's over-refusal example) | No RH3002 diagnostic | Any diagnostic | `Verify(source)`, exact | adequate |
| The 7 reported tests (`>>`, if/else branches, two accessors, two fields, `K2([…], …)`, two interpolations, the lambda body) | Exactly the marked pairs are reported, and Fix All and the incremental fix write the fixed text | A refusal across a span boundary, or a different text | `Verify(source, fixed, count)`, which also runs Fix All in document, project, and solution | adequate. Each side of both span conditions and of the exclusion is pinned (FC-003). |
| `FixAllKeepsPairsOfOneSpanInCollectionsQueriesAndArraySizes` and `GetFixAllScenario` | Fix All removes exactly the unrelated pairs, keeps every pair of one span, and the result compiles | A removed refused pair, or a written tree that does not compile | batch verifier | adequate (FC-008, FC-017) |
| Join class: `PairsThatALessThanAndALaterGreaterThanCouldJoinAreNotReported` and `PairsOutsideTheJoinedRangeAreReportedAndFixed` | The spec's example blocks, verbatim, with explicit incremental and Fix All iteration counts | A report on a refused line, or a different end text | `Verify` (nullable annotations for `I? z`) and `Verify` with iteration counts | adequate |

## Visible output decided (check 10)

- **Not-reported cells:** these are the rare-class refusal of decisions 9, 12, 13, and 15. The change doc's *Decisions* records it ("The span of a `<` and a `>` stated by tokens"), and *Visible output changes* lists the receiver pairs that `main` reports and that are now refused (collection, `orderby`, `if`, declarators, switch arms).
- **Reported cells:** RH3002-002 (answers 2A and B2-1A) demands them, together with RH3002-004's span conditions. The lambda-body pair is demanded by RH3002-001 (answer 1A).
- **Rule page:** unchanged (decision 3).
- See *Hints* on how the refusal is classified.

## Failure classes dismissed

- **FC-010 to FC-014, FC-028, FC-029, FC-038 to FC-043:** no formatter phase, no unsupported shape, and the code fix is unchanged.
- **FC-018, FC-036, FC-024, FC-025:** no rename and no member rewrite.
- **FC-004, FC-005, FC-019 to FC-021:** the span reads tokens only through the node structure, never trivia. Trivia can hold no bracket token, and directive-condition expressions hold no `<` or `>`. The fix and the gap behind `>` are unchanged.
- **FC-006, FC-007, FC-008:** the refusal only removes reports. Every reported probe cell's removed form compiles, and the Fix All tests compile their results.
- **FC-009:** fix registration is unchanged.
- **FC-022, FC-023:** token texts are not read.
- **FC-026:** operators are ordered by `SpanStart`, and openers are compared as tokens of one tree, so identical tokens cannot be confused.
- **FC-027:** multi-line switch arms are tested, and nested brackets are probed (see the class enumeration).
- **FC-001, FC-002:** the qualifiers "innermost", "statement, member, accessor, attribute", and "parenthesized expression not counted" are explicit conditions (see *Guard scope*).
- **FC-003:** both sides of each condition are pinned.
- **FC-015:** one owner.
- **FC-016, FC-044:** the class was traced and probed. The span is a token check and models no parser result.
- **FC-017:** the assertions are exact and include Fix All and iteration counts.
- **FC-031:**
  - The summaries of `WouldJoinTypeArgumentListAcrossOperands`, `HasJoiningOperator`, and the three new methods describe the new code.
  - The inline comment in `HasJoiningOperator` describes the new code.
  - `IsUnnecessary`'s inline comment still holds.
- **FC-032:** the implementer ran the self-hosting RH3002/RH3003 rows on the final code. The later commits are handovers.
- **FC-033 to FC-035:** the tests were written from the spec before the code (20 before 21), and the members are the audit's own shapes.
- **FC-037:** no text-only claim.
- `rg` over the changed source and tests finds no `TODO`, no tracker number, and no commented-out code.

## Architecture findings

_None._ The repeated class of #1 and #3 is ended by a token-based span with one owner. No construct kind is named in the decision, and no probe cell found a member it misses.

## Hints

- **Cost of the search region.** When the innermost pair belongs to a statement (`if`, `while`, `for`, `foreach`, `using`, `lock`, `switch`, `do`), `bracketOwner.DescendantNodesAndSelf()` enumerates the whole statement, its body included. The guard runs for every pair that is, or starts, an operand of a `<`, before the content check. That includes common code such as `for (…; i < (n - 1); …) { … }` or `if ((a + b) < c) { … }`. Nested loops of this kind enumerate their bodies once per level. At `fa52f0f`, the range was the condition alone.
  - It is correct, because the holder filter drops every operator in the body.
  - Per reported pair, it costs less than the existing whole-root rewrite and re-parse (`ParsesAsWrittenWithoutParentheses`), so it is not a finding.
  - A cheap narrowing would be to enumerate only the nodes inside the pair's own span, for example `bracketOwner.DescendantNodes(TextSpan.FromBounds(opener.Span.End, <its closer>.SpanStart))`.
- **"Span" in two senses in one file.** The summary of `WouldJoinTypeArgumentListAcrossArguments` (lines 142 to 145, written earlier in this run) uses "span" for a run of arguments from an opening to a closing argument. This round gives "span" a defined meaning a few methods later. The test name `PairsOutsideTheJoinedRangeAreReportedAndFixed` keeps "Range", as the spec checker noted. Both are cosmetic.
- **How the refusal is classified (check 10).** The second audit's hint still applies, and now covers more shapes. Operand pairs that answers 2A and B2-1A say are reported are left unreported in declarators, switch arms, a `when` clause with its arm, `for` headers, and object initializers. So are the receiver pairs that `main` reports in those shapes. Decisions 13 to 15 take this as a rare-class refusal, and the PR *Review notes* are to name it. I count it as decided on that record. Read more strictly, it is an output question, not a defect.

## Follow-up candidates

_None new._ The middle-receiver safety-rail candidate in `00-lead.md` stands.
