Role: skeptic
Commit: fce0d43
Verdict: proceed narrower — one output question (marked `shape`) is open and blocks the test of one cell

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue's own prescribed solution (one walk with parentheses, `!`, casts, conditionals, and `throw`) is treated as a proposal (`agent-filed`).

## Premise

**Partly stale, partly real.**

- The issue was created 2026-11-29T16:47Z; PR thoenissen/Reihitsu#2018 (commit `8a916e7`, merged 2026-11-29 20:19Z) changed the code it describes afterwards. At `fce0d43`:
  - `IsFrameworkDefaultEqualityComparerExpression` no longer exists (`git log -S` finds it only up to `8a916e7`).
  - RH1001 and RH1002 already share one owner of the transparency: `EqualityComparerArgumentUtilities.SkipTransparentWrappers`, `GetOutermostTransparentWrapper`, and `DoValueBranchesSatisfy` in `src/Reihitsu.Analyzer/Base/EqualityComparerArgumentUtilities.cs` (lines 26–84). RH1001's `HasExplicitEqualityComparerInitializer` (RH1001 analyzer, lines 158–206) calls them. The "three copies" are now **two**.
- The remaining private copy is `src/Reihitsu.Analyzer/Core/DebugMessageTextAnalysisUtilities.cs` (RH2006, RH2007):
  - `SkipTransparentWrappers` (lines 127–151) does the same as the shared `SkipTransparentWrappers` plus `GetTransparentOperand`.
  - It decides the `throw` branch rule a second time, through the tri-state `Classify` / `Combine` / `ClassifySwitchExpression` (lines 43–120), instead of `DoValueBranchesSatisfy`.
- The class summary of `EqualityComparerArgumentUtilities` already calls itself the SHARED-DIAG-005 owner "for the struct equality rules". The Debug rules do not use it.
- **Reachability:** the callers are the four analyzers themselves, so a build or the IDE reaches every case below. The fixtures below compile, and the analyzer reports them.
- **The two copies disagree (observed).** Probe: a throwaway `net11.0` library project under `/tmp`, with `src/Reihitsu.Analyzer/bin/Debug/netstandard2.0/Reihitsu.Analyzer.dll` and `Reihitsu.Core.dll` (built from `fce0d43`) as `<Analyzer>` items, then `dotnet build`. Only RH1001/RH1002/RH2006/RH2007 lines are kept. The fixtures were first checked with `scripts/compile-fixture.sh` (all compile). Input `debug.cs` (`using System; using System.Diagnostics;`, members of `class D`, one per line starting at line 5):

  ```csharp
  void M1(bool c, bool flag, int x) { Debug.Assert(c, flag ? (x switch { _ => throw new InvalidOperationException() }) : ""); }
  void M2(bool c, bool flag, int x) { Debug.Assert(c, x switch { 1 => "", _ => (x switch { _ => throw new InvalidOperationException() }) }); }
  void M3(bool c, bool flag, int x) { Debug.Assert(c, x switch { 1 => "", _ => flag ? throw new InvalidOperationException() : throw new ArgumentException() }); }
  void M4(bool c, bool flag, int x) { Debug.Fail(flag ? (x switch { _ => throw new InvalidOperationException() }) : null); }
  void M5(bool c, bool flag, int x) { Debug.Assert(c, x switch { _ => throw new InvalidOperationException() }); }
  void M6(bool c, bool flag, string m) { Debug.Assert(c, true ? "" : m); }
  void M7(bool c, bool flag, string m) { Debug.Assert(c, (string)string.Empty); }
  void M8(bool c, bool flag, string m) { Debug.Assert(c, flag ? "" : throw new InvalidOperationException()); }
  void M9(bool c, bool flag, string m) { Debug.Assert(c, ((flag ? (string.Empty)! : null))!); }
  ```

  Input `cmp.cs` (`using System; using System.Collections.Generic; using System.Linq;`, `struct S { }`, `class SC : IEqualityComparer<S>` returning `true`/`0`, members of `class K` starting at line 8):

  ```csharp
  void N1(IEnumerable<S> items, bool flag, int x) { items.Distinct(flag ? (x switch { _ => throw new InvalidOperationException() }) : null); }
  void N2(IEnumerable<S> items, bool flag, int x) { items.Distinct(x switch { 1 => null, _ => (x switch { _ => throw new InvalidOperationException() }) }); }
  void N3(IEnumerable<S> items, bool flag, int x) { items.Distinct(x switch { 1 => null, _ => flag ? throw new InvalidOperationException() : throw new ArgumentException() }); }
  void N4(IEnumerable<S> items, bool flag, int x) { items.Distinct(flag ? null : throw new InvalidOperationException()); }
  void N5(IEnumerable<S> items, bool flag, int x) { items.Distinct(x switch { _ => throw new InvalidOperationException() }); }
  void G1(bool flag, int x) { HashSet<S> h = flag ? (x switch { _ => throw new InvalidOperationException() }) : new HashSet<S>(new SC()); }
  void G2(bool flag, int x) { HashSet<S> h = x switch { 1 => new HashSet<S>(new SC()), _ => flag ? throw new InvalidOperationException() : throw new ArgumentException() }; }
  void G3(bool flag, int x) { HashSet<S> h = x switch { _ => throw new InvalidOperationException() }; }
  void G4(bool flag, int x) { HashSet<S> h = flag ? new HashSet<S>(new SC()) : throw new InvalidOperationException(); }
  ```

  Observed:

  ```
  debug.cs(5,41)  RH2006   M1
  debug.cs(6,41)  RH2006   M2
  debug.cs(7,41)  RH2006   M3
  debug.cs(8,41)  RH2007   M4
  debug.cs(12,44) RH2006   M8
  debug.cs(13,44) RH2006   M9
  cmp.cs(11,61)   RH1002   N4
  cmp.cs(13,41)   RH1001   G1
  cmp.cs(14,41)   RH1001   G2
  cmp.cs(15,41)   RH1001   G3
  ```

  M5, M6, M7, N1, N2, N3, N5, and G4 are not reported.
