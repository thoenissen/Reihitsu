Role: auditor
Commit: c87ef21a6f766e86d48d15b3cabf3c16289bce39
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

This audit covers only the change made for finding #4 (`17-auditor.md`): head c87ef21 against the previously audited commit 6925f21. It follows the architecture route in `00-lead.md`, Decisions 15 to 19, and handovers 18 to 25. The merge of `origin/main` at f9d0171 is not audited; only the run's own files are.

The change did not grow into an unrelated surface. Against the merged main, the run's diff is still these seven files plus `sdd/work/`:

- the RH3004 code fix;
- two RH3004 test classes;
- `sdd/specs/analyzer/RH3004.md`;
- `requirement-ids.txt`;
- the change doc;
- the rule page.

In this delta:

- the code fix swapped `IsOperandOfUserDefinedOperatorAsync` for `BindsAsBeforeWithLambdaAsync`;
- the operand test class changed;
- RH3004-012 and RH3004-003 changed, and RH3004-013 was added;
- the change doc gained entries 6 to 9;
- the rule page gained `using System;`.

State checks:

- The checkout is c87ef21. No tracked file is modified.
- `git ls-remote origin refs/heads/main` gives 1cff47b916ac26b2b22b072d46e87634cba61e63, which is an ancestor of HEAD (merged at f9d0171).
- `scripts/lane-check.sh behavior-change`: confirmed.
- `git diff --stat 1cff47b HEAD` matches handovers 18 to 25.

I trust the cleaner's Release build (24) and the focused runs in 19, 20, and 22. I re-ran no test.

Evidence, all on the head tree unless noted:

- `/tmp/aud26/pos`, `/tmp/aud26/scope`, `/tmp/aud26/conv`, `/tmp/aud26/noconv`, `/tmp/aud26/class`, `/tmp/aud26/blk`: `scripts/compile-fixture.sh`, then `scripts/apply-fix.sh RH3004`, under LF and CRLF.
- `/tmp/aud26/class` was also run on a worktree at `origin/main` 1cff47b, since removed.
- `/tmp/aud26/probe`: a `dotnet run` console project, net11.0. It references the Release `Reihitsu.Core.dll`, whose Core sources match the head. It calls `RewriteBindingUtilities` directly and dumps the `IOperation` trees.
- `/tmp/aud26/cost`: timings at head and on a worktree at 6925f21, since removed.

### Previous findings

| # | Status | Why |
|---|---|---|
| 4 | closed | Every member #4 listed now gets no fix: `checked`, `unchecked`, collection-expression element, tuple element, switch-expression arm, and conditional branch. `EachOperandOfAUserDefinedOperatorThatTheLambdaWouldRebindIsReportedWithoutACodeFix` pins them, one `DataRow` each (g to l), next to the spec block test. The members #4 said hold still hold: the cast stop (`SpecExampleCodeThatTheLambdaBindsAsBeforeKeepsTheFix`), and the built-in delegate `+` behind `( )` and `!` (`OperandBehindParenthesesOrNullForgivingOfTheBuiltInDelegateOperatorKeepsTheFix`, `UserDefinedOperatorOfAnOuterBinaryExpressionKeepsTheFix`). The guard now reads the compiler's binding of the replaced code, so it no longer depends on a list of nodes. Finding #5 below is a different mechanism; see its `Repeats` column. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | high | `sdd/specs/analyzer/RH3004.md` RH3004-013: the normative sentences "Code that already has an error there … the fix is offered. That does not hold where the anonymous method converts to no type in its position — its target type does not bind … or is not a delegate type (CS1660)", and the `Why:` sentence "once the type binds, the fix is offered as everywhere else"; change doc `sdd/changes/2026-12/rh3004-parenthesizes-operands.md`, entry 9 and the decision paragraph | FC-002, FC-016, FC-044 | – | PR-introduced (main offers the fix for every member) | The shared check withholds the fix wherever the compiler reports no conversion for the replacement (`RewriteBindingUtilities.BindsAsBefore`: `replacedModel.GetConversion(replacedExpression).Exists == false`). Roslyn reports no conversion for an anonymous function not only where the target type does not bind (CS0246) or is not a delegate type (CS1660). It also reports none where the body or the signature has any error. In those members the target binds, and the lambda leaves exactly the same error. RH3004-013 says the fix is offered there. The code withholds it, and the change doc does not list the change from main. See *Finding 5 in detail*. | Refuse this class by its cause, as Decision 18 does for one of its members. State it in RH3004-013 by the compiler's result, "the compiler reports no conversion for the anonymous method in its position", not by a list of target-type conditions, and give its members only as examples. Correct the `Why:` sentence. Extend change-doc entry 9 with the members, or replace its two lines with the class. Add a test for a body error, the shape a user meets while editing, beside the CS0246 and CS1660 tests. No production change. The owner re-derives the wording. |
| 6 | low | `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs`, line 17: `using Reihitsu.Analyzer.Core;` | – | – | PR-introduced | The run added this `using` for `ValueTransparencyUtilities` in repair round 1. This delta removed the only use. No type of namespace `Reihitsu.Analyzer.Core` is referenced in the file now: I checked all 49 type names declared in that namespace in `src/Reihitsu.Analyzer`, and no other project declares the namespace. `origin/main` does not have this `using`. The CodeFixes project does not enforce IDE0005, so the build stays warning-free. | Remove the `using`. |
| 7 | low | `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxOperandTests.cs`, class summary (changed in this delta) | FC-031 | – | PR-introduced | The summary still limits the class to "an anonymous method that is the operand of a cast, a binary operator, or the null-forgiving operator". The class now also holds RH3004-013 tests whose anonymous method is no operand: invocation, object-creation, and indexer arguments, a collection-initializer element, the Fix All call `T(…, …)`, and the CS0246 and CS1660 declarations. | Widen the summary to the requirement the class now covers, or move the non-operand RH3004-013 tests into a class of their own. |

