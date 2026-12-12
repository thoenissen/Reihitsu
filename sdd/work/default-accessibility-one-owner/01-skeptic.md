Role: skeptic
Commit: 033d279588824359d36ec92422c73b99583d7230
Verdict: proceed narrower

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue's own prescribed solution is a proposal (`agent-filed`) and is challenged below.

## Premise

The issue is a maintenance issue, not a defect report. No user-visible output is wrong today, and the issue claims none.

**The structural claim is real.** Two decisions are computed in more than one component:

- **Default accessibility of a declaration without an accessibility modifier, decided by the kind of its direct parent:**
  - `NamingAccessibilityClassifier.GetEffectiveAccessibility` (`src/Reihitsu.Analyzer/Core/NamingAccessibilityClassifier.cs:52`): interface gives public, otherwise private.
  - `DocumentationAnalysisUtilities.HasImplicitPrivateAccessibility` (`src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs:753`): interface gives not private, any other `TypeDeclarationSyntax` gives private, and anything else gives not private (namespace, file level).
  - `RH2004AccessModifierMustBeDeclaredCodeFixProvider.CreateUpdatedDeclaration` (`src/Reihitsu.Analyzer.CodeFixes/Rules/Design/RH2004AccessModifierMustBeDeclaredCodeFixProvider.cs:58-64`): compilation unit or namespace gives `internal`, interface gives `public`, otherwise `private`.
  - The fallback at the end of `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup` (`src/Reihitsu.Core/OrderingDeclarationUtilities.cs:118`): interface gives Public, otherwise Private.
- **Explicit interface implementation** (does the declaration carry an `ExplicitInterfaceSpecifier`):
  - `OrderingDeclarationUtilities.IsExplicitInterfaceImplementation` (Core, `private`, line 480; it matches `BasePropertyDeclarationSyntax`, so it covers property, indexer, and event)
  - `DocumentationAnalysisUtilities.IsExplicitInterfaceImplementation` (`internal`, line 406; also called by `RH8201InheritdocShouldBeUsedCodeFixProvider.cs:76`)
  - the six explicit-implementation arms of `RH2004AccessModifierMustBeDeclaredAnalyzer.ShouldSkip` (lines 68-73)
  - the property-only check at `NamingAccessibilityClassifier.cs:23`

  All four list the same six syntax kinds: method, property, indexer, event, operator, and conversion operator. The naming check covers properties only, because it serves only fields and properties.

**Reachability.** Every copy sits on a path that whole-document analysis or a code fix reaches:

- the naming rules RH4106–RH4109 and RH4111–RH4114 on fields and properties
- the element-documentation rules through `SplitElementDocumentationAnalyzerBase` and RH8013/RH8014 (`MatchesAccessibilityGroup`), and through `NeedsDocumentation` (RH8030, RH8101, RH8105, RH8108, RH8202)
- the RH8201 code fix
- the RH2004 analyzer and code fix
- RH7102, RH7103, RH7109, RH7110 and their fixes

So the copies are live code. A future disagreement would reach users.

**"The copies agree today on members of types" holds.** I checked this by reading the code. Existing tests pin it (listed under *Breaking inputs*), and for the cells no test pins I ran fixtures:

```shell
scripts/compile-fixture.sh /tmp/skeptic2027/fx
# COMPILE-FIXTURE: 4 fixture(s) — 4 compiled, 0 with errors
scripts/apply-fix.sh --diagnostics-only RH4106 /tmp/skeptic2027/fx   # and RH4109, RH4111, RH4114
```

Fixtures (each a file of its own):

```csharp
// a_extension.cs
namespace N;

public static class E
{
    extension(string s)
    {
        int bad_Name => s.Length;
    }
}

// b_union.cs
namespace N;

public union U(int, string)
{
    int bad_Name => 1;
}

// c_recordstruct.cs
namespace N;

public record struct R
{
    int bad_Field;

    int bad_Name => bad_Field;
}

// d_nestedininterface.cs
namespace N;

public interface I
{
    public class Nested
    {
        int bad_Field;

        int bad_Name => bad_Field;
    }
}
```

Observed results were identical under LF and CRLF:

- **RH4106:** reports `c_recordstruct.cs(5,9)-(5,18)` and `d_nestedininterface.cs(7,13)-(7,22)`. The extension-block and union fixtures declare no field.
- **RH4111:** reports `a_extension.cs(7,13)-(7,21)`, `b_union.cs(5,9)-(5,17)`, `c_recordstruct.cs(7,9)-(7,17)`, and `d_nestedininterface.cs(9,13)-(9,21)`.
- **RH4109 and RH4114:** no diagnostic in any fixture.

