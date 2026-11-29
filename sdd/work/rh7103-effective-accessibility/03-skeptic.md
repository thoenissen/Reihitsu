Role: skeptic
Commit: a284492
Verdict: output question

The change itself should go ahead as specified: the premise holds and the maintainer has decided its shape (1A, 2A, 3A). The draft leaves two shapes undecided, and for one of them it rests on a false fact. Both are new output questions for batch 2, alongside the spec author's open question 1 in `02-spec-author.md`. The change doc also leaves out one visible change: the code fix moves already-reported members to a different place.

Inputs: thoenissen/Reihitsu#968 and both comments (agent text), `00-lead.md`, `01-spec-author.md`, `02-spec-author.md`, the spec diff and change doc (`git diff origin/main...HEAD`), `OrderingDeclarationUtilities`, the RH7102/RH7103/RH7109/RH7110 analyzers and the RH7103 code fix, `TypeMemberOrderingCodeFixProviderBase`, and the existing tests of the four rules. My prompt carried no intended fix, cause, or verdict.

All fixtures below sit in the scratchpad (`/tmp/claude-0/-home-user-Reihitsu/21bbfe78-459d-5cfc-b969-a42ed5799fc0/scratchpad/fx/`), outside the repository. Each was run on the branch, which carries no production change, so every "today" result is `main`'s behavior.

## Premise

Real. A user reaches it by building code with the analyzers. The diagnostics and fix results are a visible surface, and no formatter or CLI path is involved.

- The issue's first example: `scripts/apply-fix.sh RH7103 fx/premise` gives `issue1.cs [LF|CRLF] == fixed (1 action(s), 1 iteration(s))` and moves only `static int _d;` in front of `int _a;`. `_b` is not reported. The constructor example (`issue2.cs`) gives `no-diagnostic` under both line endings. This matches the issue's "Actual Behavior".
- Cause, from the code: `OrderingDeclarationUtilities.GetAccessibilityGroup` returns `OrderingAccessibilityGroup.None` for a member without a modifier. The RH7102, RH7103 analyzers and code fixes and the RH7110 analyzer use it. The RH7110 analyzer skips `None`. RH7109 uses `GetEffectiveAccessibilityGroupForReadonlyOrdering`, which maps `None` to `Public` only in an interface.
- More evidence that today's grouping is inconsistent: RH7103's result depends on whether RH2004's fix has run. `fx/rh2004/a.cs`:
  ```csharp
  public class C
  {
      int _a;
      private static int _b;
  }
  ```
  RH7103 does not report `_b`. `scripts/apply-fix.sh RH2004` rewrites `int _a;` to `private int _a;`. On that result (`b.cs`), `scripts/apply-fix.sh RH7103` gives `fixed` and moves `_b` in front of `_a`. So in a class, every diagnostic the change adds is one that already appears once RH2004's own fix is applied.
- No regression is claimed. The triage comment reclassified the issue as an extension of RH7103-003 ("written accessibility"), and I agree: this is a behavior change, not a bug.

## Mechanism and candidates

This is a behavior change, so there is no defect mechanism to state. What follows is the candidate set the change decides, derived from the dispatch code.

- **Dispatch.** The four analyzers register `ClassDeclaration`, `StructDeclaration`, `InterfaceDeclaration`, `RecordDeclaration`, `RecordStructDeclaration`, and `UnionDeclaration`, and walk `TypeDeclarationSyntax.Members`. The group comes from `GetMemberKind`, which maps every `BaseTypeDeclarationSyntax` to `Type`, and from `GetAccessibilityGroup`.
- **Members that can carry no accessibility modifier**, each with its defining type:
  - static constructor: `ConstructorDeclarationSyntax` with `static`. Decided by SHARED-ORDACC-003.
  - explicit interface implementation: `ExplicitInterfaceSpecifier` on `MethodDeclarationSyntax`, `PropertyDeclarationSyntax`, `IndexerDeclarationSyntax`, `EventDeclarationSyntax`, `OperatorDeclarationSyntax`, `ConversionOperatorDeclarationSyntax`. Decided by SHARED-ORDACC-004.
  - destructor: `DestructorDeclarationSyntax`. At most one per type and never static, so no comparison changes. `DestructorsDoNotCrashAnalyzer` pins that it is handled.
  - **extension block: `ExtensionBlockDeclarationSyntax`, a `TypeDeclarationSyntax`, so its kind is `Type`.** The spec author's internal choice says extension blocks are "in no compared kind". That is false: RH7103 compares one today (output question 1 below).
