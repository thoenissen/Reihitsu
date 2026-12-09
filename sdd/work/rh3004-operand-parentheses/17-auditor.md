Role: auditor
Commit: 6925f218f25708075a08d8613483c433b16eb8f8
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

This audit covers only the repair delta: head 6925f21 against the first audit's commit 3d294b5 (`10-auditor.md`, findings #1 to #3). The base is `origin/main` 2e9d7afdbb64ab0aeb10f1073c9c1ab786c5ce45. The repair did not grow into an unrelated surface. It changed one production file, one test file, RH3004-012, and the change doc.

State checks:

- The checkout is 6925f21 and the tree is clean.
- `git ls-remote origin refs/heads/main` gives 2e9d7af, and that commit is an ancestor of HEAD.
- `scripts/lane-check.sh behavior-change`: confirmed.
- `git diff --stat 3d294b5..HEAD` matches handovers 11 to 16:
  - `RH3004UseLambdaSyntaxCodeFixProvider.cs`;
  - `RH3004UseLambdaSyntaxOperandTests.cs`;
  - `sdd/specs/analyzer/RH3004.md`;
  - `sdd/changes/2026-12/rh3004-parenthesizes-operands.md`;
  - the run's `sdd/work/`.

I read `00-lead.md` (*Decisions taken*, rows 9 to 14) and handovers 11 to 16. I trust the cleaner's Release build and the focused test runs in 12 and 13, and re-ran no test.

Evidence:

- `/tmp/aud17/fx` and `/tmp/aud17/fx2`: `scripts/compile-fixture.sh`, then `scripts/apply-fix.sh RH3004` on the head tree, under LF and CRLF.
- `/tmp/aud17/run`: a `dotnet run` console project, `net11.0`, `<Nullable>enable</Nullable>`, whose operators print which overload was bound.

### Previous findings

| # | Status | Why |
|---|---|---|
| 1 | closed | Every member #1 listed is now withheld: `!` right, `!` left, `( )`, `( )!`, `( ! )`, and the CS9342 variant, which has the same mechanism and goes through the same walk. `IsOperandOfUserDefinedOperatorAsync` now starts from `ValueTransparencyUtilities.GetOutermostTransparentWrapper(anonymousMethodExpression).Parent`. Tests `SpecExampleOperandOfAUserDefinedOperatorIsReportedWithoutACodeFix` (members a, b, c, e, f) and `OperandBehindParenthesesAndNullForgivingInAnyOrderAndNumberOfAUserDefinedOperatorIsReportedWithoutACodeFix` pin these members. The members that held (direct parent, cast stop, built-in operators) still hold and are tested. Members #1 did not name do fail: that is finding #4. |
| 2 | closed | The summary now names three things: the walk, the candidate operators where none was bound, and the `null` semantic model. `<returns>` names the `null` case. `OperandOfAnAmbiguousUserDefinedOperatorIsReportedWithoutACodeFix` pins the `CandidateSymbols` branch: `12-test-implementer.md` shows it fails with the branch disabled. |
| 3 | closed | Registration now asks `FindUnsupportedSyntax(CreateLambdaExpression(anonymousMethodExpression, null))`. Outside a pair position, that node is the lambda with the anonymous method's trivia. In a pair position, it is the lambda with no trivia. Both are exactly the annotated node `ApplyCodeFixAsync` hands to `FormatNodeInDocumentAsync`, because `CreateReplacementExpression` now only wraps the lambda it is given and puts the trivia on the pair. Decision 13 says no test is possible, and I accept that: the two questions still agree on every current shape. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | high | `RH3004UseLambdaSyntaxCodeFixProvider.IsOperandOfUserDefinedOperatorAsync` (the walk `ValueTransparencyUtilities.GetOutermostTransparentWrapper(...)`); RH3004-012, second and third paragraphs | FC-001, FC-016, FC-044, FC-006 | #1 | same requirement (every member also fails on `main`) | The guard is a list of node kinds: the SHARED-DIAG-005 wrappers. Its cause is wider than that list: the anonymous method's conversion takes part in a user-defined operator's overload resolution. Five other nodes pass that conversion through. Behind them the fix still rewrites, and the lambda binds the `Expression` overload or the result does not compile. See *Finding 4 in detail*. | Refuse the class by its cause, not by another node list (`findings.md`, *Refuse by the cause, not by the cells*). See *Finding 4 in detail* for two possible checks. The owner re-derives the check, and the lead decides it as a repeat under *Architecture findings*. |