- **Where the copies disagree:** on a conditional or `switch` expression none of whose branches or arms produces a value, when it is *nested* as a branch or arm. M1–M4 are reported; N1–N3 are not reported, and G1–G2 stay reported, because the comparer walk counts the inner expression as a branch that fails the predicate.
- **Where they agree:** at the top level (M5, N5, G3) all four treat such an expression as an unknown value.
- **Constant conditions:** the issue's own example of a difference ("only the RH1001 walk follows a constant condition") is inaccurate. RH1002 follows a constant condition too (`GetReachableBranches`, lines 202–211). The Debug walk does not (M6 not reported). That difference is specified on both sides:
  - SHARED-EQUAL-002 and RH1001-003 name the constant-condition case.
  - SHARED-DEBUG-003 treats a conditional with one branch that may have text as having text, without a constant-condition exception.
- **Casts:** a non-user-defined cast is a rule-specific form of SHARED-EQUAL-002 and RH1001-003, not part of SHARED-DIAG-005. The Debug walk does not look through it (M7 not reported; no spec decides M7).
- **Wrappers around `throw`:** a wrapper around a `throw` expression does not compile.
  - `flag ? (throw new InvalidOperationException()) : ""` fails with `CS8115: A throw expression is not allowed in this context` (`scripts/compile-fixture.sh`).
  - `throw new X()!` parses as `throw (new X()!)`.
  - So in both copies, skipping wrappers before the `ThrowExpressionSyntax` test only matters for code that does not compile.

## Mechanism and candidates