- **Members that can carry a modifier but often don't:** every other kind. The case the spec misdescribes is a `partial` nested type declared in several parts, which takes its accessibility from another part (output question 2). Partial methods and partial properties are no such case. `fx/partial/partialmethod.cs` and `partialprop.cs`, which give the two parts different modifiers, fail with `CS8799: Both partial member declarations must have identical accessibility modifiers` (`scripts/compile-fixture.sh fx/partial`).
- **Containers that decide the default** (SHARED-ORDACC-002, "directly contains"). `scripts/compile-fixture.sh fx/compile` confirms the language facts the spec relies on:
  - `union.cs`: `int Helper()` in `union U(int, string)` is private (`CS0122: 'U.Helper()' is inaccessible`).
  - `ifacenested.cs`: `static int Count;` in an interface is public (no error), and `void Run()` in a class nested in an interface is private (`CS0122: 'I.N.Run()' is inaccessible`).

## Breaking inputs

Failure classes that reach the change:

- FC-002 — the qualifier "directly" contains must become `Parent` in the predicate. The test is a class nested in an interface.
- FC-003 — each new boundary needs a test on both sides: a member with or without a modifier on each side, and a static constructor in front of or behind the instance constructors.
- FC-015 and FC-016 — two owners of the group decision; see *Architecture findings*. The same cause exists in four rules.
- FC-024 — partial types and members, explicit interface implementations, and static interface members.
- FC-009 — a static-constructor diagnostic for which the fix finds no target, if the analyzer's group and the fix's target search disagree.
- FC-020 — an `#if` around an accessibility modifier.
- FC-007 — an RH7103, RH7102, or RH7109 move that raises RH7110. This holds by reasoning: the target has the moved member's accessibility, so any later member of broader accessibility is already reported.
- FC-031 — the XML summaries of `GetAccessibilityGroup`, `GetEffectiveAccessibilityGroupForReadonlyOrdering`, and the RH7110 analyzer's skip of `None`.

FC-013 and FC-014 do not apply. The formatter does not judge member order: `rg` finds no ordering code in `src/Reihitsu.Formatter`.

Matrices that apply:

- *Parents of the handled node*: the parent axis is the container kind.
- *Picking the last element*: the fix moves the member in front of the first member of its group.

The trivia and documentation matrices do not apply. The change does not alter how a member is moved, only which pairs are compared, and the existing SHARED-ORDER tests pin the move.

Candidate inputs. The first column is the input, the second the existing test that pins it or "none found" (`coverage-first.md`).

| Input | Existing test |
|---|---|
| Parent axis, SHARED-ORDACC-002, a member without a modifier after one with `private` (or `public` in an interface), one cell per container: class, struct, record, record struct, union, interface, class nested in an interface | RH7109 interface: `MixedImplicitAndExplicitPublicInterfaceFieldsAreDetectedAndFixedWhenSafe`. Every other cell: none found |
| RH7102 `int _a; private const int K = 1;` → reported | `PrivateConstantAfterFieldWithoutAccessibilityModifierIsNotReported` asserts the opposite; update it |
| RH7102 interface `static int Count; public const int Max = 1;` → reported | none found |
| RH7102 other side: `int _a; public const int K = 1;` → not reported | none found |
| RH7103 the issue's first example, Fix All → `_b, _d, _a, _c` | none found |
| RH7103 interface `void Run(); public static void Create() {}` → reported | none found (`StaticAbstractInterfaceMemberIsReported` covers only the both-without-modifier case) |
| RH7103 other side: `int _a; public static int B;` → not reported | none found |
| RH7103 fix target (*Picking*): `private int _x; int _a; static int _b;`. Today the fix moves `_b` in front of `_a` (`fx/target/t.cs`, `apply-fix.sh RH7103` → `fixed`, `static int _b;` inserted between `_x` and `_a`). Under the draft it moves in front of `_x` (RH7103-006) | none found |
| RH7103-009: static constructor after one instance constructor of each accessibility (`public`, `private`, `protected`, `internal`, no modifier) → reported and fixed | none found |
| RH7103-009 *Picking*: three instance constructors whose first is not `public` (`private C(int)`, `C(string)`, `public C()`), then `static C()` → moved in front of `private C(int)` | none found |
| RH7103-009 other side: `static C()` in front of every instance constructor → not reported; static constructor in another top-level region → not compared | none found |
| RH7110-005: `static C()` before and after `public C()` → not reported in either order | none found |
| SHARED-ORDACC-004 / RH7110-005: explicit implementation (method; and property, e.g. `int I.P => 0;`) next to `public` and `private static` members → not reported by RH7103 or RH7110 | none found |
| Change doc §4: `void I.M() {}` then `static void N() {}` → no longer reported | none found that asserts it either way; check existing tests for a reliance on it |
| Static explicit implementation after an instance one (`02-spec-author.md`, output question 1) | waits for the answer |
| Partial method `partial void Log();` then `private static void Create() {}` → reported (spec example) | none found |
| FC-020: target whose modifier is in an `#if` (below) with `private static int _b;` → reported in the build without the symbol, fix withheld | the analogous `static` case: `NoCodeFixWhenACrossedFieldIsStaticOnlyInAGroupInFrontOfItsFirstToken` (RH7102, RH7103); for the accessibility modifier none found |
| SHARED-ORDACC-001: `internal protected` and `protected internal` are one group | RH7109 `CompoundAccessibilitiesAreOneGroupRegardlessOfKeywordOrder`; tag it instead of writing a new one. RH7103: none found |
| RH7109 `int _count; private readonly int _id;` → reported | `ImplicitAndPrivateClassFieldsDoNotProduceDiagnostics` asserts the opposite; update it |
| RH7110 class `int _a; public int B;` → reported; other side `public int B; int _a;` → not reported | none found |
| RH7110 interface `private void Helper() {} void Run();` → reported | none found |
| Extension block, split partial nested type | wait for output questions 1 and 2 |