### Finding 4 in detail

The fixtures have `operator +(D, Delegate)` and `operator +(D, Expression<Func<int>>)`, and the matching pairs for arrays and tuples. Every fixture input compiles.

**Silent run-time change.** `apply-fix.sh` reports `fixed` under LF and CRLF, and `dotnet run` shows the bound operator changes from the `Delegate` overload to the `Expression` overload:

| Input | Fix result | Bound before | Bound after |
|---|---|---|---|
| `d + checked(delegate () { return 1; })` | `d + checked(() => 1)` | `Delegate` | `Expression` |
| `d + unchecked(delegate () { return 1; })` | `d + unchecked(() => 1)` | `Delegate` | `Expression` |
| `d + [delegate () { return 1; }]` (collection-expression element; operators on `Delegate[]` and `Expression<Func<int>>[]`) | `d + [() => 1]` | `Delegate[]` | `Expression<Func<int>>[]` |
| `d + (delegate () { return 1; }, 1)` (tuple element; operators on `(Delegate, int)` and `(Expression<Func<int>>, int)`) | `d + (() => 1, 1)` | `(Delegate, int)` | `(Expression<Func<int>>, int)` |

**Result does not compile.** `apply-fix.sh` reports `invalid-result`, LF and CRLF:

- `d + (x switch { _ => delegate () { return 1; } })` (a switch-expression arm) becomes `d + (x switch { _ => () => 1 })`.
- A conditional branch, `d + (b ? delegate () { return 1; } : null)`, fails the same way (CS9342 and CS0173). It is in `10-auditor.md` and is already a follow-up candidate in `00-lead.md`. This finding names it again because it has the same cause.

**Members that hold:** a direct operand, left or right; `( )`, `!`, and every mix of them; a cast between the operand and the operator, which stops the walk; a built-in delegate `+`/`-` or `??`, which stops the walk.

**Why the list misses these members.** The walk borrows the SHARED-DIAG-005 wrappers, and that set was defined for a different decision: rules that judge an expression's value. `checked`/`unchecked`, collection and tuple literals, and switch and conditional branches do not belong to that set. They do pass the anonymous method's conversion on to the operator's overload resolution. So the RH3004-012 sentence "the wrappers of SHARED-DIAG-005 pass their operand on as it is" is true but incomplete as the walk's boundary. Its third paragraph now states that each of these members is "rewritten as RH3004-003 states". That is an output that violates SHARED-FIX-003.

Every member was fixed the same way on `main`: `main`'s guard only inspected a direct cast or binary parent. Every member is a rare input. A refusal therefore puts nothing visible in question (`maintainer.md`).

**Two possible checks for the refusal.** Both are suggestions; the owner re-derives the check.

