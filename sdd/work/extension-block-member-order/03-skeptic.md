Role: skeptic
Commit: 7453f57
Verdict: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from thoenissen/Reihitsu#1845, `00-lead.md`, `01-spec-author.md`, `02-spec-author.md`, and the spec diff `git diff origin/main...HEAD`.

## Premise

The premise is real. The analyzer and the RH7103 code fix reach it in any file that has a C# 14 extension block. The CLI only formats, and the formatter does not judge member order.

- Code: `RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer.Initialize` and `RH7110MembersMustBeOrderedByAccessibilityAnalyzer.Initialize` register class, struct, interface, record, record struct, and union. They do not register `SyntaxKind.ExtensionBlockDeclaration`. In the containing class, `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup` gives the block itself `None` (SHARED-ORDACC-005), so nothing on `main` looks inside the block.
- Run: `scripts/apply-fix.sh RH7103 /tmp/skp/premise` on `main`. On the issue's input, `01-block.cs`, it gives `no-diagnostic` under LF and CRLF:
  ```csharp
  public static class E
  {
      extension(int value)
      {
          public int Twice() => value * 2;

          public static int Zero() => 0;
      }
  }
  ```
  The same members in a class, `02-class.cs`, are `fixed (1 action(s), 1 iteration(s))` under LF and CRLF:
  ```csharp
  public class C
  {
      private int _value;

      public int Twice() => _value * 2;

      public static int Zero() => 0;
  }
  ```
  The fix moves `Zero` in front of `Twice`.
- The issue's account is wrong for RH7105 and RH7106. They register by member kind and already check block members (01-spec-author.md, run). The account holds for RH7110, as its registration shows.

What an extension block can hold in code that compiles decides what the two rules can reach. I compiled each kind with `scripts/compile-fixture.sh /tmp/skp/kinds` and `/tmp/skp/acc`:

| Member in an extension block | Result |
|---|---|
| instance and static method; instance and static property (`01`, `02`) | compiles |
| instance indexer (`03`); a `static` indexer (`acc/01`) | compiles; CS0106 |
| static operator (`04`); C# 14 instance compound-assignment operator `public void operator +=(int x)` (`11`); instance `public void operator ++()` (`acc/08`) | compiles |
| conversion operator, event, nested type, constructor, delegate, finalizer, initialized auto-property (`05`–`08`, `13`, `14`, `acc/02`) | CS9282 |
| `partial` method, also in a `partial` class (`09`) | CS0751 |
| instance member in `extension(int)` with no parameter name (`10`) | CS9303 |
| `protected`, `protected internal`, `private protected` (`acc/03`); `file` (`acc/06`) | CS9302; CS0106 |
| member with no modifier, called inside `E` (`acc/04`); called from another class (`acc/05`) | compiles; CS1061 |
| a block in a nested, generic, or non-static class (`cand/01`–`03`) | CS9283 |

Consequences:

- A block sits directly in a top-level, non-generic static class.
- The accessibilities in a block are `public`, `internal`, and `private`. A member with no modifier behaves as `private`, which confirms SHARED-ORDACC-002 as drafted.
- RH7103-010 can report methods and properties only:
  - Indexers are instance-only.
  - RH7103-002 counts every operator as static.
- RH7110-006 can report methods, properties, and indexers. Operators must be `public` (CS0558).

## Mechanism and candidates

_N/A._ This is a behavior change. The dispatch is the analyzers' `RegisterSyntaxNodeAction` kind list. The candidates come from `OrderingDeclarationUtilities.GetMemberKind`, cut down to the kinds that compile, listed above.

## Breaking inputs

Failure classes that reach the change:

- FC-016 and FC-027: a new parent kind for the handled member.
- FC-003: both sides of the block boundary and of the region boundary.
- FC-004, FC-019, FC-020: the RH7103 fix moves members inside a block.
- FC-007: the fix silences its own diagnostic in one pass.
- FC-008: Fix All with a containing-type move across a block that has its own diagnostic.
- FC-009 seen from the other side: the fix must be offered for a block member, not silently withheld.
- FC-024: a `partial` containing class.
- FC-031: a stale doc comment, below.