### Finding 5 in detail

**Mechanism.** The `/tmp/aud26/probe` output shows that `SemanticModel.GetConversion(anonymousMethod).Exists` is `false` for every input below, and so is the conversion of the lambda. The error counts that `CountErrors` compares are equal. Examples: 1 against 1 for the return-type mismatch, and 2 against 2 for the body errors. So the only reason the fix is withheld is the absolute conversion check. For `Func<int, int> f = delegate (int x) { return y; };`, both operation trees are `DelegateCreation(Func<int,int>) → AnonymousFunction → … → Conversion(exists=False) → Invalid(y)`.

**Members.** Each member is one fixture, LF and CRLF.

| Member | Input | Compiler errors | `origin/main` 1cff47b | Head c87ef21 | RH3004-013 as written |
|---|---|---|---|---|---|
| error in the body, expression-body path | `Func<int, int> f = delegate (int x) { return y; };` | CS0103 | fixed: `Func<int, int> f = (int x) => y;` (same error) | no fix offered | offered (same error); fails |
| error in the body, block-body path | `Action<int> f = delegate (int x) { Foo(x); };` | CS0103 | fixed | no fix offered | offered; fails |
| return type does not match | `Func<string> f = delegate () { return 1; };` | CS0029, CS1662 | fixed | no fix offered | offered; fails |
| parameter count does not match | `Func<int> f = delegate (int x) { return 1; };` | CS1593 | fixed: `Func<int> f = (int x) => 1;` | no fix offered | offered; fails |
| parameter types do not match | `Func<string, int> f = delegate (int x) { return 1; };` | CS1661, CS1678 | fixed | no fix offered | offered; fails |
| no natural type | `object f = delegate (int x) { return null; };` | CS8917 | fixed: `object f = (int x) => null;` | no fix offered | offered (the target `object` binds); fails |
| target type does not bind | `Func<int, int> a = delegate…` without `using System;` | CS0246 | fixed | no fix offered | withheld; holds (tested) |
| target is not a delegate type | `int b = delegate…`; `dynamic f = delegate…` | CS1660 | fixed | no fix offered | withheld; holds (`int` tested) |
| argument of an unresolved method | `Undefined(delegate (int x) { return x; });` | CS0103 | fixed | fixed | offered; holds |
| ambiguous user-defined operator | `d + delegate () { return 1; }` with two delegate overloads | CS9342 | no fix | fixed, same error | offered; holds (tested) |

**Why this is a finding.** Every member is code that does not compile, so withholding is the safe side, and Decision 18's reason covers it: rare, and nothing visible is in question. But RH3004-013 limits the withheld class to the two target-type conditions. Its `Why:` says the fix is offered once the type binds. The change doc's *Visible output changes* lists only CS0246 and CS1660. So the spec states the opposite of the code for six members, and the PR would ship an undocumented change of a code-fix result from main. The shape a user is most likely to meet is the first one: an anonymous method whose body calls a method that is not written yet.

