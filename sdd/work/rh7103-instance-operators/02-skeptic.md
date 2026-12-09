Role: skeptic
Commit: 0ad2a61
Verdict: proceed

The prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to ignore. This handover checks the spec diff (6f000d2..0ad2a61 on `sdd/specs/analyzer/RH7103.md`) and the change doc `sdd/changes/2026-12/rh7103-instance-operators.md` against the maintainer's answers 1B and 2B1 in `00-lead.md`.

## Premise

The premise holds. A caller reaches the case: the RH7103 analyzer runs on every compilation that references the package, in a build or in the IDE, and its code fix and Fix All run from the IDE. Neither the CLI nor the formatter is involved, because no formatter phase reorders members (`rg OrderingDeclarationUtilities|OrderingMemberKindGroup src/Reihitsu.Formatter src/Reihitsu.Cli` finds nothing).

The behavior follows from the code. `OrderingDeclarationUtilities.IsStatic` (`src/Reihitsu.Core/OrderingDeclarationUtilities.cs`, lines 175-184) returns `true` for every `OperatorDeclarationSyntax` and `ConversionOperatorDeclarationSyntax` before it looks at the modifiers. The analyzer (`RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer.OnTypeDeclaration`) therefore never adds an operator group to `seenInstanceGroups`, and no operator can be reported. The code fix's `TryGetTargetMember` uses the same helper on both sides, so it has no operator target either.

I confirmed it by running the issue's input. `/tmp/skeptic-rh7103/premise/Issue.cs`:

```csharp
public class C
{
    public int V;

    public void operator +=(int x) { V += x; }

    public static C operator +(C a, int x) => a;
}
```

`scripts/apply-fix.sh --diagnostics-only RH7103 /tmp/skeptic-rh7103/premise` printed `Issue.cs [LF] == no-diagnostic` and `Issue.cs [CRLF] == no-diagnostic`.

The issue claims no regression. The case is real C# 14 code (it compiles), so this is a behavior change, not a bug.

## Mechanism and candidates

_N/A_ (behavior change). For the candidate set, the dispatch is:
- the analyzer's loop over `TypeDeclarationSyntax.Members`, registered for class, struct, interface, record, record struct, union, and extension block;
- the group key (top-level region, `GetMemberKind`, `TryGetStaticOrderingAccessibilityGroup`) together with `IsStatic`.

The change touches only `IsStatic`, and only for the two operator syntax types. The candidates are listed below.

## Breaking inputs

**Failure classes that reach the change:**
- FC-002 / FC-003: both sides of the static/instance boundary for operators.
- FC-016: the sibling kind, `ConversionOperatorDeclarationSyntax`.
- FC-024: explicit interface implementations and static interface members.
- FC-025: expression-bodied operators.
- FC-007 / FC-008: the fix converges, including Fix All over `checked` pairs.
- FC-031: stale comments. `rg -i "always static|operators? (are|is) static"` over `src`, `tests`, and `documentation` finds nothing. The `IsStatic` summary is generic and stays correct.

FC-013 and FC-014 do not apply. RH7103 is an order rule, and the formatter does not judge member order (SHARED-DIAG-010).

**Matrices of *Matrices for every change*:**
- *A directive in the span an ordering fix moves*: the change does not touch the moved or crossed span, the trivia that travels with a member, or `OrderingMoveSafety`. Its cells stay pinned by the existing RH7103 tests for fields and methods, and the move logic does not depend on member kind. One operator cell is listed below as optional.
- *Cost on the analyzer path*: does not apply. No walk changes.

**Shared move-guard callers of `IsStatic`.** I checked the spec author's claim and it holds:
- `HasInitializer` (line 523) returns `false` for anything that is not a field, an event field, or a property.
- `IsLayoutField` (line 502) returns `false` for anything that is not a field, an event field, or a property.

So `ChangesOrder(HasInitializer && IsStatic)` and `ChangesOrder(IsLayoutField)` give the same result for operators whatever `IsStatic` returns. No other ordering rule changes. `IsStatic` has no callers outside Core except the RH7103 analyzer and fix (`rg "OrderingDeclarationUtilities.IsStatic|IsStatic\(" src`).

**Compile checks.** `scripts/compile-fixture.sh /tmp/skeptic-rh7103/compile` and `/tmp/skeptic-rh7103/c2` ran on 13 fixtures. All compile except two:
- `01`: CS9308 "User-defined operator 'C.operator +=(int)' must be declared public".
- `02`: CS0558.