The FC-020 probe, `fx/ifmod/a.cs` with `static int _b;`. Today it gives `no-fix-offered` under LF and CRLF, so the existing move guard already withholds the fix when the target's modifier sits in an `#if`:

```csharp
public class C
{
#if DEBUG
    public
#endif
    int _a;
    static int _b;
}
```

Existing tests that mix members with and without a modifier may change their fix target or their result. Two are named in the table. The test implementer should run the four rules' test classes as soon as the implementation exists, not only the new tests: the RH7103 suite uses `void Run()` next to `static void Reset()` and similar pairs in many fixtures.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH7102, RH7103, RH7109 analyzers | Must change: the group of a member without a modifier |
| RH7110 analyzer | Must change: stop skipping members without a modifier; skip static constructors and explicit implementations |
| RH7102, RH7103, RH7109 code fixes (`TryGetTargetMember`) | Must change: the target search must use the same group as the analyzer, including the RH7103-009 constructor case |
| Fix All (`DocumentOrderFixAllProvider`) | Must stay; follows the analyzer and the fix |
| `Reihitsu.Core` (`OrderingDeclarationUtilities`) | Must change: one group helper; `GetEffectiveAccessibilityGroupForReadonlyOrdering` becomes redundant |
| Move safety (`ChangesMemberOrder`, `MoveRangeContainsDirectives`, `OrderingMoveSafety`) | Must stay |
| Formatter, CLI | Not involved |
| Rule pages RH7102, RH7103, RH7109, RH7110 | Must change (in the diff) |
| Tests | Must change: new tests, plus the two existing tests named above |

## Refuse option

- **Refuse: no change.** RH7103-003 stays "written accessibility" and the issue is closed as working as specified. That costs no lines and leaves the inconsistency shown under *Premise*. The maintainer has already decided against it (1A, 2A).
- **Declaring a shape unsupported does not apply.** It refuses whole files in the formatter, and this change touches no formatter phase or code-fix formatting; members without a modifier are no formatter concern.
- **Simpler option within the change.** The default-accessibility decision is one expression: `Parent is InterfaceDeclarationSyntax ? Public : Private`. `GetEffectiveAccessibilityGroupForReadonlyOrdering` already makes it for interfaces, so generalizing that helper is the cheap path. The cost is about 30–50 production lines in Core, plus switching the call sites in three analyzers, three fixes, and RH7110's skip.
- **Existing helpers that make the same decision.** None is in `Reihitsu.Core`. The Analyzer project has `NamingAccessibilityClassifier.GetEffectiveAccessibility`, which is internal and folds `protected internal` into `Internal`, so it is not reusable as it stands. It also has `DocumentationAnalysisUtilities.HasImplicitPrivateAccessibility` and `DocumentationAnalysisUtilities.IsExplicitInterfaceImplementation`. Core cannot reference the Analyzer project; see *Architecture findings*.
- **The input classes are not rare.** Members without a modifier are common, at least where RH2004 is not followed, and interface members almost never carry one. Extension blocks next to nested types, and split partial nested types without a modifier in one part, are rare.