Mechanism: `DebugMessageTextAnalysisUtilities.Classify` returns "no value" (`null`) for every conditional or `switch` expression none of whose branches or arms produces a value, and an enclosing conditional or `switch` skips that result like a `throw` branch. `EqualityComparerArgumentUtilities.DoValueBranchesSatisfy` returns `false` for the same expression, and its enclosing walk counts that as a branch that does not satisfy the predicate. A member of the class is any such no-value conditional or `switch` that sits, through any parentheses or `!`, as a branch or arm of another conditional or `switch` that one of the four walks judges.

Dispatch types, from the code:

- Debug walk (syntax): `ParenthesizedExpressionSyntax`, `PostfixUnaryExpressionSyntax` (`SuppressNullableWarningExpression`), `ThrowExpressionSyntax`, constant value, `ConditionalExpressionSyntax`, `SwitchExpressionSyntax` (`Arms[].Expression`), and the `string.Empty` field (`MemberAccessExpressionSyntax` / `IdentifierNameSyntax`).
- RH1001 initial-value walk (syntax): the shared wrapper skip, then `CastExpressionSyntax` (non-user-defined conversion), `ConditionalExpressionSyntax` (constant condition picks a branch), `SwitchExpressionSyntax`, and `ObjectCreationExpressionSyntax` / `ImplicitObjectCreationExpressionSyntax` / `CollectionExpressionSyntax` as leaves. The upward walk `IsAnalyzedByTargetTypeReference` uses `GetOutermostTransparentWrapper`.
- RH1002 / RH1001 comparer-argument walk (`IOperation`): `IConversionOperation` (non-user-defined), `ICoalesceOperation`, `IConditionalOperation` (constant condition picks a branch), `ISwitchExpressionOperation`, `IConditionalAccessOperation`, `IDefaultValueOperation`, and `IPropertyReferenceOperation` (`EqualityComparer<T>.Default`). Parentheses and `!` have no operation; the `throw` test reads `branch.Syntax`.

## Breaking inputs

Failure classes that reach the change:

- FC-015: a private copy next to the shared helper. This is the issue itself.
- FC-016: a sibling shape or another copy keeps the hazard. Constant-condition branch selection is decided twice, by RH1001 on syntax and by `GetReachableBranches` on operations; the two agree today.
- FC-027: nested syntax of the same kind. This is the defect above.
- FC-003: both sides of the top-level/nested boundary.
- FC-031: XML summaries. `EqualityComparerArgumentUtilities`' class summary and the summary of `DebugMessageTextAnalysisUtilities.IsMessageWithoutText` describe who owns the transparency.

Matrices: *Parents of the handled node* applies, with the starting positions of each walk as parents. Its *Form* axis (one line or several) does not apply: none of the walks reads layout.

**Defect class matrix (nested no-value expression).** The class has five axes:

| Axis | Members |
|---|---|
| Rule | RH2006, RH2007, RH1002, RH1001 initial value, RH1001 comparer argument (shared with RH1002) |
| Outer | conditional; `switch` |
| Inner no-value expression | `switch` whose arms are all `throw`; conditional whose two branches are `throw`; such an expression one level deeper |
| Wrapper around inner | none; parentheses; `!` |
| Outer condition | not constant; constant, choosing the inner branch (only RH1001 and RH1002 follow it) |

Settled cells, from the probe above:

| Cell | Result today |
|---|---|
| RH2006, outer conditional, inner all-throw `switch` in parentheses (M1) | reported |
| RH2006, outer `switch`, inner all-throw `switch` in parentheses (M2) | reported |
| RH2006, outer `switch`, inner both-throw conditional, unwrapped (M3) | reported |
| RH2007, outer conditional, inner all-throw `switch` in parentheses (M4) | reported |
| RH1002 cells N1, N2, N3 | not reported |
| RH1001 initial value, cells G1, G2 | reported |

Other cells:

- The `!`-wrapped and deeper cells are not probed. Both copies skip `!` and parentheses at every level through the same code path as the parentheses cell, so they are expected to fall on the same side; the test implementer covers one `!` cell per walk.
- The constant-condition cells only reach RH1001 and RH1002. Those cells pick the inner branch alone, so they belong with the top-level cells (no value), not with the nested ones.

