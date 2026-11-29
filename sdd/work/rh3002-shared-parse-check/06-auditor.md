Role: auditor
Commit: 8421c9b665e9adaff76af6ec63e5382455c155ab
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict. My inputs were `00-lead.md`, the handovers 01 to 05, the specs, and the diff.

## Scope

- Head: `8421c9b665e9adaff76af6ec63e5382455c155ab`, which is the checkout. Base: `origin/main` = `git ls-remote origin refs/heads/main` = `9be4ad2b9c65d558c1822536c309e10a1c84c310`, and it is an ancestor of head.
- Full audit, first audit of the run.
- The diff matches the handovers: 3 production files (`RewriteParseUtilities.cs`, the RH3002 analyzer, the RH3002 code fix), 4 test files, and `sdd/work/`. `git diff cff9218..HEAD -- src tests` is empty, so the cleaner's Release build still holds (FC-032).
- Probes: file-based apps under `/tmp/claude-0/-home-user-Reihitsu/39540305-c286-59b6-8ef5-f98fa4af9354/scratchpad/{auditprobe,headprobe2,headprobe3}` reference head's `src/Reihitsu.Analyzer/Reihitsu.Analyzer.csproj`. `.../scratchpad/baseprobe` references a `git archive` of the base commit in `.../scratchpad/basetree`. Each probe runs the RH3002 analyzer through `CompilationWithAnalyzers`, Release.