**Why I did not suggest a code change.** Decision 18 chose to keep the shared owner's absolute check. A relative check would change RH3106 as well. Stating the class by the compiler's result keeps the spec in line with that one owner. It also ends the list, which missed six members.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The fix is withheld where the lambda changes what the code binds to (`BindsAsBeforeWithLambdaAsync` → `RewriteBindingUtilities.BindsAsBeforeWithSameConvertedType`) | The binding root: the innermost statement other than a block, the initializer, the expression body, the constructor initializer, or the primary-constructor base type. It is taken around the outermost anonymous function that encloses the anonymous method, or around the anonymous method itself. That node is re-bound with the replacement. Symbols are compared along the path from the anonymous method to the root. Errors are counted on the path and in the replacement's content. | The compiler's binding of the code the fix writes. `ApplyCodeFixAsync` (line 167) and the check (line 604) build the replacement with the same `CreateReplacementExpression(…, CreateLambdaExpression(…))`, so the check sees the node that is written, pair included. The formatter then changes only layout. | Agree on compiling code. Probed positions that keep the fix: field, property, and field-like event initializers; an expression-bodied property, accessor, and conversion operator; a constructor initializer; a primary-constructor base; a local-function expression body; a top-level statement; a nested anonymous method; `Task.Run`; generic inference; `Enumerable` LINQ; a collection expression; a `switch` statement; a `for` initializer. Pattern, `catch … when`, switch-arm, `out var`, `foreach`, and `using var` scopes; an anonymous method inside a lambda passed to an overloaded call; a query clause; a static local function. 54 arms in all, every one fixed. The one intended refusal is `IQueryable.Where(delegate…)`, which now gets no fix. | holds |
| Converted type stays the same | `GetTypeInfo(…).ConvertedType` of the anonymous method and of the replacement | The target type | Agree. `object`, `Delegate`, `MulticastDelegate`, `ICloneable`, `Func<int, int>`, and `Func<long>` for a body returning `int` are all fixed. `dynamic` (CS1660) is withheld. | holds |
| Code that already has no conversion | The absolute check `GetConversion(replacement).Exists == false` in the shared owner | RH3004-013's sentences on code that already has an error | Disagree. The check withholds every input where the compiler reports no conversion. The spec withholds only where the target does not bind or is not a delegate type. | finding #5 |
| Fix All decides on the code the earlier fixes produce | `DocumentOrderFixAllProvider.ApplyPassAsync` registers each fix again on the current document. `GetDiagnosticsWithOfferedFixAsync` keeps only the diagnostics whose fix is offered on the starting document. | SHARED-FIX-002 and RH3004-013's Fix All sentence | Agree | holds (`SpecExampleFixAllRewritesOnlyTheAnonymousMethodsThatKeepTheBindingOneAfterAnother`, `FixAllRewritesBothAnonymousMethodsOfACallThatKeepsTheBindingTogether`) |
| The lambda gets a pair (`IsWrittenInParentheses`) | The direct parent: a cast, a binary expression, or `!` | The same predicate in `GetExpressionBody`, `CreateLambdaExpression`, and `CreateReplacementExpression` | Agree | unchanged since `17-auditor.md` |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether code binds as before when an expression is replaced | `rg -n "RewriteBindingUtilities\." src`: the RH3106 analyzer (lines 73 and 86), the RH3106 fix (line 63), and the RH3004 fix (line 606). The only owner is `Reihitsu.Core/RewriteBindingUtilities`. `rg -n "TryGetSpeculativeSemanticModel\|GetSpeculative" src` also finds `SpeculativeRebindingHelper` (RH3101 and RH3105, which decide whether a member access binds the same symbol), RH3005 (a swapped comparison), and the RH3106 element type of an implicit array. Each of these decides a different policy. | one owner |
| A user-defined operator withholds the RH3004 fix | `rg -n "UserDefinedOperator" src`: no hits. The walk and its SHARED-DIAG-005 reference are gone from the code, the spec, and `Uses`. | removed, as Decision 15 asks |
| Walk through value-transparent wrappers | RH3004 no longer calls `ValueTransparencyUtilities`. Only the dead `using` is left (finding #6). | one owner (RH1001 and others) |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExampleOperandOfAUserDefinedOperatorThatTheLambdaWouldRebindIsReportedWithoutACodeFix` | No action for any of the 11 diagnostics of RH3004-013 example 1 | An action for any one of them | `VerifyNoCodeFixIsOffered` (checks every reported diagnostic) | adequate |
| `EachOperandOfAUserDefinedOperatorThatTheLambdaWouldRebindIsReportedWithoutACodeFix` (11 rows) | The same, one member per row, so a member cannot hide behind another | An action for the row's diagnostic | `VerifyNoCodeFixIsOffered` | adequate. Seven rows failed before the change (`19-test-implementer.md`). |
| `SpecExampleArgumentWhoseOverloadsTakeAnExpressionTreeIsReportedWithoutACodeFix`, `EachArgumentWhoseOverloadsTakeAnExpressionTreeIsReportedWithoutACodeFix` | `N` (CS0121), `O`, and `new P` (rebinding) get no fix | An action is offered | `VerifyNoCodeFixIsOffered` | adequate |
| `IndexerArgumentAndCollectionInitializerElementWhoseMembersTakeAnExpressionTreeAreReportedWithoutACodeFix` and its other side `IndexerArgumentCollectionInitializerElementAndConstructorArgumentThatBindAsBeforeKeepTheFix` | The indexer and `Add` member kinds withhold the fix with an expression-tree overload and keep it without one | An action is offered, or the fix is withheld or gives other text | `VerifyNoCodeFixIsOffered` / `Verify` (exact text, iterative and Fix All) | adequate (FC-003 on both sides) |
| `LeftOperandOfAUserDefinedOperatorThatTheLambdaBindsAsBeforeKeepsTheFix`, `SpecExampleCodeThatTheLambdaBindsAsBeforeKeepsTheFix` | A user-defined operator without an expression-tree candidate, a cast stop, and a single-overload argument keep the fix, with the exact pair | No fix, or a missing or extra pair | `Verify` | adequate |
| `SpecExampleOperandOfAnAmbiguousUserDefinedOperatorKeepsTheFixAndTheError` | The fix is offered, and CS9342 stays at the same operator | No fix; the error disappears or moves | `Verify` with `MarkupMode.Allow` on the fixed and batch-fixed state, so CS9342 is an expected diagnostic of the result | adequate |
| `SpecExampleFixAllRewritesOnlyTheAnonymousMethodsThatKeepTheBindingOneAfterAnother` | Exactly one incremental and one Fix All iteration. The second anonymous method stays reported. | A second iteration, i.e. a fix offered for the second one, or Fix All writing `T(() => 1, () => 2)` | `Verify` with fixed iteration counts and the remaining diagnostic in the markup | adequate (FC-008) |
| `FixAllRewritesBothAnonymousMethodsOfACallThatKeepsTheBindingTogether` | Both anonymous methods are rewritten where the call keeps its binding | Either one is withheld | `Verify` | adequate (other side) |
| `SpecExampleAnonymousMethodWhoseTargetTypeDoesNotBindIsReportedWithoutACodeFix`, `SpecExampleAnonymousMethodWhoseTargetTypeIsNotADelegateTypeIsReportedWithoutACodeFix` | No fix for CS0246 or CS1660 | An action is offered | `VerifyNoCodeFixIsOffered` with the compiler error marked | adequate. Both failed at 27b891c (`22-test-implementer.md`). |
| The members of finding #5 | — | — | none | untested (finding #5) |

**Check 10.** Every expected value added or changed in this delta is decided:

- `e + (() => 1)`, `(() => 1) + d`, and `d + (() => 1)` with CS9342: Decision 16, the answered pattern of 1A.
- `r[() => 1]`, `new R { () => 2 }`, `new R(() => 3)`, and `Q(() => 1)`: RH3004-003 as on `main`.
- `T(() => 1, delegate () { return 2; })`: change-doc entry 8, Decision 15, a rare class.
- Every withheld member: Decisions 15 and 18, a rare class.
- The rule page: Decision 18. Only `using System;` was added, and the page states nothing new.

The members of finding #5 have no test. Their output, no fix, is undocumented, not undecided. Decision 18's reason covers them once the spec states them.

## Failure classes dismissed

- **FC-001:** the guard re-binds the whole code that decides how the anonymous method binds (*Guard scope*, first row). There is no narrower span left over.
- **FC-003:** both sides are tested for operators, arguments, indexers and `Add`, Fix All, and code with an error (CS9342 kept against CS0246 and CS1660 withheld). The missing members are finding #5.
- **FC-004, FC-005, FC-019 to FC-021:** the delta decides only whether the fix is offered. The replacement and its trivia are built as before, and the trivia and directive tests still pass (24: 282 RH3004 tests).
- **FC-006:** decided by the compiler on the replaced code. 54 probe arms in common positions are fixed and compile (`apply-fix.sh` reports no `invalid-result`).
- **FC-007, FC-009:** the check runs at registration on the node that `ApplyCodeFixAsync` writes. Every probe converged in one iteration per anonymous method.
- **FC-008:** see *Assertion adequacy*.
- **FC-010 to FC-014, FC-028, FC-029:** no formatter and no analyzer change.
- **FC-015:** see *Policy ownership*.
- **FC-016:** the class of #4 is closed by its cause. The remaining enumeration miss is in the spec's text (#5).
- **FC-017:** see *Assertion adequacy*.
- **FC-018, FC-036:** no rename.
- **FC-022 to FC-026:** the delta does not touch body text, literals, identifiers, modifiers, member kinds, or span mapping.
- **FC-027:** the matrix *Parents of the handled node* was probed across member kinds, statement kinds, nesting in lambdas, and scopes (*Guard scope*).
- **FC-030:** the formatting target is the same node as before.
- **FC-031:** `BindsAsBeforeWithLambdaAsync`'s summary and returns match the code, and the removed method's summary went with it. The test class summary is finding #7.
- **FC-032:** my probes ran on the head tree. The probe's Core DLL was built at 059605c; Core is unchanged between it and c87ef21.
- **FC-033, FC-034:** the RH3004-013 blocks are used verbatim.
- **FC-035:** expected values come from RH3004-013 and from the fixture runs in 18 and 21 on 2e9d7af, not from patched code.
- **FC-037:** this is not a text-only change.
- **FC-038 to FC-043:** no shape is declared. `FindUnsupportedSyntax` is still asked about `CreateLambdaExpression(anonymousMethodExpression, null)`, which is unchanged.
- **FC-044:** the code now reads the compiler's result. The spec's list form of one sub-case is finding #5.
- **FC-045:** matrix *Converted type and declared type*. The own type is the natural type `Func<…>`, or none. The converted type is `object`, `Delegate`, `MulticastDelegate`, `ICloneable`, `Func<…>`, or `dynamic`. Every compiling cell is fixed, and the converted type is equal in each. The `dynamic` cell (CS1660) and the no-own-type cell (CS8917) are withheld; the second is a member of #5.
- **FC-046:** matrix *Cost on the analyzer path*. Fixtures: 150 anonymous methods in one collection initializer (list length), and 151 nested anonymous methods (nesting depth).
  - Both finish without exhausting the stack, at head and at 6925f21.
  - Warm `apply-fix.sh` times, 150 or 151 iterations, LF and CRLF: list 36.7 s at 6925f21 against 39.6 s at head; nesting 45.9 s against 48.7 s. Same order, overhead about 6 to 8 per cent.
  - The check is one speculative binding of the binding root per registration. RH3106's analyzer already runs the same helper per anonymous method on `main`.
- **Matrices:** the *Parents*, *Converted type*, and *Cost* matrices are checked above. The others do not apply: no token is removed in a new way, no gap or ordering is touched, and no documentation comment or anchor column is involved.

## Architecture findings

_None new._

Finding #5 shares the shape of #4's cause: a statement as a list of what the compiler computes, here the inputs that have no conversion. But it sits in the spec's text, not in a guard, and the code reads the computed result. Its mechanism differs from #1 and #4: it is not a node list between the RH3004 guard and the compiler's operator resolution. It is not a repeat of an audit finding. Decision 18 handled one member, which the implementer found, not an audit. I report it as an ordinary finding. The refusal is already in the code; only its statement must name the cause.

## Hints

- `IQueryable<T>.Where(delegate (int x) { return x > 1; })` is the member of RH3004-013's argument class a user is most likely to have. On `main` the fix rewrote it to `q.Where((int x) => x > 1)`, which binds `Queryable.Where`: an expression tree handed to the query provider instead of a delegate run in memory. Now no fix is offered (`/tmp/aud26/pos/p12_queryable.cs`). The PR's review notes could name it as the realistic example of the withheld class.

## Follow-up candidates

_None._ The RH3004-003 comment-behind-`}` candidate from `05-spec-author.md` is unchanged and stays in `00-lead.md`.