`scripts/apply-fix.sh --diagnostics-only RH7103 /tmp/skeptic-rh7103/compile` gives `no-diagnostic` on all 22 arms today.

**Candidate inputs for the test implementer.** Coverage-first: no existing test pins any of these. The only RH7103 test with an operator is `FixLeavesTheOtherMembersOfTheTypeAsWritten`, and it has no instance operator, so the change does not affect it.

1. Each spec example of RH7103-002, -006, -008, and -010 that has an operator, from the spec. Today none is pinned.
2. Containers the spec does not show, each with a static operator after an instance operator. Each is reported:
   - record — fixture `07`, compiles:
     ```csharp
     public record R
     {
         public int V;
         public void operator checked ++() { V = checked(V + 1); }
         public void operator ++() { V++; }
         public static R operator checked --(R a) => a;
         public static R operator --(R a) => a;
     }
     ```
   - record struct — fixture `13`, compiles:
     ```csharp
     public record struct R(int X)
     {
         public void operator >>>=(int x) { }
         public static R operator >>>(R a, int x) => a;
     }
     ```
   - union — fixture `12`, compiles:
     ```csharp
     union U(int, string)
     {
         public void operator ++() { }
         public static U operator --(U a) => a;
     }
     ```
   RH7103-001 names all three containers. Under B1 each has exactly one output: reported.
3. The same token on both sides — fixture `11`, compiles. `operator ++` is reported:
   ```csharp
   public class C
   {
       public void operator ++() { }
       public static C operator ++(C a) => a;
   }
   ```
4. Instance operators with further modifiers — fixture `04`, compiles. In `B`, `operator +` is reported. In `D`, `operator -` is reported.
   ```csharp
   public abstract class B
   {
       public abstract void operator +=(int x);
       public virtual void operator -=(int x) { }
       public static B operator +(B a, int x) => a;
   }
   public class D : B
   {
       public override void operator +=(int x) { }
       public sealed override void operator -=(int x) { }
       public static D operator -(D a, int x) => a;
   }
   ```
   The same holds for `readonly` in a struct (fixture `03`, compiles) and for `extern` (fixture `10`, compiles).
5. An instance operator with a default body in an interface — fixture `08`, compiles. `operator +` is reported. Both members are public by default (SHARED-ORDACC-002).
   ```csharp
   public interface I
   {
       void operator +=(int x) { }
       static I operator +(I a, int x) => a;
   }
   ```
6. A conversion operator without `static` (FC-016), which is CS0558 and is covered by B1 — fixture `02`. It fails with exactly "error CS0558: User-defined operator 'C.implicit operator int(C)' must be declared static and public". `explicit operator long` is reported, on the `operator` keyword (RH7103-005). The fix output keeps the same single CS0558 error.
   ```csharp
   public class C
   {
       public int V;
       public implicit operator int(C c) => c.V;
       public static explicit operator long(C c) => c.V;
   }
   ```
7. A `static` that a conditional directive puts in an operator's modifier list (RH7103-001, SHARED-DIAG-008) — fixture `05`, compiles. Without `DEBUG`, `operator +` is reported and no fix is offered. With `DEBUG`, it is an instance operator (CS0558 in that build) and nothing is reported. Until now an operator's modifiers were never read, so this member kind is new to the mechanism. The mechanism itself is pinned for fields by `ConditionalDirectiveInTheModifierListOfAStaticMemberKeepsTheReportAndWithholdsTheFix`.
   ```csharp
   public class C
   {
       public int V;
       public void operator +=(int x) { V += x; }
       public
   #if !DEBUG
           static
   #endif
           C operator +(C a, int x) => a;
   }
   ```
8. Explicit interface implementations of an increment operator (FC-024) — fixture `06`, compiles. `I<C>.operator --` is reported (SHARED-ORDACC-004).
   ```csharp
   public interface I<T> where T : I<T>
   {
       void operator ++();
       static abstract T operator --(T a);
   }
   public class C : I<C>
   {
       void I<C>.operator ++() { }
       static C I<C>.operator --(C a) => a;
   }
   ```
   The negative side: an explicit `void I<C>.operator +=` followed by `public static C operator +` is not reported, because the two are in different accessibility groups.
9. An extension block with an increment operator — fixture `09`, compiles. `operator --` is reported. The spec shows only `+=`.
10. Optional, kind-independent: an operator cell of the directive matrix. A `#if` group around a member between the instance operator and the static operator gives "reported, no fix" (SHARED-ORDER-008).

