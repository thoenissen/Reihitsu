Role: auditor
Commit: 186f055e42a46184e30441ad9906026abc41a674
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head 186f055e42a46184e30441ad9906026abc41a674 on `claude/dreamy-knuth-bztiej`, and the working tree is clean at that SHA. `origin/main` is f487f27d9a2684c3c4de9d737c994c40810cfc2e and is an ancestor of head (`git merge-base --is-ancestor`). The diff matches the handovers. Production changes are `LineBreakListRewriter.HasElementSplitSignal` (06), `AttributeTargetUtilities.MergeAttributeListGroup`/`BuildMergedList` (09, 10), the specs and change doc (02, 04, 08, 12), and the tests (05, 07). `scripts/lane-check.sh behavior-change --base f487f27` gives "confirmed".

Evidence: fixtures under `/tmp/aud_fx/...`, outside the repository. I ran `scripts/format.sh` twice on head and twice on a `main` worktree (`/tmp/aud_main`), under LF and CRLF. The CRLF outputs with their CRs removed equal the LF outputs, and every second pass on head changes nothing. I used `scripts/compile-fixture.sh` and `scripts/apply-fix.sh RH5524`, and ran one focused test: `LongExpressionCostTests.ArgumentListsNestedAroundAnAttributedLambda...`, which passes.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs` `HasElementSplitSignal` (line 612) against FMT-BREAK-012, FMT-BREAK-062 (lambda paragraph, last sentence) and the change doc's *Unchanged* bullet "The attribute list of a lambda itself ... this change does not decide the line break behind it" | FC-002 | – | undecided output | The predicate ignores **every** line break `AttributeTargetFormattingRewriter` joins inside an element. The requirement covers only the line break "behind a parameter's attribute lists". The rewriter also joins the lambda's **own** attribute list when its target is `param:` or `typevar:` (`AttributeTargetFormattingShared.UsesParameterLayout` → `SingleLine`). So the change alters an output that FMT-BREAK-062 and the change doc say it does not decide. FMT-BREAK-012, as written, still demands the old output for it. Counterexample, compiling (CS0657 warning only), `/tmp/aud_fx/m4/P7.cs`: `M([param: A]⏎    (int a) => a, y);`. `main` gives `M([param: A] (int a) => a,⏎  y);`, which is what FMT-BREAK-012 demands: that join is not among those that do not count, so the element spans lines. Head gives `M([param: A] (int a) => a, y);`. The output is stable under LF and CRLF and loses nothing. Class, all members traced. **Fail** (one line on head, wrapped on `main`): own-list target `param:`; target `typevar:`; a lambda with an explicit return type, `M([param: A]⏎int (int a) => a, y)`; the lambda as a later argument (seen in a fixture with an unrelated type error; the formatter only parses). **Hold** (wrapped on both): own list with no target, `return:`, `method:`, and an unknown specifier `foo:`. **Hold, already one line on `main`**: an index list, `this[[param: A]⏎(int a) => a, y]` (FMT-BREAK-014 judges the element as the phase leaves it). This is a rare class: the compiler ignores these attributes and warns. | Do not add code for this class. The lead decides whether answer 1A's reason covers it: the formatter joins the list onto the lambda's line, so nothing is left that wraps the list, and the index list already behaves this way. If it does, the spec author states the join by its cause in FMT-BREAK-012/FMT-BREAK-062: every line break FMT-BREAK-027's placement removes behind a list it keeps on its owner's line, including a lambda's own `param:`/`typevar:` list. The spec author also corrects the change doc's *Unchanged* bullet and *Visible output changes*. If it does not, ask it as an output question. |
| 2 | low | `src/Reihitsu.Core/AttributeTargetUtilities.cs:329`, inline comment in `BuildMergedList` | FC-031 | – | PR-introduced | The comment says "the same allowlist as for the joined tokens below applies". When the cleaner extracted `BuildMergedList` (e736c65), that allowlist ended up in another method above it (`MergeAttributeListGroup`, line 262). "below" now points nowhere. Comment only; it cannot reach compiled behavior. | Name the referent instead of its position, for example "as for the tokens `MergeAttributeListGroup` joins". |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A list element spans lines after this pass (FMT-BREAK-012/062), `HasElementSplitSignal` | The leading trivia of the element's first token, then the whole element after a trial `AttributeTargetFormattingRewriter.Visit` (only when it holds an `AttributeListSyntax`) and the chain layout (`IsMultiLineAfterLaterJoins`) | (a) The real `AttributeTargetFormattingRewriter` later in the same pass (`TryApplyPlacementToList`, `SingleLine` placement, refused across a comment or directive). (b) The spec's qualifier "behind a parameter's attribute lists" | (a) Agrees: the same rewriter type and the same placement modes. The comment, `/** */`, `#if`, and `#pragma` gaps stay multi-line in both. (b) Disagrees: the predicate's span is every `SingleLine` join, including a lambda's own `param:`/`typevar:` list | Finding 1 |
| Index list and indexer parameter list judgment (`CanSafelyCollapseBracketedArguments`, line 838), unchanged | The same `IsMultiLineAfterLaterJoins` | `HasElementSplitSignal` | Agree now (one predicate). On `main` the two disagreed on the attribute join | ok |
| Merged list's `]` loses its leading trivia (`BuildMergedList`, FMT-STRUCT-029) | The leading trivia of the first list's `]` only, allowlist of whitespace and end-of-line | (a) The joined-token allowlist in `MergeAttributeListGroup` (the same trivia kinds, plus `StartsLine == false`). (b) `CanMergeAttributeListGroup` → `GroupInteriorContainsCommentOrDirective`, whose span (first list's start to last list's full end) includes that `]`'s leading trivia | (a) Same kinds. `StartsLine` is omitted correctly: the merge strips the trailing trivia of every merged attribute, so the `]` cannot start a line. (b) A comment or directive there already refuses the merge, so the allowlist is a second wall, not a gap | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| "Element spans lines once this line-break pass is done" | `rg -n "IsMultiLineAfter\w*\(\|HasElementSplitSignal" src`: `LineBreakListRewriter.IsMultiLineAfterLaterJoins` (now used by `HasElementSplitSignal`, the bracketed index list, and indexer parameters), `IsMultiLineAfterAttributeFormatting` (angle-bracket lists), and `IsMultiLineAfterChainLayout` (a building block). `rg -l "new AttributeTargetFormattingRewriter"` finds only `LineBreakListRewriter` and `LineBreakPhase` | The run reduces three judgments to two. The remaining split (angle-bracket lists without the chain layout) predates the run and is filed as thoenissen/Reihitsu#2149. Not a finding |
| The merged list's `]` follows its last attribute (FMT-STRUCT-029, "on every owner") | `rg -n "MergeAttributeListGroup\(\|MergeAttributeLists\("`: one implementation, `AttributeTargetUtilities.BuildMergedList`. Callers are `AttributeListMergeTransform` (None), `AttributeTargetFormattingRewriter.ShapeAccessorAttributeLists` (SpacedBehindList), and `TargetAttributeListShapeCodeFixProviderBase` (Spaced). `rg "WithCloseBracketToken"` finds only unrelated collection and list-pattern rewrites | One owner. The RH5524 fix output for `[A⏎           ] [B] int x` is `[A, B] int x, int y` on both `main` and head (`/tmp/aud_fx/rh5524`, LF and CRLF), so no code-fix result changes |
| Whitespace and end-of-line allowlist for tokens the merge pulls onto a line | `AttributeTargetUtilities.cs:262-266` and `:329-331`, two inline copies of one lambda, the second commented as "the same allowlist" | Identical text in one class; see Hints |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ParameterAttributeJoinInsideListTests` (34 tests: spec examples 1–4, the reported input, every parameter-list kind, the lambda's surrounding lists, the trivia-in-gap cells, and the inside-the-list boundary cells) | Exact one-pass output of FMT-BREAK-062 and its boundary | Any wrap or join that differs from the expected text, under LF or CRLF; a second pass that changes the output; a phase that is not stable alone | `AssertRuleResult` (exact first pass, exact second pass, `PhaseStabilityCheck`, both line endings) | Adequate. The 28 cells whose output the run changes failed on `main` (05); the cells it leaves unchanged pass there as characterization |
| Seven renamed `AttributeListStructuralFinalOutputTests` and `ListElementAttributeLayoutSinglePassTests.ParameterListWithSplitAttributeListsReturnsToOneLine` | Exact one-line output of FMT-STRUCT-029 and FMT-BREAK-062 | The same | `AssertRuleResult`. `...FirstMergedListLeavesTheParameterListOnOneLine` moved from a hand-written two-pass, substring-based check to an exact first-pass check | Stronger than before; adequate |
| `...LeavesEveryParameterListKindOnOneLine`, `...WithoutIndentationOrInFrontOfALaterClosingBracket...`, `WhitespaceInFrontOfTheClosingBracket...RemovedInOnePass`, `...IndexerParameterOrTypeParameterIsJoined` | The merged `]` follows its last attribute after one pass, on every owner | `[A, B   ]` in the first pass | `AssertRuleResult` (exact first pass) | Adequate; three of them failed before cbf06a6 (07, 09) |
| RH5101, RH5110, RH5111 `VerifyFix...` (LF, CRLF) | The code fix's formatted node gets the one-line list (FC-028, through `FormatNodeInDocumentAsync`) | The wrapped list in the fix result | `VerifyCodeFixWithEndOfLine` (diagnostic, single-application text, iteration) | Adequate |
| `LongExpressionCostTests.ArgumentListsNestedAroundAnAttributedLambda...` | The attributed nesting costs ≤ 4× a control of the same size and the same output lines | `main`: memory 5.4×, time 9.9× (05). Both bounds must hold, and time alone exceeds its bound by a wide margin | `AssertCostComparableToControl` (alternating samples, minimum of each, CPU-or-wall-clock minimum, LF and CRLF) | Adequate. My CLI timing at depth 800: head attributed 3.5 s against control 2.5 s (each including about 1.5 s start-up); `main` attributed 50.6 s |

## Failure classes dismissed

- FC-001: the new guard is wider than its requirement, not narrower; see finding 1 (FC-002).
- FC-003: both sides are tested: the line break removed and kept, a blank line, `]` at column 0 and indented, and whitespace only.
- FC-005: `#if true`, `#if false`, and `#pragma` in the gap are tested separately from the comments.
- FC-006, FC-022–FC-026, FC-036, FC-045: no token is rewritten or reordered beyond the existing merge, there is no rename, and no type is read.
- FC-007, FC-008, FC-009, FC-018, FC-030: no code-fix provider changed. The RH5524 merge result is unchanged on my fixture, and Fix All is untouched.
- FC-010, FC-011, FC-012: every probe is stable on the second pass under LF and CRLF (`/tmp/aud_fx/fmt*`, `m2*`, `m4*`, `m5*`). No loop was added. No later rewriter in `LineBreakPhase.CreateRewriters` re-splits an element that `IsMultiLineAfterLaterJoins` reads as one line, other than those it already modelled before the run.
- FC-013, FC-014: RH5102, RH5109, and RH5307 report neither layout (03). No new rule.
- FC-004, FC-019, FC-020, FC-021: comments, `/** */`, `#if` with disabled text, `#pragma`, and a directive between two lists in the joined gap are tested and keep their line break. The `]` cleanup drops only whitespace and end-of-line trivia, and `CanMergeAttributeListGroup` already refuses comments and directives there.
- FC-015, FC-016: see *Policy ownership*. Sibling owners and positions (later parameter, `params`, `this`, default value, primary constructors, operator, abstract, interface, partial) are tested.
- FC-017: see *Assertion adequacy*.
- FC-027: parents traced: invocation, `new T()`, `new()`, constructor initializer, primary-constructor base, index list, nested lambda body, variable initializer, and interpolation hole (`$"{N(([A]⏎int a) => a, 1)}"` → one line, stable). A block-bodied lambda stays wrapped (`LineBreakBlockRewriter` runs first). The attribute argument list cannot hold the shape (03).
- FC-028: no detached caller passes such a node (03, 05). The document-scoped path is covered by the three code-fix tests.
- FC-031: finding 2. The summaries of `HasElementSplitSignal`, `IsMultiLineAfterLaterJoins`, and `MergeAttributeListGroup` describe the new code. The `HasElementSplitSignal` remark "behind a parameter's attribute list" is as narrow as the spec, and finding 1 decides which of the two is widened.
- FC-032: the implementer re-ran the analyzer project after both production commits (06, 09); the cleaner's later change is a form-only extraction.
- FC-033, FC-034, FC-035: the reported input is tested verbatim (`ReportedInputReturnsToOneLine`). Expected values come from the spec examples and the answers, not from patched code. Both line endings are checked.
- FC-037: no text-only claim is made.
- FC-038–FC-043: no shape is declared, and the precheck is untouched.
- FC-044: the guard runs the real rewriter on the element instead of modelling it.
- FC-046: see the cost test row. The extra `DescendantNodes` scan and attribute visit per element are linear in the element and keep the pre-existing per-level growth; `main` was about 14 times slower on this axis.
- *Documentation-comment ownership* and *Tokens that touch once elastic trivia is removed* matrices: no declaration, first token, or modifier moves, and no node is built with elastic trivia that the change touches.

## Architecture findings

_None_ attributable to the run. Finding 1 is a scope mismatch between one predicate and its requirement text. The structural split it sits on (three, now two, judgments of "element spans lines", and the restatements in FMT-BREAK-012/014/058/061/062) is already filed as thoenissen/Reihitsu#2149 and thoenissen/Reihitsu#2146, which the triage put after this run.

## Hints

- `AttributeTargetUtilities.cs` now holds the whitespace and end-of-line allowlist twice as inline lambdas (lines 262–266 and 329–331). The texts are identical and the second points at the first, so parity holds today. A private predicate would keep the two from drifting. This is not a finding.
- Uncertain: the merge fix exists because whitespace in the leading trivia of a token that does not start a line (`[A, B      ]`) survived the spacing phase's first pass (FMT-SPACE-004). The run fixes the producer, which is legitimate. I did not trace why the spacing phase needs a second pass for such trivia, so I cannot tell whether other producers can leave it.

## Follow-up candidates

_None_ beyond those already in `00-lead.md`: extend thoenissen/Reihitsu#2149 and thoenissen/Reihitsu#2146, and the pre-existing superlinear cost of argument lists nested in lambda bodies.