Whether any cell *fails* depends on output question 1:

- Under its reading B, M1–M4 fail against SHARED-DEBUG-003 as written: a branch counts as having no text only where SHARED-DEBUG-001, -002, or -003 says so "as if it were the message argument", and -003 says an all-throw conditional or `switch` as the message argument is treated as having text.
- Under reading A, N1–N3 and G1–G2 are the cells that change.

Candidate inputs for the test implementer, with coverage (`coverage-first.md`):

| Candidate | Existing test that pins it |
|---|---|
| Nested no-value cells above, all five rules/paths | none found (no test in the four test classes nests an all-throw conditional or `switch` as a branch) |
| Top-level all-throw `switch` / conditional, Debug rules (M5) | `RH2006…Tests.VerifyConditionalWithoutValueOnAnyPathIsNotReported`, `VerifySpecExampleOfConditionalsWithoutTextIsReported`; `RH2007…Tests.VerifyConditionalsWithoutTextAreReported` |
| Top-level all-throw, RH1002 (N5) | none found; SHARED-EQUAL-002 leaves it unspecified |
| Top-level all-throw, RH1001 (G3) | none found; RH1001-003 leaves it unspecified |
| `throw` branch with a value branch, each rule (M8, N4, G4) | `RH2006…VerifySpecExampleOfConditionalsWithoutTextIsReported` (#4); `RH1002…VerifyThrowBranchOrArmAtEveryLevelLeavesTheOtherBranchesToDecide`, `VerifyArgumentThatCanOnlyProduceNullOrThrowIsNotCustom`; `RH1001…VerifyThrowBranchOrArmAtEveryLevelOfTheInitialValueLeavesTheOtherBranchesToDecide`, `VerifyDeclarationPickingBetweenCustomComparerCreationAndThrowIsNotReported` |
| Parentheses and `!` at every level (M9 and siblings) | `RH2006…VerifyConditionalWithoutTextIsReportedInEveryForm`, `VerifySwitchExpressionWithoutTextIsReportedInEveryForm`; `RH1002…VerifyParenthesesNullForgivingOperatorAndThrowBranchDoNotChangeTheJudgedValue`, `VerifyNestedParenthesesAndNullForgivingOperatorAroundNonCustomFormsAreReported`; `RH1001…VerifyTargetTypedCreationInFieldPropertyAndWrappedCastIsCoveredByNamedType`, `VerifyCollectionConstructionsWithWrappedNullComparerAreFlagged` |
| Constant condition: Debug walk does not follow it (M6) | none found. SHARED-DEBUG-003 decides it, so this is a characterization candidate that keeps the intended difference |
| Constant condition: RH1001 / RH1002 follow it | `RH1002…VerifyConstantConditionCountsOnlyChosenBranch`; `RH1001…VerifyConstantConditionChoosingCreationWithoutComparerLeavesDeclaredTypeReported` |
| Non-user-defined cast: comparer walks look through it; Debug walk does not (M7) | comparer side pinned by the RH1001/RH1002 wrapped-cast tests above; Debug side none found (unspecified; see *Issue goals*) |
| Parents (walk start positions): Debug `message` positional / named / with `detailMessageFormat`; RH1002 positional / named comparer argument; RH1001 local, field, property initializer, cast operand, `with(…)` element | Debug: `VerifyConditionalWithoutTextIsReportedInEveryForm` (#6, #7); RH1001: `VerifyThrowBranchOrArm…` (property, cast), `VerifyTargetTypedCreationInFieldProperty…`; RH1002: `VerifyThrowBranchOrArm…`. Only the nested no-value cells lack coverage |

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `DebugMessageTextAnalysisUtilities` (RH2006, RH2007) | must change: drop the private wrapper skip and its own `throw`-branch rule, and use the shared owner |
| `EqualityComparerArgumentUtilities` | must change: the SHARED-DIAG-005 part moves to a component that is not named after comparers, or the Debug walk calls it here. The comparer leaf judgements stay |
| RH1001 analyzer, RH1002 analyzer | must stay in behavior; under reading A of question 1, N1–N3 / G1–G2 change. Call sites change only if the owner moves |
| RH2006 / RH2007 analyzers | not involved (they call `IsMessageWithoutText` only) |
| Code fixes, Fix All | not involved (RH1001, RH1002, RH2006, and RH2007 have no code fix provider) |
| Formatter, `Reihitsu.Core` | not involved. `Reihitsu.Core` holds no helper that skips parentheses/`!` or `throw` branches for values; the matches are fluent-chain and layout code |
| Specs | must stay under reading B, which `SHARED-DEBUG-003` already states. Under reading A, SHARED-DIAG-005 and SHARED-DEBUG-003 change |
| Rule pages | not involved under B |
| Tests | the nested no-value cells (new); every existing test of the four rules passes unchanged under either reading |

## Refuse option

- **No change.** The cost is one private copy of about 25 lines (the wrapper skip and the tri-state combination) that already disagrees with the shared owner on a rare shape. Each future value-judging rule may copy one of the two.
  - The requested change costs about the same number of lines, moved, and possibly one new static class if the owner is renamed out of `EqualityComparerArgumentUtilities`. Under reading B the Debug walk can call `DoValueBranchesSatisfy` as it is, so `Combine` and `ClassifySwitchExpression` are deleted: a net deletion.
  - The input class that shows the disagreement (an all-throw conditional or `switch` nested as a branch) is rare; nobody writes it on purpose.
- **Withholding a fix or leaving a construct as written** does not apply: no formatter phase or code fix is involved.
- **Declaring a shape unsupported** is not an option: it concerns formatter input and code fixes, and none is involved.
- **Narrower option:** share only what SHARED-DIAG-005 states (the wrapper skip, and the `throw` branch / no-value result), and keep the rule-specific forms (cast, `as`, `??`, constant condition, conditional access) in the rules that specify them. This is the recommendation; see *Issue goals*.
- **Escalation 9:** a new static class is the issue's own fix, not a structural change in that sense, and the production delta stays far below 100 lines.

## Output questions

**1 · RH2006 · Debug.Assert must provide message text (and RH2007, RH1001, RH1002) — a branch that is itself a conditional or `switch` expression whose every branch throws** — `shape`

Input:
```csharp
Debug.Assert(condition, flag ? (value switch { _ => throw new InvalidOperationException() }) : "");
Debug.Fail(flag ? (value switch { _ => throw new InvalidOperationException() }) : null);
items.Distinct(flag ? (value switch { _ => throw new InvalidOperationException() }) : null);
HashSet<S> set = flag ? (value switch { _ => throw new InvalidOperationException() }) : new HashSet<S>(new SComparer());
```

Before (`main`):

- RH2006 reported on the `Debug.Assert(…)` call.
- RH2007 reported on the `Debug.Fail(…)` call.
- RH1002 not reported on `Distinct`.
- RH1001 reported on the `S` of `HashSet<S>`.

After, A — such a branch produces no value, like a `throw`; the other branch decides:

- RH2006 reported, as today.
- RH2007 reported, as today.
- RH1002 reported on `Distinct`.
- RH1001 not reported.

After, B (recommended) — such a branch is a value the rule cannot know, as it is today when it is the whole argument:

- RH2006 not reported.
- RH2007 not reported.
- RH1002 not reported, as today.
- RH1001 reported, as today.

Both sides of the boundary, the same under A and B:

```csharp
Debug.Assert(condition, flag ? throw new InvalidOperationException() : "");          // reported: a throw branch, the other branch decides
Debug.Assert(condition, value switch { _ => throw new InvalidOperationException() }); // not reported: the whole message never produces a value
```

The list of affected rules (RH1001, RH1002, RH2006, RH2007) is complete.

Why B: all four rules then judge an expression that never produces a value the same way at every depth, as they already do at the top level. Only the two Debug rules change, on code nobody writes.

## Internal choices

- **Where the shared owner lives.**
  - Option 1: keep it in `EqualityComparerArgumentUtilities` (`Reihitsu.Analyzer.Base`) and let the Debug walk call it. No new type, but a comparer-named class owns a principle of all value-judging rules.
  - Option 2: move `SkipTransparentWrappers`, `GetOutermostTransparentWrapper`, `GetTransparentOperand`, and `DoValueBranchesSatisfy` to one static class of their own in the analyzer project, beside `DebugMessageTextAnalysisUtilities` in `Reihitsu.Analyzer.Core`. One new type with a name that states the principle.
  - Recommendation: option 2. Not `Reihitsu.Core`: only analyzers judge values.
- **One walk over syntax and operations vs. shared decisions.** RH1002's walk runs on `IOperation`, RH1001's and the Debug walk on syntax. Each rule enumerating its own branches through the shared `DoValueBranchesSatisfy`, which already takes a `getSyntax` projection, keeps that difference. A single walk that "visits every possible value" would have to bridge both representations and carry every rule-specific form as a parameter. Recommendation: share the decisions, not the enumeration. No visible output changes either way.
- **Constant-condition branch selection** is decided twice, in RH1001's syntax walk and in `GetReachableBranches`; both serve SHARED-EQUAL-002 / RH1001-003 and agree. Sharing it between the two comparer rules is optional cleanup in the same component. Recommendation: leave it unless the moved code makes it free. It must not enter the Debug path (SHARED-DEBUG-003).

## Issue goals

- **"Three private walks" / `IsFrameworkDefaultEqualityComparerExpression`:** stale since `8a916e7`. RH1001 and RH1002 already share the owner, and only the Debug walk is a copy. Change the goal to "the Debug walk uses the existing owner". No visible change.
- **"Visits … a non-user-defined cast" and following "a constant condition" in the shared walk:** drop both from the shared walk. Neither is part of SHARED-DIAG-005; both are rule-specific forms of SHARED-EQUAL-002 and RH1001-003.
  - Adding the cast to the Debug path would put `Debug.Assert(c, (string)string.Empty)` (M7, not reported today) in question.
  - Adding the constant condition would change `Debug.Assert(c, true ? "" : m)` (M6, not reported today) against SHARED-DEBUG-003.
  - Dropping these goals changes no visible output.
- **"Each rule supplies what it asks of a single value":** a prescribed design; see *Internal choices*. Keep the purpose (one statement of SHARED-DIAG-005), not the shape.
- **"The existing analyzer tests of the four rules pass unchanged":** holds under both readings of question 1; no existing test pins a nested no-value cell.
- **"Every difference … is either a tested parameter … or recorded as a question":** after the two drops above, the one difference left is question 1. The constant-condition and cast differences are specified per rule, not differences of the shared principle, so they need no parameter.

## Architecture findings

- **The shared decision.** `EqualityComparerArgumentUtilities` (RH1001, RH1002) and `DebugMessageTextAnalysisUtilities` (RH2006, RH2007) both decide SHARED-DIAG-005: the parentheses/`!` skip and how a `throw` branch and a branch without any value count.
- **Where they disagree:** cells M1–M4 vs. N1–N3 / G1–G2 above.
- **The statement:** SHARED-DIAG-005 is stated once in `sdd/specs/shared/diagnostics.md`, and SHARED-DEBUG-003, SHARED-EQUAL-002, and RH1001-003 restate its consequence for their forms. The code states it twice.
- **The run is this structural change.** It stays within the analyzer components the issue names.

## Follow-up candidates

None. Declaring the shape unsupported does not apply (no formatter or code-fix surface). RH2001 departs from SHARED-DIAG-005 on purpose (RH2001 spec) and must not be moved onto the shared owner. The other places that skip parentheses or `!` (`CognitiveComplexityWalker`, RH3002, `FluentChain`) decide layout or complexity, not a value, and are not copies.