So in every one of these containers the naming classifier puts a member without a modifier in the private group, as the documentation rules (SHARED-DOC-002), the RH2004 fix (RH2004-006), and the ordering rules (SHARED-ORDACC-002) do.

**The issue gets the domains wrong, and that makes its prescribed solution unsafe.** The issue says "replace the copies with calls to the Core helper". But `GetOrderingAccessibilityGroup` is the ordering rules' decision, not the default-accessibility decision. It differs from what the documentation copy and the RH2004 fix decide in three places those callers reach:

1. **Namespace or file-level declarations.**
   - Core's fallback has no branch for a `CompilationUnitSyntax` or `BaseNamespaceDeclarationSyntax` parent, so it answers Private.
   - The ordering rules never pass such a declaration: RH7110 iterates `typeDeclaration.Members` of the type kinds it registers (`RH7110MembersMustBeOrderedByAccessibilityAnalyzer.cs:58-101`), and so do RH7102, RH7103, and RH7109.
   - The documentation rules do reach top-level types: RH8001, RH8003, RH8005, RH8007, RH8009, RH8011, RH8015, and RH8035 register the type and delegate kinds.
   - The RH2004 fix reaches them too, and writes `internal` there.
2. **Static constructors.** Core returns `None` (SHARED-ORDACC-003). The documentation group puts them in the private group (SHARED-DOC-002 *Why*, pinned by `RH8018PrivateConstructorsMustBeDocumentedAnalyzerTests` line 87 and `RH8017NonPrivateConstructorsMustBeDocumentedAnalyzerTests` line 180).
3. **A nested `partial` type without a modifier.** Core returns `None` (SHARED-ORDACC-006). The documentation group puts it in the private group, pinned by the characterization `RH8002PrivateClassesMustBeDocumentedAnalyzerTests.VerifyUndocumentedPartWithoutAccessibilityOfPublicPartialClassIsReported` (line 218).

Routing the documentation rules or the RH2004 fix through `GetOrderingAccessibilityGroup` would therefore change visible output, and existing tests pin all three cells. In particular, the RH2004 fix would write `private` on a top-level type, which does not compile.

**A second statement in the issue is false.** The issue says `protected internal` and `internal` may need to be kept apart "which the ordering group folds". `OrderingDeclarationUtilities.GetAccessibilityGroup` keeps `ProtectedInternal` and `PrivateProtected` apart; `OrderingDeclarationUtilitiesTests.GetAccessibilityGroupReturnsProtectedInternalForCompoundAccessibility` (line 31) pins this. The folding of `protected internal` into internal and `private protected` into protected belongs to the naming classifier, by SHARED-CASING-004. It is a naming-rule mapping, not a shared decision. No return type has to be widened for it.

## Mechanism and candidates

There is no bug, so there is no failure mechanism. The structural cause, stated so that membership is decidable:

- One rule, "the accessibility a declaration without an accessibility modifier has, given the kind of its direct parent", is computed in four components.
- One rule, "the declaration carries an explicit interface specifier", is computed in four components.
- Each copy is wrapped in rule-specific exceptions that are not part of the shared rule.

The dispatch is the kind of the declaration's direct parent, from the Roslyn type hierarchy:

- `CompilationUnitSyntax`
- `NamespaceDeclarationSyntax` and `FileScopedNamespaceDeclarationSyntax` (`BaseNamespaceDeclarationSyntax`)
- `InterfaceDeclarationSyntax`
- the other `TypeDeclarationSyntax` kinds: `ClassDeclarationSyntax`, `StructDeclarationSyntax`, `RecordDeclarationSyntax` (class and struct), the union declaration, and `ExtensionBlockDeclarationSyntax`
- `EnumDeclarationSyntax`, for enum members only. The documentation rules decide an enum member by its enum (`MatchesAccessibilityGroup(EnumMemberDeclarationSyntax, …)`), and no other consumer sees enum members.

The explicit-implementation dispatch is the six syntax types that have `ExplicitInterfaceSpecifier`: `MethodDeclarationSyntax`, `PropertyDeclarationSyntax`, `IndexerDeclarationSyntax`, `EventDeclarationSyntax` (the last three are `BasePropertyDeclarationSyntax`), `OperatorDeclarationSyntax`, and `ConversionOperatorDeclarationSyntax`.