The RH7103 fix reaches the block through `OrderingDeclarationUtilities.TryGetContainingTypeAndMember`. That method picks the first ancestor member whose parent is a `TypeDeclarationSyntax`. `TypeMemberOrderingCodeFixProviderBase.IsMoveSafe` then needs `semanticModel.GetDeclaredSymbol(<containing declaration>) is INamedTypeSymbol`, or the fix is withheld without a word. I did not run either for a block. The analyzer is not registered for blocks yet, so no entry point reaches them. The test of RH7103-010's first example settles both, because it asserts that the fix is offered.

Matrices that apply:

- *Parents of the handled node*: the new cell is the extension block. CS9283 limits it to one nesting level, directly in a top-level static class.
- *Trivia in a gap* and *Documentation-comment ownership*: the fix moves whole lines inside the block.
- *Picking the last element*: the fix targets the first instance member of the group.

The guards are shared with classes. `OrderingMoveSafety` and `OrderingDeclarationUtilities.ChangesMemberOrder` take the containing declaration's `Members`. Class tests already pin each trivia and directive cell, for example:

- `NoCodeFixWhenDirectivesAreInLeadingTrivia`
- `NoCodeFixWhenPragmaDirectivePrecedesMovedMember`
- `FixAllMovesOnlyTheStaticMembersWhoseSpansHoldNoConditionalDirective`
- `NoCodeFixWhenADocumentationCommentBehindCodeDocumentsTheMovedDeclaration`
- `ConditionalDirectiveInTheModifierListOfAStaticMemberKeepsTheReportAndWithholdsTheFix`

A block needs one cell per guard family, to show the guards read the block's list. It does not need the whole matrix again. A block holds no field and no initialized property, so the initializer-order and layout parts of SHARED-ORDER-007 cannot be reached.

Candidate inputs. Every one compiles (`scripts/compile-fixture.sh /tmp/skp/cand`), and every one gives `no-diagnostic` for RH7103 on `main` (`scripts/apply-fix.sh RH7103 /tmp/skp/cand`), except where noted:

| # | Input | Expected under the spec diff | Existing test |
|---|---|---|---|
| 1 | Issue input above (RH7103-010 example 1) | `Zero` reported; fix moves it in front of `Twice`; offered and converges in one pass | none found |
| 2 | RH7103-010 example 2 (no-modifier method; property kind; Fix All over two diagnostics) | `Zero` and `Blank` reported; Fix All output as in the spec | none found |
| 3 | No-modifier instance method, then `public static` method | not reported (other accessibility group); the other side of row 2 | none found |
| 4 | RH7103-010 example 3 / change-doc entry 4 (other block with the same receiver, member of `E`) | not reported | none found |
| 5 | Two blocks with different receivers, each with an instance member then a static one, and Fix All | each block reported and fixed on its own | none found |
| 6 | `cand/05`: a `#region Extensions` in `E` around the whole block that holds `Twice`, then `static Zero` | `Zero` reported and fixed; the class's region does not split the block's members | none found |
| 7 | Change-doc entry 5 / SHARED-ORDER-004 block example (two top-level regions in the block) | not reported (pending the output question below) | none found |
| 8 | `cand/06`: `static Zero` in a region nested in the block's top-level region `Members`, which holds `Twice` | `Zero` reported; fix withheld (SHARED-ORDER-004: `#region Factories` in front of `Zero` would move without its partner) | class form: `StaticMemberInANestedRegionIsComparedWithTheRestOfItsTopLevelRegion`; block: none found |
| 9 | `cand/10`: `#if DEBUG` member between the target `Twice` and `static Zero` | `Zero` reported; fix withheld (SHARED-ORDER-008) | none found |
| 10 | `cand/08`: a `///` summary on both block members | `Zero` moves with its own `///` summary | none found |
| 11 | `cand/09`: generic block `extension<T>(List<T> list)` with instance `IsEmpty`, then static `Create` | `Create` reported and fixed | none found |
| 12 | `cand/07`: `class Options`, then the block with instance `Twice` and static `Zero`, then `static class Cache`; Fix All | both `Zero` (block) and `Cache` (`E`) are fixed. Today only `Cache` is reported, and the fix gives `Cache, Options, block` | `FixMovesAStaticNestedTypeInFrontOfTheInstanceNestedTypeBehindAnExtensionBlock` pins the `E` side only |
| 13 | RH7110-006 example 1 (no modifier, `internal`, `public`) | `Thrice` and `Half` reported | none found |
| 14 | RH7110-006 example 2 (two blocks, member of `E`) | not reported | none found |
| 15 | `cand/04`: `private int this[int i]`, then `public int this[string s]` in a block | `this` of the second indexer reported by RH7110 | none found |
| 16 | SHARED-ORDACC-002 block example (`int Twice`, `private int Thrice`, `public int Half`) | only `Half` reported | none found |
| 17 | `partial static class E` with a block in each part; a public member in part 2's block after a private one in part 1's block | not reported (each block is checked on its own) | none found |
| 18 | Existing block tests (one member per block) | unchanged | `NestedTypesAfterAnExtensionBlockAreNotReported` (RH7103 and RH7110), `StaticNestedTypeWithoutModifierAfterAnExtensionBlockIsNotReported`, `ExtensionBlockAfterAPrivateNestedTypeIsNotReported`, `NestedTypesAreComparedAcrossAnExtensionBlock` |