## thoenissen/Reihitsu#1603

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs`, `ParsesAsWrittenWithoutParentheses` (`root.ReplaceNodes(...)`), reached from `OnSyntaxTree` | FC-016, FC-003 | – | PR-introduced | The veto builds the rewritten root with `root.ReplaceNodes`. That is Roslyn's `SyntaxReplacer`, a recursive `CSharpSyntaxRewriter`, and it recurses once per level from the root down to the pair. The run bounded `HaveSameTokensAndStructure` but put this recursion on the analyzer path. For a reported pair at the deep end of a shape the parser builds without recursion, Roslyn's stack guard throws `InsufficientExecutionStackException` out of the tree callback. The result is `AD0001`, which is a build error under warnings-as-errors. Because the callback now covers the whole tree (#877 item 2), the file also loses **every** RH3002 diagnostic, not just this one. Counterexample: `class C { int F(int x) => x; int M(int a) { var s = F((a)) + a + a + … /* 20000 terms */; return s; } }`. Head gives `RH3002=0`, and `AD0001` with a trace of `CSharpSyntaxRewriter.VisitBinaryExpression` ← `SyntaxReplacer.Replacer.Visit` (repeated) ← `StackGuard.EnsureSufficientExecutionStack`. Base gives `RH3002=1`, no `AD0001`. Members, traced with probes: **fails**: the pair at the deep end of a binary chain, 20000 and 100000 terms; the pair in the last branch of an `else if` chain, 20000 branches (`else { return (a); }`; base `RH3002=1`). **Holds**: the same pair after the chain, at 20000 and 100000 terms (the shape of `AS.ParenthesesInMemberWithDeepBinaryChainAreReported`); the pair at the deep end with 2000 to 12000 terms; the `else if` last branch with 2000 branches. The threshold lies between 12000 and 20000 levels on a thread-pool thread here. The run's crash-guard tests only cover the side where the pair stands outside the deep spine. | Refuse the class in the veto. When building or re-parsing the rewrite trips Roslyn's stack guard (`InsufficientExecutionStackException`), let the guards' decision stand for that pair. That keeps base output and nothing visible changes. The other choice is to withhold that one diagnostic. Either way the tree callback never throws. Add the two failing members as analyzer tests whose assertion checks the RH3002 ID (see #2). |
| 2 | medium | `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.cs`, `AssertAnalyzedWithinBoundAsync` as used by `ParenthesesInMemberWithDeepBinaryChainAreReported` | FC-017 | – | PR-introduced | The helper asserts only `diagnostics.Length`, the count of diagnostics of any ID. When the analyzer throws, `GetAnalyzerDiagnosticsAsync` returns the exception as one `AD0001` diagnostic. So the new crash-guard test (expected count 1) passes while RH3002 throws. I checked this with the helper's exact setup (`CSharpCompilation.Create` with no references, `(AnalyzerOptions)null`) on the deep-end shape of #1, and got `Length=1 Ids=AD0001`. The test only fails on a process-killing overflow, not on a caught stack-guard exception. The three depth-40 tests that use the helper expect 40, so a throw still fails them. | Make the helper assert the ID of every diagnostic (all `RH3002`), or assert that no `AD0001` is present, in addition to the count. |
| 3 | low | `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.GetTokensWithoutParentheses`, `<param name="decisions">` | FC-031 | – | PR-introduced | The comment says the decisions leave out "only the parentheses that are reported themselves, as a Fix All removes them". Since the veto, `decisions` holds the guards' decision. A pair the guards report can still be vetoed, and then it is neither reported nor removed by Fix All. The `ShouldReport` summary was updated to say "the guards report"; this parameter comment was not. | Say that the decisions are the guards' decisions, which the parse check can still overrule. |

### Visible output (check 10)
| Test (`DR` = `…DeclarationReadingTests`) | Expected value | Covered by |
|---|---|---|
| `DR.…InFirstForInitializerAreNotReported` (+ CRLF), `…AwaitedField…`, `…BehindComment…`, `…ReceiverOfAwaitedInvocation…`, `…StayWhenOtherPairsAreFixed` | no diagnostic on the pair after `await` in the first `for` initializer | RH3002-004, SHARED-DIAG-011 (unchanged) |
| `DR.ParenthesesAroundConditionalOutArgumentAreNotReported` | not reported | RH3002-004 (unchanged) |
| `DR.NestedParenthesesAroundAwaitOperandInFirstForInitializerKeepOnePair` | inner pair reported, outer stays; fix gives `await (task)` | RH3002-004 together with the general clause of RH3002-006's second bullet, as decision 11 reads it. The fixed text is the same under either choice of pair. I accept the reading. The bullet's example list ("as the receiver …, the target …, or the operand of a throw expression") does not name this position, see *Hints*. |
| `DR.…AreReportedAndFixed` (using resource, second initializer, incrementor, tuple elements, lambda body, `ref` conditional `out` argument), Fix All scenario | reported, and fixed to the text shown | RH3002-001, RH3002-008 (unchanged) |
| `…AnalyzerTests.ParenthesesIn…Generated…` (3) | not reported in generated code; reported in the unmarked type | SHARED-DIAG-001 (unchanged) |
| `AS.ParenthesesInMemberWithDeepBinaryChainAreReported` | 1 diagnostic | RH3002-001 |

No rule page changed.

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Veto: the removal parses as written (`ParsesAsWrittenWithoutParentheses`) | the pair, plus every nested pair that is already reported and `IsFixable`, rewritten with `CreateReplacement`. `ParsesAsWritten` then re-parses the smallest changed node and compares the innermost member | Fix All in the code fix (`ApplyFixAllAsync`: every reported fixable pair, same builder and lambda shape); the single fix (`ApplyCodeFixAsync`: the pair alone) | Nested pairs: identical, because the reverse document order decides the inner pairs first. Sibling pairs are not modelled. That stays with the guards' type-argument scanner (decision 4, unchanged; the skeptic's joint probe found 0 failures outside the `await`/`out` classes). The single fix removes less than the veto checks. In the vetoed class, removing the outer pair alone leaves `await (task)`, which parses, so the single fix is never less safe than the veto. | holds, except for the deep members of #1 |
| Guards' model of the nested pairs a Fix All removes (`GetTokensWithoutParentheses(…, decisions)`, RH3002-002 "after the pairs inside it that are reported themselves") | nested pairs whose **guard** decision is true | the veto's `reportedExpressions`, which is the final reported set | Differs only for a vetoed nested pair, and only toward under-reporting, because the veto has the last word. I found no member. The vetoed `await` pair stands directly behind the leading `await` of a first `for` initializer, and no enclosing pair can hold it without that initializer starting with `(`. The `out` class does not compile. | holds; see *Hints* and #3 |
| Which pairs the fix removes (`IsFixable`) | interior comment or directive (`SyntaxNodeUtilities.InteriorContainsCommentOrDirective`) | `RH3002…CodeFixProvider.TryGetFixableExpression` | same symbol | holds |
| Veto on a pair that is not fixable (RH3002-009/-010: still reported) | `CreateReplacement` drops the trivia of `(`, `)`, and the content's own leading and trailing trivia | the diagnostic must stay | I traced comments, `//` endings, and `#if`/`#else`/`#endif` split between interior leading trivia and the leading trivia of `)`. A dropped `#endif`/`#else` leaves the active branch running to the end of the file, so the token stream is unchanged and the result is `true`. `#region`, `#pragma`, `#line`, and `#nullable` add no tokens. | holds |
| Tree comparison (`HaveSameTokensAndStructure`, now iterative) | kind, child count, token kind, missing flag, and text; child nodes queued | the previous recursive version | Same conjunction in a different visiting order. Every mismatch still returns `false`. | holds |
| Set of analyzed pairs (`DescendantNodes(descendIntoTrivia: true)` in one tree callback) | every parenthesized expression, structured trivia included | the previous node action with the repeated-run check (`AnalysisContextExtensions.RegisterStructuredTriviaAction`) | Pinned by the two `…ReportedOnce` directive tests and the three generated-code tests. Each tree runs once, so no repeated run exists. | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| RH3002 replacement text | `rg -n "CreateReplacement\b" src` (RH3002 lines): only `RH3002…Analyzer.CreateReplacement`, called by the veto and by the fix's `ApplyCodeFixAsync`/`ApplyFixAllAsync`. Moved verbatim; only the summary gained a sentence | one owner |
| Pair is fixable | `IsFixable` (analyzer), wrapping `Reihitsu.Core.SyntaxNodeUtilities.InteriorContainsCommentOrDirective`. Fix and veto both call `IsFixable` | one owner |
| Rewrite parses as written | `rg -n "ParsesAsWritten\(" src`: `Reihitsu.Core.RewriteParseUtilities.ParsesAsWritten`. Callers are the RH3001, RH3005, RH3101, RH3105, and RH3201 fixes and the RH3002 analyzer | one owner |
| Tree comparison | `rg -n "HaveSameTokensAndStructure\|IsEquivalentTo\(" src`: `RewriteParseUtilities` only. The `IsEquivalentTo` uses in `SyntaxTriviaUtilities` and `TrailingWhitespaceWriter` compare trivia, which is another decision | one owner |
| Token merge on removal | `TokenSeparationUtilities.WouldMergeIntoOneToken`, unchanged (decision 5), called by `CreateReplacement` | unchanged |
| Parse question for RH3002 | the guards (`OpensDeclarationPosition`, `WouldLeaveCast`, `RH3002TypeArgumentListUtilities`, …) and the veto | two owners by decision 1/4. The veto has the last word on every reported pair; the guards keep the Fix All model and the choice of pair. Accepted design, not a finding |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DR.…NotReported` (5, + CRLF) | no RH3002 on the vetoed member | any diagnostic | `Verify(source)`, exact set | adequate |
| `DR.NestedParenthesesAroundAwaitOperandInFirstForInitializerKeepOnePair` | inner pair reported at `#0`, outer pair not; fix converges to `await (task)` | other location, two diagnostics, other fixed text | `Verify(src, fixed, …)` | adequate |
| `DR.…StayWhenOtherPairsAreFixed` | Fix All leaves the vetoed pair | the vetoed pair removed, or 3 diagnostics | `Verify(src, fixed, 2)` | adequate |
| `DR.…AreReportedAndFixed` (7) and the Fix All scenario | the other side of the position and prefix axes is still reported and fixed | missing diagnostic, other text | `Verify(src, fixed, …)` | adequate (FC-003 both sides) |
| `DR.ParenthesesAroundConditionalOutArgumentAreNotReported` | not reported, input does not compile | a diagnostic | `Verify` with `CompilerDiagnostics.None` | adequate |
| `AS.ParenthesesInMemberWithDeepBinaryChainAreReported` | the analyzer answers on a member deeper than the stack | a crash, or a wrong count | `AssertAnalyzedWithinBoundAsync` (count only) | **weak**: `AD0001` counts as 1 (#2), and only the shallow side is covered (#1) |
| `Core.ParsesAsWrittenReturnsTrue…DeepBinaryChain`, `…ReturnsFalse…GenericName…DeepBinaryChain`, `…ReturnsTrue…DeepElseIfChain` | `ParsesAsWritten` answers exactly on deep members, both sides | host abort, or the wrong boolean | direct `Assert.IsTrue`/`IsFalse` | adequate for Core. The rewritten root is built by the test, so the caller-side recursion of #1 is outside Core |
| `…AnalyzerTests.ParenthesesIn…Generated…` (3) | SHARED-DIAG-001 under the tree callback | a diagnostic in generated code; for `[GeneratedCode]`, also the missing diagnostic in the unmarked type | `Verify` | adequate |

### Failure classes dismissed
- FC-001, FC-002: covered under *Guard scope*. The veto's span is the pair plus its nested reported pairs, and Fix All's sibling interaction is unchanged guard territory.
- FC-004, FC-005, FC-019, FC-020, FC-021: the fix's text is unchanged, because `CreateReplacement` moved verbatim. The veto's trivia drop is never written, and its effect on the re-parse is traced under *Guard scope* (not-fixable row).
- FC-006, FC-022–FC-026: no new rewrite is written. The matrix *Tokens that touch once elastic trivia is removed* does not apply, because the builder only adds `SyntaxFactory.Space`, unchanged.
- FC-007: the nested test runs the verifier's iteration check, and a vetoed pair is never reported after a fix.
- FC-008: Fix All is pinned by the scenario and by `…StayWhenOtherPairsAreFixed`.
- FC-009: a withheld diagnostic offers no action.
- FC-010–FC-014, FC-028, FC-029: no formatter change.
- FC-015: see *Policy ownership*.
- FC-018, FC-036: no rename.
- FC-027: one nesting level deeper is tested. A multi-line `await`/`(` gap parses the same way.
- FC-030: the fix does not format.
- FC-033, FC-034: the CRLF variant is present, and the real `for` shape is used.
- FC-035: the tests (fd9c0ac) predate the implementation (5f66521).
- FC-037: no claim that a change is text-only.
- FC-038–FC-043: no unsupported shape.
- FC-044: the veto is the remedy (it reads the parser's result).
- Matrices: *Both sides of a removed token* and *Trivia in a gap* are dismissed as for FC-004. *Parents of the handled node* was applied as the position axis (first and second `for` initializer, incrementor, `using`, tuple elements, lambda body, statement start, `out` argument). *Picking the last element* and *Documentation-comment ownership* do not apply.

### Architecture findings
_None._ #1 is a recursive Roslyn rewriter on a new hot path, not two owners of one decision. The skeptic's finding (guards and `ParsesAsWritten`) is addressed by decision 1. What remains of it is under *Hints*.

### Hints
- The guards still model "which nested pairs a Fix All removes" from their own decisions (`GetTokensWithoutParentheses(…, decisions)`), while the veto and Fix All use the final reported set. These are two owners of one decision, and they diverge only for a vetoed nested pair. I found no member (see *Guard scope*), so this is not a finding.
- RH3002-006's second bullet lists example positions that do not include the operand of `await` in a first `for` initializer. Decision 11 reads the general clause as deciding it. If the lead wants the spec to name the position, that is spec wording only.
- RH3001, RH3005, RH3101, and RH3105 call `root.ReplaceNode` before `ParsesAsWritten`, and the RH3002 fix calls it too. On a node at the deep end of a 20000-level chain, Roslyn's rewriter stack guard throws inside these code fixes. That is pre-existing, and the guard catches it as an exception rather than killing the process (the skeptic saw the same for `this.N().N()…`). It is not the analyzer path of #1.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#877

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| – | | | | | | Item 1 shares #1, #2, and #3 above. Item 2's tree callback widens the effect of #1: one throw drops every RH3002 diagnostic of the file. The repair of #1 closes this too. | |

Item 2 (tree callback, local map, no static state): I found no other defect. Cancellation is checked once per pair. Diagnostics are reported in document order. Generated code is pinned by three tests. Item 3 (linked `CancellationTokenSource`): correct, and the limit is stated in the summary. Item 4 was dropped (decision 9). The departures from both issues' goals are recorded as decisions 4, 6, and 9 for the PR text.

### Guard scope
_N/A — item 2 adds no predicate; the set of analyzed pairs is in #1603's table._

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Running once per node inside structured trivia | `rg -n "RegisterStructuredTriviaAction" src`: owner `AnalysisContextExtensions`. RH3002 no longer uses it, and the other users are untouched | one owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `AssertAnalyzedWithinBoundAsync` (item 3) | bound trip cancels the abandoned analysis | analysis keeps running after the failed assertion | — (tooling) | the cancellation is correct; the count-only assertion is #2 |
| Existing depth-40 tests, `…ReportedOnce`, RH3002-006 tests | decisions are unchanged under one map per tree | a changed count or location | `Verify`, bound helper (40) | adequate |

### Failure classes dismissed
As for #1603. Concurrency: the callback keeps only local state (`EnableConcurrentExecution` is safe).

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## Whole run

- `scripts/lane-check.sh bug-fix`: `LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix`.
- Probe results (head vs base, analyzer only):

| Input | Head | Base |
|---|---|---|
| pair at the deep end of a binary chain, 2000 / 4000 / 6000 / 8000 / 12000 terms | RH3002=1 | – |
| same, 20000 terms | RH3002=0, AD0001 (`InsufficientExecutionStackException` in `SyntaxReplacer`) | RH3002=1 |
| same, 100000 terms | RH3002=0, AD0001 | – |
| pair after the chain, 20000 / 100000 terms | RH3002=1 | RH3002=1 (20000) |
| `return (a);` in the last branch of an `else if` chain, 2000 branches | RH3002=1 | – |
| same, 20000 branches | RH3002=0, AD0001 | RH3002=1 |
| the bound helper's setup on the 20000-term deep-end pair | `Length=1 Ids=AD0001` | – |

- I did not run the full suite. I trust the cleaner's build and the roles' focused runs.