## Output questions

**1 · RH7103 Static elements must appear before instance elements / RH7110 Members must be ordered by accessibility — an extension block (`shape`)**

An extension block (C# 14) cannot carry an accessibility modifier. It is a member of its static class, and `GetMemberKind` puts it in the `Type` kind together with the nested types. SHARED-ORDACC-002 as drafted makes it `private`. Touches SHARED-ORDACC-002 and RH7110-005.

Input:
```csharp
public static class E
{
    extension(string s)
    {
        public bool IsEmptyText => s.Length == 0;
    }

    public class Options
    {
    }

    private static class Cache
    {
    }
}
```

Before (`main`): neither `Cache` nor `Options` is reported (`fx/oq/oq1.cs`: compiles, `apply-fix.sh RH7103` → `no-diagnostic` under LF and CRLF; RH7110 derived from its skip of `None`). Today the extension block counts as a member without a modifier. RH7103 compares it as an instance member of the `Type` kind, so a nested static type *without* a modifier after it is reported and moved in front of it. `fx/ext2/ext2.cs` (`extension(string s) { ... }` followed by `static class Cache { }`) gives `apply-fix.sh RH7103` → `fixed`, moving `Cache` in front of the block. RH7110 skips it.

After, A (recommended): the extension block takes part in no accessibility comparison, like a static constructor. Neither rule reports anything in the input, and the `ext2.cs` diagnostic is gone too.

After, B (the draft as written): the extension block counts as `private`:
```csharp
public static class E
{
    extension(string s)
    {
        public bool IsEmptyText => s.Length == 0;
    }

    public class {|RH7110:Options|}
    {
    }

    private static class {|RH7103:Cache|}
    {
    }
}
```
The RH7103 fix moves `Cache` in front of the extension block.

Why A: an extension block has no accessibility of its own (each of its members states one) and is neither a static nor an instance member. "Private" would ask for public nested types in front of extension blocks, with no code fix. A needs one cheap check, on the node kind.

**2 · RH7102, RH7103, RH7109, RH7110 — a `partial` nested type whose accessibility another part states (`shape`)**

C# lets one part of a partial type leave out the modifier. The type then has the accessibility the other part states. `fx/partial/splittype.cs` compiles, including `public static Outer.N Make() => new Outer.N();`, so `N` is public. SHARED-ORDACC-002 as drafted decides the group from the declaration alone, so it counts `N` as `private`, and its *Why* claims C# makes it private, which is false here. RH2004 skips partial types (`RH2004AccessModifierMustBeDeclaredAnalyzer.ShouldSkip`), so no other rule points at the missing modifier. SHARED-DOC-002 leaves this exact shape out of its coverage. Touches SHARED-ORDACC-002. Rare.

Input (`fx/split/split.cs` with `public class M` added in front of `S`):
```csharp
public partial class Outer
{
    public partial class N
    {
    }
}

public partial class Outer
{
    partial class N
    {
    }

    public class M
    {
    }

    private static class S
    {
    }
}
```

Before (`main`): not reported (`fx/oq/oq2.cs`: compiles, `apply-fix.sh RH7103` → `no-diagnostic` under LF and CRLF). RH7110 skips `N`, and `M` has no earlier member of a later accessibility.

After, A (the draft): `N` counts as `private` in the second part:
```csharp
public partial class Outer
{
    partial class N
    {
    }

    public class {|RH7110:M|}
    {
    }

    private static class {|RH7103:S|}
    {
    }
}
```

After, B (recommended): a `partial` type declaration without an accessibility modifier takes part in no accessibility comparison. Nothing is reported. This is a cheap check on the node's own modifiers.

After, C: the group is the accessibility the compiler gives the type (`DeclaredAccessibility` of its symbol), here `public`. `S` is not reported, and neither is `M`, because `public` after `public` is not out of order. This reads the computed result instead of modelling it, but the group helper and every code fix's target search would need the semantic model.

Why B: A reports a type as private when it is public, on a shape that no other rule asks the user to change. C is correct but threads the semantic model through every group decision for a rare shape. B refuses the rare class with a cheap check, as `sdd/policy.md` (*Special cases do not grow the source*) prefers. Its cost is that a single-part partial nested type without a modifier is not compared either, which is what RH7110 does today.

**3 · Already open: `02-spec-author.md` question 1 (static explicit implementation after an instance one).** I agree with recommendation A: keep today's report. It changes nothing for code that has no other member without a modifier.

**Gap in the change doc (no new question; it follows from 1A and the unchanged RH7103-006):** *Visible output changes* does not say that the fix moves an already-reported member to a different place. `fx/target/t.cs` shows it (see *Breaking inputs*): today `static int _b;` moves in front of `int _a;`, and after the change in front of `private int _x;`. The same holds for RH7102 and RH7109. Batch 2 should show it to the maintainer as part of the change doc.

## Internal choices

- **One group helper in Core replaces `GetEffectiveAccessibilityGroupForReadonlyOrdering`.** The issue's goal of comparing the two helpers is settled by this: RH7109's interface rule is a special case of SHARED-ORDACC-002. Recommend replacing it, not keeping two.
- **RH7103-009 amounts to "accessibility is not part of the group for constructors".** A static constructor is the only static member of the `Constructor` kind. Recommend that the analyzer and the fix both take that from one group-key helper, so the fix cannot miss its target (FC-009).
- **Spec structure (spec checker's call).** SHARED-ORDACC's header lists `Uses | RH7103-009, RH7110-005`, so a shared spec depends on rule requirements, and RH7110 `Uses` RH7103-009. The relation is internal, and either way reads the same.

## Issue goals

- "A member without an accessibility modifier is grouped by its effective accessibility" (RH7103 only): widened to four rules by maintainer answer 1A. Visible, and already decided.
- "A static constructor is ordered against the instance constructors regardless of their accessibility": kept (answer 2A).
- "Compare `GetEffectiveAccessibilityGroupForReadonlyOrdering` (RH7109) and decide whether the two helpers can share one definition": an implementation goal. Settle it as above. Nothing visible.
- "Spec: RH7103-001, RH7103-003; the open-question line is removed from the non-goals": stale. `main`'s RH7103 non-goals hold no such line, and the change also touches RH7102, RH7109, RH7110, and a new shared spec. Drop it. Nothing visible.
- "Squad lane: bug fix": superseded by the triage comment and the claimed behavior-change lane. Drop it. Nothing visible.
- "This raises new RH7103 diagnostics in existing code; the PR says so": keep, and widen it. The PR should name new diagnostics from all four rules, notably on interface code that RH2004 does not report, plus the lost RH7103 diagnostics (change doc §4, and question 1 under A) and the moved fix targets.

## Architecture findings

- **The analyzer and its code fix each compose the group** (`RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer.OnTypeDeclaration` builds the key; `RH7103StaticElementsMustAppearBeforeInstanceElementsCodeFixProvider.TryGetTargetMember` re-tests kind, accessibility, and region field by field; RH7102 and RH7109 work the same way). Each part comes from a shared helper, but the composition is stated twice per rule. The change adds two exceptions to that composition: constructors ignore accessibility, and explicit implementations form their own group. A disagreement shows up as `no-fix-offered`, or as a wrong target where the spec demands a fix (RH7103-009). This defect would be introduced by the change itself, so it is in scope. Recommend one key helper per rule, or one shared one, used by both analyzer and fix. That is small and within the components the run changes.
- **The default-accessibility decision and the explicit-implementation check already exist in several places.** The default decision: `NamingAccessibilityClassifier.GetEffectiveAccessibility`, `DocumentationAnalysisUtilities.HasImplicitPrivateAccessibility`, `RH2004AccessModifierMustBeDeclaredCodeFixProvider.CreateUpdatedDeclaration`, and `OrderingDeclarationUtilities.GetEffectiveAccessibilityGroupForReadonlyOrdering`. The explicit-implementation check: `DocumentationAnalysisUtilities.IsExplicitInterfaceImplementation` and `RH2004AccessModifierMustBeDeclaredAnalyzer.ShouldSkip`. They agree today on members of types. The run needs both decisions in Core, where none of the Analyzer copies is reachable, so it adds one more statement of each. Recommend: the run puts each decision in Core once, for ordering; pointing the Analyzer copies at it is a follow-up (below), since RH2004 and the documentation and naming rules are outside the run's components.

## Follow-up candidates

- **Consolidate the default-accessibility and explicit-implementation decisions onto one `Reihitsu.Core` helper** — the one the run adds. Replace `NamingAccessibilityClassifier`'s fallback, `DocumentationAnalysisUtilities.HasImplicitPrivateAccessibility` and `IsExplicitInterfaceImplementation`, and RH2004's analyzer skip list and code-fix default. Cause: one rule stated in five places. This is an internal refactoring with no visible output.