- **(a)** Withhold wherever the anonymous method stands anywhere inside an operand of a binary expression whose bound operator, or a candidate operator, is user-defined. The upward walk ends at the enclosing statement or the enclosing lambda or anonymous-method body. This also gives up `d + (Func<int>)delegate…` and `p + delegate… + d`, both rare. `main` withheld both: the parent was a cast or a binary expression. The test `UserDefinedOperatorOfAnOuterBinaryExpressionKeepsTheFix` and RH3004-012's cast example would then change to "no fix".
- **(b)** Read the compiler's result instead of a node list. For example, walk the `IOperation` parents of the anonymous function up to the operation that consumes its converted value, and withhold when that operation is a user-defined binary operator. The owner has to verify this against the members above.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A user-defined operator withholds the fix (`IsOperandOfUserDefinedOperatorAsync`) | The anonymous method, then upward through `ParenthesizedExpressionSyntax` and `SuppressNullableWarningExpression` while the node is the wrapper's operand (`GetOutermostTransparentWrapper`), then the parent of the node reached | The compiler's operator resolution that the anonymous method's conversion takes part in. It reaches through `( )` and `!`, and also through `checked`/`unchecked`, collection-expression elements, tuple elements, switch-expression arms, and conditional branches | Disagree: the walk is narrower than the decision | finding #4 |
| Cast stops the walk | A `CastExpressionSyntax` parent is not a transparent wrapper | The cast gives the operand its own type, so operator resolution sees `Func<int>` | Agree | holds (`SpecExampleCastBetweenTheOperandAndAUserDefinedOperatorKeepsTheFix`) |
| Built-in binary stops the walk | `GetSymbolInfo(binaryExpression)` is not `MethodKind.UserDefinedOperator`, either in `Symbol` or in `CandidateSymbols` | The built-in delegate combination types the operand | Agree | holds (`OperandBehindParenthesesOrNullForgivingOfTheBuiltInDelegateOperatorKeepsTheFix`, `UserDefinedOperatorOfAnOuterBinaryExpressionKeepsTheFix`) |
| The formatter refuses (`FindUnsupportedSyntax` at registration) | `CreateLambdaExpression(anonymousMethodExpression, null)`: the bare lambda in a pair position, and the lambda with the anonymous method's trivia elsewhere | The annotated node in `ApplyCodeFixAsync` that `FormatNodeInDocumentAsync` receives | Agree in every position: one builder makes both nodes | holds (finding #3 closed) |
| The lambda gets a pair (`IsWrittenInParentheses`), used by `GetExpressionBody`, `CreateLambdaExpression`, and `CreateReplacementExpression` | The direct parent: cast, binary, or `!` | All three callers ask the same predicate on the same node | Agree | holds; unchanged since `10-auditor.md` |