Row 12: the analyzer on `E` does not report a block member, and the analyzer on the block does not report a member of `E`. Neither appears in the other's `Members`.

FC-031: `RegionDirectiveUtilities.GetOwningTypeDeclaration` says it returns the innermost "class, struct, interface, record, record struct, or enum declaration". It returns any `BaseTypeDeclarationSyntax`, and RH5404's existing extension-block tests show the block is one. A region between a block's members belongs to the block only because of that. After this run the drafted SHARED-ORDER-004 relies on it. The doc comment already describes less than the code does, and it becomes load-bearing. Correcting it is a comment-only adjacent fix in a component the run reads.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH7103 analyzer | must change: it does not look at a block today |
| RH7110 analyzer | must change: same |
| RH7103 code fix (`TypeMemberOrderingCodeFixProviderBase`, the provider's `TryGetTargetMember`) | must give the RH7103-010 outputs. Whether its code changes depends on the two unrun Roslyn facts under *Breaking inputs*. |
| Fix All (`DocumentOrderFixAllProvider`) | must stay; rows 2, 5, and 12 cover it |
| `Reihitsu.Core` | must stay in behavior. `GetOrderingAccessibilityGroup` already gives a block member with no modifier `Private`: its parent is not an interface. `GetTopLevelRegions` / `GetOwningTypeDeclaration` already give a block its own regions. Doc comment: FC-031 above. |
| RH7102, RH7104, RH7105, RH7106, RH7109 | not involved (decision 1). I add evidence: `partial` members in a block are CS0751, RH7104 registers partial type declarations only, and RH7109 reads only `FieldDeclarationSyntax`. |
| Region rules (RH73xx), SHARED-TYPEREGION | not involved |
| Formatter, CLI | not involved. Member order is not a formatter decision (FC-014 does not apply), and the RH7103 fix is a text move that does not call `ReihitsuFormatter`. |
| Rule pages RH7103, RH7110 | must change (done in the spec diff) |
| Architecture tests | `RequirementCoverageTests` needs tests tagged RH7103-010 and RH7110-006. `TypeDeclarationKindsTests` is unchanged. |

## Refuse option

- **Leave the blocks unchecked** (the issue's own B). The maintainer rejected it (answers 1A and 2A). Its cost is no production change, but blocks with several members are ordinary C# 14 code, not a rare class. Refusing would leave them permanently unchecked, while RH7105 and RH7106 already check the same members.
- **The requested change.** Reading the code, it needs the block kind in two registration lists. The shared helpers already decide default accessibility and region ownership for a block (*Surfaces*). The size can grow only if the two unrun Roslyn facts fail.
- **Declare a shape unsupported.** Not an option. The change adds no special case, guard, or refusal, so there is nothing to delete.
- **Simpler options.** None:
  - Narrowing to one of the two rules is already decided by the maintainer.
  - No new guard is called for, so no Core helper has to be found.

## Output questions

One question is open. The lead already holds it for batch 2 (00-lead.md, *State*). I agree it is not covered by answers 1A, 2A, and 3A: no region inside a block was shown. Here it is with both sides of the boundary.

**1 · RH7103 · Static elements must appear before instance elements, and RH7110 · Members must be ordered by accessibility — regions inside an extension block**

Input:
```csharp
public static class E
{
    extension(int value)
    {
        #region Instance

        private int Twice() => value * 2;

        #endregion

        #region Shared

        public static int Zero() => 0;

        public int Thrice() => value * 3;

        #endregion
    }
}
```

Before (`main`): not reported.

After, A (recommended): not reported. Each region inside a block is checked on its own, as in a class.

After, B: the regions inside a block are ignored, and RH7110 reports `Zero` and `Thrice`. RH7103 reports nothing, because `Twice` is private and `Zero` public.
```csharp
public static class E
{
    extension(int value)
    {
        #region Instance

        private int Twice() => value * 2;

        #endregion

        #region Shared

        public static int {|RH7110:Zero|}() => 0;

        public int {|RH7110:Thrice|}() => value * 3;

        #endregion
    }
}
```

The other side of the boundary is the same under A and B. A region in the class around the whole block does not split the block's members:
```csharp
public static class E
{
    #region Extensions

    extension(int value)
    {
        public int Twice() => value * 2;

        public static int {|RH7103:Zero|}() => 0;
    }

    #endregion
}
```
The fix gives:
```csharp
public static class E
{
    #region Extensions

    extension(int value)
    {
        public static int Zero() => 0;

        public int Twice() => value * 2;
    }

    #endregion
}
```

Why A: a block is checked as a class is, and the author who put regions in the block chose that outline as they would in a class.

## Internal choices

1. **SHARED-ORDER-004's new sentence restates the type-region definition without its conditions.** SHARED-TYPEREGION-006 defines a type's top-level regions only when:
   - every region directive lies inside executable code or between declarations;
   - none lies inside a nested extension block;
   - no pair crosses a member's start or end.

   The new block sentence in SHARED-ORDER-004 has none of these conditions. So it decides, for a block, rare shapes that the type definition leaves open: a region directive in the block's header in front of `{`, which the formatter already refuses, and a pair whose `#endregion` lies inside a member.

   Recommended: define the block's top-level regions by reference, "as SHARED-TYPEREGION-006 states for a type declaration, with the block in place of the type". Do not add the block to SHARED-TYPEREGION-006's scope for the region rules.

   Consequence: no output changes for code people write, and those rare shapes stay unspecified as they are for types. The alternative keeps a second statement that has already drifted, and a test derived from it could fail against the shared region helper over a shape nobody writes.
2. **The containing type's region scope once a block holds a region.** SHARED-ORDER-004 refers to SHARED-TYPEREGION-006 for a type, and SHARED-TYPEREGION-006's condition excludes a type with a region inside a nested extension block. So as soon as one block of `E` holds a region, which the run's own example does, the spec no longer states `E`'s own region scope. Its ownership sentence also lists no extension block.

   Recommended: one sentence in SHARED-ORDER-004 saying that a region between a block's members belongs to the block, not to the containing type. That is what `GetOwningTypeDeclaration` computes. Consequence: nothing visible.

## Issue goals

The issue is `agent-filed`.

- **Drop RH7102, RH7104, RH7105, RH7106, and RH7109.** I agree with decision 1 and add evidence:
  - CS0751 for `partial` members in a block.
  - RH7104 registers only partial type declarations.
  - RH7109 compares only fields, which a block cannot hold (CS9282).
  - RH7105 and RH7106 already check block members.

  Dropping them changes no visible output.
- **The issue's recommendation B, and its "Why B"** ("an extension block holds no state of its own"): the maintainer answered A. The state argument concerns fields, which only the dropped rules compare.
- **"Should include a code fix: yes, the existing fix where it applies"**: met. RH7103 keeps its fix, and RH7110 has none.
- The PR can state `Closes #1845`, since the issue's purpose is met for the rules that can reach compiling code.

## Architecture findings

None in code. The two components that place a member's regions, the analyzers and the RH7103 fix, use the same `RegionDirectiveUtilities` helpers. In the spec draft, Internal choice 1 meets the third structural cause in `findings.md`: one rule, the top-level regions of a declaration, is stated in two places, and the statements already differ in their conditions. Nothing in code disagrees yet, so I filed it as an internal choice for the spec author. The lead may classify it.

## Follow-up candidates

1. **RH7103-002 counts every operator as static, but C# 14 instance operators are not.** This affects classes as much as blocks, so it is outside the run's issue. Inside a block the unchanged RH7103-002 decides it, so nothing in the run is in question.

   Evidence: `07-class-compound.cs` compiles (`scripts/compile-fixture.sh /tmp/skp/acc`), and `scripts/apply-fix.sh RH7103 /tmp/skp/op` gives `no-diagnostic` under LF and CRLF.

   **RH7103 · Static elements must appear before instance elements — a static operator after an instance compound-assignment operator**

   Input:
   ```csharp
   public class C
   {
       public int V;

       public void operator +=(int x) { V += x; }

       public static C operator +(C a, int x) => a;
   }
   ```
   Before (`main`): not reported.

   After, A: not reported (unchanged). Every operator counts as static.

   After, B (recommended): `operator +` is reported, and the fix moves it in front of `operator +=`.
   ```csharp
   public class C
   {
       public int V;

       public static C operator {|RH7103:+|}(C a, int x) => a;

       public void operator +=(int x) { V += x; }
   }
   ```
   Why B: C# 14 compiles `operator +=` and `operator ++()` without `static` as instance members, so RH7103-002's statement that "operators are always static" no longer holds.

   Under B, an instance operator before a static operator in a class or a block would start being reported.
2. **SHARED-TYPEREGION-006 does not define the top-level regions of a type whose nested extension block holds a region, and its ownership sentence leaves the extension block out.** It is low priority and only a spec gap for the region rules (RH7305, RH7311, …). The code gives the block's regions to the block, and the output does not look wrong. If the lead takes internal choice 2, the ordering-rule side is closed in this run.

## Fixtures quoted

These are the candidate fixtures whose results are stated above and are not quoted elsewhere in this handover. `/tmp/skp` is deleted. Each one compiles, and each gives `no-diagnostic` for RH7103 on `main`, except `cand/07`, whose `E` side is fixed today as row 12 states.

`cand/04` (RH7110, indexers):
```csharp
public static class E
{
    extension(int value)
    {
        private int this[int i] => value + i;

        public int this[string s] => value + s.Length;
    }
}
```

`cand/06` (nested region):
```csharp
public static class E
{
    extension(int value)
    {
        #region Members

        public int Twice() => value * 2;

        #region Factories

        public static int Zero() => 0;

        #endregion

        #endregion
    }
}
```

`cand/07` (Fix All, `E` and block):
```csharp
public static class E
{
    class Options
    {
    }

    extension(int value)
    {
        public int Twice() => value * 2;

        public static int Zero() => 0;
    }

    static class Cache
    {
    }
}
```

`cand/08` (documentation comments): the issue input with `/// <summary>E</summary>` on `E`, `/// <summary>Extensions</summary>` and `/// <param name="value">Value</param>` on the block, and `/// <summary>…</summary>` plus `/// <returns>…</returns>` on each of `Twice` and `Zero`.

`cand/09` (generic block):
```csharp
using System.Collections.Generic;

public static class E
{
    extension<T>(List<T> list)
    {
        public bool IsEmpty() => list.Count == 0;

        public static List<T> Create() => new();
    }
}
```

`cand/10` (conditional member in the crossed span):
```csharp
public static class E
{
    extension(int value)
    {
        public int Twice() => value * 2;

#if DEBUG
        public int Debug() => value;
#endif

        public static int Zero() => 0;
    }
}
```