Every fixture above lives under `/tmp/skeptic-rh7103/` and is quoted with its body, except `03`, `09`, and `10`:
- `03` is fixture `04`'s shape in a `struct S` with `public readonly void operator +=(int x) { }` and `public static S operator +(S a, int x) => a;`.
- `09` is the spec's RH7103-010 example with `public void operator ++() { c.V++; }` and `public static C operator --(C a) => a;`.
- `10` is the issue input with `public extern void operator +=(int x);` and `public static extern C operator +(C a, int x);`.

**Not a member:** a non-public instance operator (fixture `01`, CS9308). C# requires instance operators to be public, so only the public and explicit-interface accessibility groups take part. The analyzer would still group a CS9308 operator by its written accessibility. That is RH7103-003 unchanged, and no new requirement is needed.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Core` `OrderingDeclarationUtilities.IsStatic` | Must change. It is the one owner of the decision for both the analyzer and the fix. |
| RH7103 analyzer | Behavior must change, through the Core helper. It has no private copy of the decision. |
| RH7103 code fix and Fix All | Behavior must change, through the same helper (`TryGetTargetMember`). The move and its guards must stay. |
| Shared move guard (`HasInitializer`/`IsLayoutField` in `OrderingDeclarationUtilities`), other ordering rules (RH7102, RH7109, RH7110, RH7309) | Must stay. No outcome changes for operators (see above). |
| Formatter, CLI | Not involved. |
| Rule page `documentation/rules/RH7103.md` | Must stay. It names no member kind. |
| Tests | Must change: new RH7103 tests (above). The existing tests stay green unchanged. |

## Refuse option

The refuse option is A: keep every operator static. The maintainer rejected it (1B). The narrower option B2, a list of operator kinds, was rejected too (2B1).

The requested change costs a few production lines in one existing helper (lines 177-181 of `OrderingDeclarationUtilities.cs` today). It adds no new type, no new mechanism, and no guard.

Withholding the fix for operators is not a sensible refusal: the move is the generic member move, and nothing operator-specific makes it unsafe.

Declaring a shape unsupported is not an option here. The change is a classification inside an analyzer. No formatter phase or code fix carries a special case for this shape, so a declaration would delete nothing (`sdd/policy.md`, *Special cases do not grow the source*: "A shape that deletes nothing is not declared").

The input class is rare: C# 14 instance operators are new, and CS0558 code is transient editor state. That does not matter for the decision, because the change is cheaper than any refusal. No simpler option exists.

## Output questions

_None._ Every candidate above has exactly one output under the answered pattern of 1B and 2B1: "a member is static exactly when it carries `static`". That covers records, record structs, unions, further modifiers, interface default bodies, conversion operators (CS0558), the directive-split modifier list, explicit implementations, and extension-block increment operators. The lead records these as covered cases.

## Internal choices

- The change doc's header `Affected requirements` lists RH7103-002, -006, and -010. The spec diff also adds a `checked` Fix All example to RH7103-008 (hunk `@@ -414` in `git diff 6f000d2 0ad2a61 -- sdd/specs/analyzer/RH7103.md`), and the spec author's handover lists -008 as changed. Recommendation: add RH7103-008 to the header. This is a status-and-header follow-up to the spec author, and nothing visible changes.
- A Core unit test of `IsStatic` on the operator types (`tests/Reihitsu.Core.Test/OrderingDeclarationUtilitiesTests.cs`, which covers the helper directly), against analyzer tests only. Recommendation: analyzer tests carry the requirements, and a Core test is optional. Neither choice changes visible output.

## Issue goals

The issue (`agent-filed`) asks only for the A/B decision and, under B, the existing fix. Both goals stand, and the maintainer decided them.

The issue's "Proposed Solution" shows its fixed output with the `{|RH7103:+|}` markup still in it. That is a typo in the issue and is not a goal. The spec's RH7103-006 example is correct. Nothing visible is affected.

## Architecture findings

_None._ The decision has one owner, `OrderingDeclarationUtilities.IsStatic`, which the analyzer and the fix share. RH7109's own `static` checks cover fields only and do not decide operators.

## Follow-up candidates

- Minor, spec wording, nothing visible: the `Why:` of RH7110-005 (`sdd/specs/analyzer/RH7110.md`, line 199) cites CS0558 as the error that makes every operator public. For a C# 14 instance operator the compiler reports CS9308 instead (fixture `01`, observed above). The statement "every operator must be public" still holds. Only the cited error ID is incomplete. The lead may drop this.