**What each consumer adds on top of the shared rule.** These exceptions are spec'd per rule and are not part of what is shared:

| Consumer | Rule-specific part (stays with the rule) | Spec |
|---|---|---|
| Naming classifier | Maps stated modifiers to four groups: `protected internal` to internal, `private protected` to protected. An explicit-implementation property belongs to no group. | SHARED-CASING-004 |
| Documentation group | "Pure private": `private` without other accessibility keywords, or the private default. A static constructor and a nested `partial` type are private by the default. | SHARED-DOC-002, SHARED-DOC-009 |
| RH2004 analyzer | Skips partial types and methods, static constructors, and interface members other than types and delegates (RH2004-002, -003, -004). Only the explicit-implementation arms are the shared rule. | RH2004-002..004 |
| RH2004 fix | An operator or conversion operator gets `public` wherever it stands, a language requirement and not the default. | RH2004-006, RH2004-007 |
| Ordering group | `None` for a static constructor, an extension block, and a `partial` type without a modifier. A group of its own for explicit implementations. | SHARED-ORDACC-003..006 |

## Breaking inputs

**Failure classes that reach the change:**

- FC-015: a policy has more than one owner. This is the issue itself.
- FC-016: another private copy is left behind.
- FC-024: `partial` types and members, explicit interface implementations, `file` types, and static interface members.
- FC-031: a changed method keeps an XML summary that describes its previous behavior. Several of these summaries name their own domain.

**Matrix applied:** *Parents of the handled node* (FC-016, FC-027). The parent axis is the dispatch above. The nesting axis is a type nested in an interface, whose own members fall back to private, and a type nested in a nested type. The *Form* axis has no member that reaches a syntax-only parent check.

The cells below are what the implementation must keep. Each lists the existing test that pins it, or "none found". The test implementer covers the "none found" cells (`coverage-first.md`).

**A. Default accessibility, by consumer and parent**

| Consumer | Parent / declaration | Today's answer | Pin |
|---|---|---|---|
| Documentation | top-level class, file-scoped namespace | non-private | `RH8001…Tests.VerifyDiagnosticForTopLevelClassWithNoModifierAndNoDocumentation` (l. 70) |
| Documentation | top-level record, enum | non-private | `RH8007…Tests` l. 84; `RH8011…Tests` l. 93 |
| Documentation | top-level type at file level (no namespace) and in a block namespace | non-private | none found |
| Documentation | class/interface nested in an interface | non-private | `RH8001…Tests.VerifyDiagnosticForClassWithoutModifierNestedInInterface` (l. 301); `RH8005…Tests` l. 130 |
| Documentation | type nested in a class, struct, record, or record struct | private | `RH8002…Tests` l. 138, 162, 186; RH8004/RH8006/RH8008/RH8010/RH8012 "WithoutModifierInClass" tests |
| Documentation | union member | private | `RH8021…Tests` l. 406 |
| Documentation | extension-block member | private | `RH8020…Tests` l. 108 |
| Documentation | interface member | non-private | RH8020 / RH8022 interface tests (l. 184, 120) |
| Documentation | member of a class nested in an interface | private | none found |
| Documentation | static constructor | private | `RH8018…Tests` l. 87; `RH8017…Tests` l. 180 |
| Documentation | nested `partial` class without a modifier | private | `RH8002…Tests` l. 218 (characterization) |
| Documentation | enum member (decided by its enum) | as the enum | RH8013/RH8014 tests |
| RH2004 fix | block namespace, file level, interface-nested type, class/struct/record/record struct/union/extension member | internal / internal / public / private | `VerifyFixAddsDefaultAccessibilityOfEachContext` (l. 769), `VerifyFixAddsPrivateInStructAndRecordsAndInternalAtFileLevel` (l. 849), `NestedUnionGetsTheDefaultAccessibilityOfItsContainer` (l. 2488) |
| RH2004 fix | file-scoped namespace type | internal | none found |
| RH2004 fix | operator or conversion operator anywhere | public | RH2004 operator tests l. 902–1508 |
| Naming | field/property in class, struct, record | private | `RH4106…Tests` l. 257; `RH4111…Tests` l. 229 |
| Naming | field/property in interface (incl. static field) | public | `RH4106…Tests` l. 282; `RH4109…Tests` l. 218; `RH4111…Tests` l. 162 |
| Naming | property in extension block; property in union; field and property in record struct; field and property of a class nested in an interface | private | none found. The fixtures above show today's answer. |
| Naming | `protected internal` / `private protected` field | internal / protected | `RH4107…Tests` l. 84, 106, 158; `RH4106…Tests` l. 155 |
| Ordering | every SHARED-ORDACC-002..006 case | as spec'd | `RH7110…DefaultAccessibilityTests`, `RH7103…DefaultAccessibilityTests`, `OrderingDeclarationUtilitiesTests` |