The other rows of `10-auditor.md`, *Guard scope*, cover code the repair did not change. Their evidence stands.

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Walk through parentheses and `!` | `rg -n "GetOutermostTransparentWrapper\|SuppressNullableWarningExpression\|ParenthesizedExpressionSyntax" src`: the RH3004 walk calls `ValueTransparencyUtilities.GetOutermostTransparentWrapper` and keeps no private copy. The other hits decide different policies: `FluentChain`, `AttachedPartGapUtilities`, and `FluentChainAnalyzerBase` decide layout, `CognitiveComplexityWalker` decides complexity, and `RH3002*` decides parentheses removal. | one owner. The borrowed set belongs to another decision, values rather than operator resolution, and that is the cause of finding #4 (see *Architecture findings*). |
| A user-defined operator withholds a fix | `rg -n "UserDefinedOperator" src`: only `IsOperandOfUserDefinedOperatorAsync` | one owner |
| The lambda and its pair | `CreateLambdaExpression` builds the lambda and `CreateReplacementExpression` wraps it. Registration and `ApplyCodeFixAsync` both build the lambda through `CreateLambdaExpression`. | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExampleOperandOfAUserDefinedOperatorIsReportedWithoutACodeFix` (now members a, b, c, e, f) | Each of the five diagnostics is reported, and no action is offered for any of them | An action is offered for any one of them | `VerifyNoCodeFixIsOffered`, which checks every diagnostic the analyzer reports (`AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs` lines 392 to 400) | adequate |
| `OperandBehindParenthesesAndNullForgivingInAnyOrderAndNumberOfAUserDefinedOperatorIsReportedWithoutACodeFix` | The walk passes `( )!`, `(( ))`, and `(( )!)` | An action is offered | `VerifyNoCodeFixIsOffered` | adequate |
| `SpecExampleCastBetweenTheOperandAndAUserDefinedOperatorKeepsTheFix` | A cast stops the walk; the exact fixed text | No fix (a walk that passes casts), or other text | `Verify` (iterative and Fix All) | adequate (FC-003 boundary) |
| `OperandBehindParenthesesOrNullForgivingOfTheBuiltInDelegateOperatorKeepsTheFix` | A walk that ends at a built-in operator keeps the fix; exact text for `( )`, `!` right, and `!` left | No fix, or a missing or extra pair | `Verify` (iterative and Fix All over three diagnostics) | adequate (FC-003 boundary) |
| `OperandOfAnAmbiguousUserDefinedOperatorIsReportedWithoutACodeFix` | The `CandidateSymbols` branch withholds | An action is offered | `VerifyNoCodeFixIsOffered`, with CS9342 marked | adequate. `12-test-implementer.md` shows it fails with the branch disabled. |
| The members of finding #4 | — | — | none | untested (finding #4) |

Check 10: every expected value added in this round is decided.

- `d + (Func<int>)(() => 1)` follows the cast pair of answer 1A.
- `p + (() => 1)` follows answer 1A: positions already in parentheses get no pair.
- `p + (() => 2)!` and `(() => 3)! + p` follow answer 3A.
- Each withheld member is a rare class whose fix is withheld (Decisions 9 and 12). Change-doc entry 6 records the outputs on `main`.
- `documentation/rules/RH3004.md` is unchanged.

## Failure classes dismissed

- **FC-002:** RH3004-012's qualifier "an operand" is an explicit condition: the parent of the walk's end node must be a `BinaryExpressionSyntax`. The members it misses are finding #4.
- **FC-003:** both sides of each new boundary are tested: cast and wrapper, built-in and user-defined, bound operator and candidate.
- **FC-004, FC-005, FC-019, FC-020, FC-021:** trivia handling is unchanged. The trivia moves from the replacement node onto the lambda outside a pair position, and onto the pair in a pair position. That is the same placement as before, by the same `WithTriviaFrom`. The trivia and directive tests of `10-auditor.md` still pass (`13-implementer.md`: 262 RH3004 tests).
- **FC-007, FC-008, FC-009:** these are unchanged. Fix All re-registers per diagnostic, so the widened guard runs again.
- **FC-010 to FC-014:** neither the formatter nor the analyzer changed.
- **FC-015:** see *Policy ownership*.
- **FC-017:** see *Assertion adequacy*. The new withholding tests check every diagnostic.
- **FC-018, FC-022 to FC-030, FC-036:** the repair did not touch body text, modifiers, renames, the layout path, or the formatting target's span. For FC-030 the target is the same node as before.
- **FC-031:** every changed summary matches its code: `CreateLambdaExpression`, `CreateReplacementExpression`, and `IsOperandOfUserDefinedOperatorAsync`.
- **FC-032:** no result gathered before the compiled change was reused. My probes ran on the head tree.
- **FC-033, FC-034:** the repair tests use the spec blocks verbatim.
- **FC-035:** the expected values come from RH3004-012 and from 11's fixture runs on af0fea3 and `main`, not from patched code.
- **FC-037:** this is not a text-only change.
- **FC-038 to FC-043:** no shape is declared and the precheck is unchanged. FC-043 is closed by #3.
- **FC-045:** no converted type is read.
- **FC-046:** the walk is linear in the number of nested wrappers, with one `GetSymbolInfo` on a cached model per diagnostic.
- **Matrices:** *Parents of the handled node* is the axis finding #4 enumerates. The other matrices, as in `10-auditor.md`, are not applicable.

## Architecture findings

Finding #4 repeats the class of finding #1. The decision is the same: whether the anonymous method's conversion takes part in a user-defined binary operator's overload resolution. It fails between the same components: the RH3004 code fix's guard and the compiler's binding. Only the input shape differs.

The repair closed #1 by a list of node kinds, the SHARED-DIAG-005 wrappers. That set belongs to another decision, the value of an expression, not target typing. The list misses `checked`/`unchecked`, collection-expression elements, tuple elements, and switch-expression arms, as #1's enumeration did.

This is also FC-044: the guard models which syntax passes a conversion through to an overload resolution, a set the compiler computes. *Finding 4 in detail* names two ways to end the loop: a refusal by a cheap check on the cause, or reading the computed result. The lead decides it under *A repeated class*.

## Hints

- RH3004-012 now cites SHARED-DIAG-005 in `Uses` for a decision outside that requirement's normative scope, which is "a rule that judges the value an expression produces". `14-spec-author.md` records this as deliberate. If the refusal for #4 stops using the wrappers, the reference and the `Uses` row go with it.

## Follow-up candidates

- Only for the case that the lead narrows #4 instead of refusing it by its cause: the members of finding #4 then join the existing candidate "RH3004's fix changes overload resolution where a lambda's conversion to an expression tree changes the bound candidate" (`00-lead.md`: argument, compound assignment, conditional branch). They are a switch-expression arm, `checked`/`unchecked`, a collection-expression element, and a tuple element, and all of them fail on `main` too. Structural cause: the fix refuses by the syntactic parent instead of by the conversion the operand takes part in.