**B. Explicit interface implementation, by consumer and kind**

| Consumer | Kinds | Pin |
|---|---|---|
| RH2004 analyzer | method, property, indexer, event | `VerifyStaticConstructorAndExplicitInterfaceImplementationsAreNotReported` (l. 648) |
| RH2004 analyzer | operator, unary/checked operator, explicit/implicit conversion | l. 1600, 1629, 1671 |
| Documentation (`NeedsDocumentation`, SHARED-DOC-009) | method (class, interface), property, indexer, event (class and interface), operator, conversion operator | the SHARED-DOC-009 tests in RH8020, RH8021, RH8022, RH8023, RH8024, RH8025, RH8028, RH8029, RH8034, RH8101, RH8108 |
| RH8201 fix (explicit implementation is never withheld for a conditional interface list, RH8201-003) | method | `VerifyDiagnosticForExplicitImplementationWhenInterfaceListIsConditional` (l. 1577) |
| RH8201 fix | property, indexer, event, operator, conversion operator under a conditional interface list | none found |
| Naming | property | `RH4111…Tests` l. 180, 203; `RH4114…Tests` l. 196 |
| Ordering | all six (SHARED-ORDACC-004) | RH7110 and RH7103 default-accessibility tests |

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Core` (`OrderingDeclarationUtilities`, or `DeclarationModifierUtilities`, which RH2004 already uses) | Must change: the single owner of both decisions. The ordering helper's own fallback and its private explicit check must call it too; otherwise Core keeps a second copy. |
| `NamingAccessibilityClassifier` | Must change (fallback and explicit check). Its modifier mapping must stay (SHARED-CASING-004). |
| `DocumentationAnalysisUtilities` | Must change (`HasImplicitPrivateAccessibility`, `IsExplicitInterfaceImplementation`). The pure-private logic and the static-constructor and partial-type results must stay. |
| RH2004 analyzer | Must change (explicit arms only). The partial, static-constructor, and interface-member skips must stay. |
| RH2004 code fix | Must change (default by container). The operator/conversion `public` must stay. |
| RH8201 code fix | Must stay in behavior. It calls the documentation helper today and follows wherever that helper goes. |
| Ordering rules RH7102/RH7103/RH7109/RH7110 and their fixes | Must stay (output). They are reached through the Core helper. |
| Fix All | Not involved |
| Formatter | Not involved |
| Rule docs (`documentation/rules/`) | Not involved |
| Specs | Not involved: no requirement changes. |
| Tests | Existing tests must stay unchanged. New tests only for the "none found" cells. |

## Refuse option

**Refuse: no change.** The copies stay.

- Cost: none in production.
- Risk: low. All four default copies key on "interface or not" (plus namespace/file level in two of them), so the two newest type kinds, union and extension block, already fell into the private branch without any copy naming them (fixtures above). The explicit-implementation lists enumerate the six syntax types Roslyn gives an `ExplicitInterfaceSpecifier`, and a new one is rare.
- The input class is not rare: every member without a modifier and every explicit implementation passes through these copies. But no input today is wrong, so refusing withholds nothing and leaves nothing unformatted.

**Requested change.**

- Cost: two small public Core decisions (the explicit check already exists in Core, privately) and the removal of four copies of each. Net production lines fall.
- No new type and no new mechanism is needed. `DeclarationModifierUtilities` and `OrderingDeclarationUtilities` already exist in Core and are already referenced by RH2004 and the ordering rules.
- Escalation 9 does not apply: this is the issue's own fix, and it stays far below 100 lines.

**Narrower option (recommended).** Share exactly the two decisions:

- the default accessibility from the kind of the direct parent: namespace or file level, interface, other type declaration
- the explicit-specifier check over the six kinds

Each consumer keeps its spec'd exceptions in the table under *Mechanism and candidates*.

The literal option the issue names, routing everything through `GetOrderingAccessibilityGroup`, is not a simpler option. It changes visible output in the three cells under *Premise*.

Declaring a shape unsupported is not an option here: nothing is refused or special-cased.

**Leave alone (internal choice, below):**

- `HasSyntaxLevelInheritance` (`DocumentationAnalysisUtilities.cs:583-593`), which combines `override` with the specifier for four kinds
- the single-kind checks in RH4103 (l. 48) and RH4102 (l. 59)

## Output questions

_None._

The issue requires every existing test to stay unchanged, and the narrower shape decides nothing new. The three cells where the issue's literal solution would change output are pinned by existing tests, so following the issue literally would be an implementation defect, not an open question.

## Internal choices

1. **Where the shared decisions live.**
   - (a) Make Core's existing private explicit check public, and put the default-by-container decision next to it in `OrderingDeclarationUtilities`.
   - (b) Put both in `DeclarationModifierUtilities`, the Core type about declaration modifiers, which RH2004 already uses.

   No visible difference. The issue's own text notes that the "ordering" name fits a shared use poorly. Recommend (b), or wherever the implementer finds the smaller diff, but with no new type.
2. **The return of the default decision.** Roslyn's `Accessibility`, which naming already returns, or a keyword kind, which the RH2004 fix needs. No visible difference. Recommend `Accessibility`, which every consumer can map; `DeclarationModifierUtilities.GetAccessibilityModifierKinds` already maps it to keywords.
3. **`HasSyntaxLevelInheritance`.** This is a syntactic shortcut in front of a semantic check (`CanInheritDocumentation`), not a statement of the explicit-implementation rule, and it lacks the operator kinds. Routing it through the shared check would add operators to the shortcut. I did not run whether the semantic path already answers the same for explicit operators, so that equivalence is unverified. Recommend leaving it as written. If it is touched, RH8201's explicit-operator tests (l. 865 and neighbours) must stay green.
4. **RH4103 and RH4102.** Each reads the specifier of the one kind it handles. A call would replace one property read with a type switch. Recommend leaving both.

## Issue goals

- **"Replace the copies with calls to the Core helper":** change it.
  - The Core helper the issue means (`GetOrderingAccessibilityGroup`) is the ordering rules' decision. Its fallback answers Private for namespace/file-level declarations, and it answers `None` for static constructors and partial types. Documentation and the RH2004 fix reach all three.
  - Share the two underlying decisions instead, and keep each rule's exceptions with the rule.
  - This changes no visible output. The literal goal would change it.
- **"widening its visibility or return type if the naming classifier needs `protected internal` kept apart from `internal`, which the ordering group folds":** drop it. The statement is stale: the ordering group does not fold `protected internal`; the naming classifier does, by its own spec. No visible output is involved.
- **"Each of the decisions is written once, in `Reihitsu.Core`":** keep it, and add that the ordering helper itself must call the shared decisions too. Otherwise Core keeps its own fallback and its private explicit check as a fifth copy. No visible output is involved.
- **"the naming, documentation, and RH2004 analyzers and the RH2004 code fix call it":** keep it. The RH8201 fix follows through the documentation helper. The RH2004 analyzer's other skips (RH2004-002..004) are rule scope and are not "the decision". No visible output is involved.
- **"the existing tests of those rules pass unchanged":** keep it. It is the guard against the literal reading.

## Architecture findings

There is none beyond the issue itself. The issue *is* an FC-015 structural cause: one rule stated in more than one place. The run's change is its fix, so it is not a separate finding. Components and the decision they share are listed under *Premise*.

One property of the existing Core owner matters to the run: its default fallback is correct only for members of a type declaration. That is its whole domain today, so it is no defect. It becomes one the moment another consumer calls it for a namespace/file-level declaration.

## Follow-up candidates

- **SHARED-CASING-004 wording (internal, spec only).** "No accessibility modifier — … the private group in a class, struct, or record" does not name record struct, union, extension block, or a type nested in an interface. The code puts a member of each in the private group (fixtures above), as SHARED-DOC-002 and SHARED-ORDACC-002 state for their rules. This is a spec clarification, not an output question: the behavior matches the language default and the sibling specs.
- **The language default is restated in four specs** (SHARED-CASING-004, SHARED-DOC-002, SHARED-ORDACC-002, RH2004-006), each with its own *Why*. They agree today. A single shared statement that the four reference would mirror the code change. It is low value; mention it only if the spec checker wants it.
