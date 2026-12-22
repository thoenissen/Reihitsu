Role: skeptic
Commit: c176374b5f32f9e9757244aba23e3a02c621c47e
Verdict: proceed narrower

Narrower: the check cannot see constants and enum members (they leave no IL reference), so "a public member without a production caller fails" holds for methods, constructors, property accessors, and non-literal fields. Wider in one respect: the first run finds more dead members than the issue knows.

The launch prompt carried no intended fix. Decision 1 of `00-lead.md` (remove `AttachedParts`) was not used as evidence; the result below supports it and extends it.

## Premise

Real. The issue concerns repository tooling, so `sdd/policy.md`, *Supported inputs*, does not decide it; the test's caller is the default test set. Six public members have no live production caller today, and only one of them (`AttachedParts`) was known by name.

**How it was run.** Three throwaway programs outside the repository, over a Release build of this commit; all three give the same dead set:

1. *Symbols*: one `CSharpCompilation` (Roslyn 5.13.0) over the sources of Core, Formatter, Analyzer, Analyzer.CodeFixes, Cli, and Tooling (1003 trees, 0 compile errors), every reference resolved with the semantic model, assignments to a property and `nameof` not counted as callers, fixed point from references outside Core. 426 public Core symbols: 41 classes/structs (36 static), 8 enums, 295 methods, 25 properties, 4 constants, 2 static fields, 40 enum members, the rest constructors.
2. *IL*: `Mono.Cecil` over the built assemblies, every operand, signature, and attribute, same fixed point.
3. *ArchUnitNET 0.13.5*: `MemberDependencies` over the five assemblies of `Assemblies.Implementation`, same fixed point, with the two corrections stated under *What ArchUnitNET records*.

**Dead public members**

| Member | Evidence in production assemblies | Test readers |
|---|---|---|
| `FluentChain.AttachedParts` | getter: no reference; the only use is the assignment in its constructor | `FluentChainTests` lines 29, 53, 66, 283 |
| `FluentChainAttachedPart.Kind` | getter: no reference; assigned in its constructor | `FluentChainTests` |
| `FluentChainAttachedPart.Tokens` | getter: one reference, from the dead `FirstToken` — found only at the fixed point | `FluentChainTests` |
| `FluentChainAttachedPart.FirstToken` | no reference at all | none |
| `FluentChainLink.Node` | getter: no reference; assigned in its constructor. New. | none |
| `OrderingDeclarationUtilities.TryGetMemberDeclaration(SyntaxNode, Diagnostic, out MemberDeclarationSyntax)` | no reference. New. A name search misses it: RH2004's and RH7107's code fixes each have a private method of the same name, with other declaration kinds. The live lookup over `IsCheckedDeclaration` is `ModifierOrderingUtilities.TryGetCheckedDeclaration` | `OrderingDeclarationUtilitiesTests.DiagnosticLookupHelpersFindContainingDeclarations` |

**Dead non-public member** (found by the same three runs): `OrderingDeclarationUtilities.ChangesInitializerExecutionOrder(TypeDeclarationSyntax, MemberDeclarationSyntax, MemberDeclarationSyntax)`, `internal`. Its own documentation says "No code fix asks this question". Only four tests of `OrderingDeclarationUtilitiesTests` call it, through `InternalsVisibleTo("Reihitsu.Core.Test")`. No other internal or private member is dead.

**Dead types.** No public Core type is without a reference. `FluentChainAttachedPart` and `FluentChainAttachedPartKind` (with its four members) stay referenced by the live `FluentChain.Collect`, which constructs the parts, so **no check of any of the three kinds reports these two types**: they are dead only as data nobody reads. If `AttachedParts` alone were removed, the check would still report `Kind`, `Tokens`, and `FirstToken`, and once those are gone it would pass with both types still there. They have to be removed deliberately, with the list `Collect` builds.

No other public constant or enum member is dead: by symbols, `DocumentationExterior`, `SingleLineCommentExterior` (Core only), `IndentSize`, `UnknownElementRank`, and all 36 enum members outside `FluentChainAttachedPartKind` are used. No reflection-based lookup of a member exists in `src/` (`rg` for `GetMethod`/`GetProperty`/`GetField`: none), and no script under `scripts/` references `Reihitsu.Core`.

51 public members are live but referenced only inside Core (for example `LineEndingUtilities.IsLineTerminator`, `FluentChain.Create`). They have a production caller; that they could be `internal` is not this issue.

### What ArchUnitNET records

Fixture: a library with one member per kind and a user assembly, both compiled and loaded. "Recorded" means an entry in the calling member's `MemberDependencies`.

| Reference kind | Recorded? | Note |
|---|---|---|
| Direct call, static or instance; extension method | Yes, `MethodCallDependency` | overloads are told apart by the parameter types in `FullName` |
| Method group (`e.Any(S.MethodGroup)`), also as extension, in a static field initializer, in a lambda, in an async method, inside Core | **Yes**, `MethodCallDependency` | the issue's open point; settled |
| Call in a lambda, capturing lambda, async lambda, async method, iterator, local function | Yes, attributed to the **source method**, not to the generated closure or state machine | so a dead iterator does not keep its callees alive |
| Call in a constructor, static constructor, field initializer | Yes, origin `.ctor` / `.cctor` | |
| Constructor (`new`), base constructor, `new T()` of a non-generic type | Yes | the default constructor of a struct has no member |
| Property and indexer access, object initializer, property pattern, `?.` | Yes, on the accessor's `MethodMember` (`get_X`, `set_X`) | the `PropertyMember` itself **never** has an incoming dependency |
| Assignment to a get-only auto property in its constructor | No accessor call | correct here: the property is not read |
| User-defined operator, implicit and explicit conversion, `Deconstruct`, event `add` | Yes, `MethodCallDependency` | |
| Non-literal field | Yes, `AccessFieldDependency` | **read and write alike**, so a static field with an initializer always has its own type's `.cctor` as "caller" |
| Call through a base class or interface | Yes, on the **declared** base or interface member | the override or implementation has no incoming dependency |
| Call of a **generic method**, direct or as method group | Yes, but the target is a **different object** with another `FullName`: `IsPartlyWrapped(IEnumerable<!!0>)<!!0>` against the declared `IsPartlyWrapped(IEnumerable<TNode>)<TNode>` | matching by object or by `FullName` misses it |
| Member of a constructed generic type (`Gen<int>.Get()`) | Yes, but the target's declaring type is ``Gen`1<System.Int32>`` | same mismatch; Core has no public generic type |
| `const` field, numeric or string | **No** | inlined |
| Enum member | **No** (assignment, comparison, `switch`) | inlined |
| `nameof` | No | correct |
| Attribute use | Only the type (`AttributeTypeDependency`); neither its constructor nor a named property | Core has no attribute type |
| Types: signature, field type, local, cast, `is`, `typeof`, generic argument | Yes, on the type's dependencies | `catch (T)` is not recorded |

## Mechanism and candidates

_N/A for the check itself, which is new._ For the dead members: a public or internal Core member whose every use lies in a test project or in another member without a live caller. Members: the seven above. Candidates derived from the member kinds of the compiled assembly, not from the issue.

## Breaking inputs

Reproduced with a modified copy of `Reihitsu.Core` (each probe added, the other four assemblies unchanged) against the ArchUnitNET fixed point with both corrections:

| Probe added to Core | Reported? |
|---|---|
| `public static bool ProbeMethod(int x) => ProbeCalleeOfDead(x);` | yes |
| `ProbeCalleeOfDead`, called only by it | yes, only at a fixed point |
| dead overload `IsCommentTrivia(SyntaxToken)` beside the live one | yes |
| `public static bool ProbeGeneric<T>(T x)` | yes |
| `public static int ProbeProperty { get; } = 4;` | yes, as `get_ProbeProperty` |
| `public static IEnumerable<int> ProbeIterator()` and the method only it calls | yes, both |
| `internal static int ProbeInternal()` | yes, when internal members are in scope |
| `public static readonly int ProbeStaticField = 4;` | **no** — its own `.cctor` counts as caller |
| `public const int ProbeConst` | indistinguishable from the used constants |
| `public enum ProbeEnum { ProbeEnumMember }` | member not decidable; the type is, by a missing type dependency |
| `public override string ToString()` on a public class; a method declared in an unused interface; an unused default constructor | yes |

Failure classes: FC-002 (a member kind silently outside the predicate), FC-015/FC-016 (`TryGetMemberDeclaration`), FC-017 (a check that passes because it sees nothing).

Three traps make a naive check wrong on the present code, each observed:

1. **Generic methods.** Without matching the generic form, the live `SyntaxNodeUtilities.AreAllSingleLine<TNode>` and `IsPartlyWrapped<TNode>` are reported (two false positives; `TryCreateWholeLineMove<TNode>` escapes only because Core also calls it, and calls inside one assembly match).
2. **`PropertyMember` as origin.** A getter's calls appear twice, from `get_X` and from the `PropertyMember` `X` (25 such dependencies towards Core). Counting the property as a live origin hides `FluentChainAttachedPart.Tokens`.
3. **Own static constructor** as caller of a static field (table above). Core's two public static fields, `CheckedDeclarationKinds` and `CanonicalElementOrder`, are read elsewhere, so excluding the own `.cctor` reports neither.

Candidate inputs for the test implementer: none of these is pinned by an existing test ("none found" for each; no test covers unused Core members). To cover: a dead method, a dead overload of a live name, a dead chain, a dead generic method, and the live counterpart of each trap (generic method, method group, member used only by a property getter). A check that scans only the real repository passes vacuously if it sees nothing, so the detection needs an input that is known to be dead; the test assemblies loaded by `Assemblies.All` can carry one.

**Exclusions**

| Member kind | Needed? | Why |
|---|---|---|
| Literal fields: `const` and enum members (also `value__`) | Yes | no IL reference; all 4 constants and all 40 enum members would be reported |
| `PropertyMember` | Yes, as a kind | judged through its accessors |
| Compiler-generated members and types (embedded attributes) | Yes, if the scan is not limited to public/internal members of the `Reihitsu.Core` namespaces | |
| Overrides and interface implementations | **Not today** | `Reihitsu.Core` declares none, and no operator, attribute, or generic type either |
| Any single member by name | **No** | once the dead members are removed |

**Fixed point.** Needed on the present code for exactly one member, `FluentChainAttachedPart.Tokens`; with it removed along with the rest, a one-step check gives the same result as the fixed point today. The live set is computed from callers outside Core, so removing the dead members makes no further member dead.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `tests/Reihitsu.ArchitectureTests` | must change: the new check |
| `Reihitsu.Core` | must change: the dead members; `Collect` keeps its links exactly as they are |
| `Reihitsu.Core.Test` | must change: the tests that read removed members. None of the affected tests carries a requirement tag |
| Specs | code-owner entries only: `FluentChainAttachedPart` in `sdd/specs/shared/fluent-chain-layout.md` and `sdd/specs/README.md`. The text of SHARED-CHAIN-001 about attached parts must stay: it describes behavior that `line-breaks-joins.md`, RH5115, RH5116, and others use |
| `squad/deferred/fluent-chain-unread-attached-parts.md` | removed with its cause |
| Formatter, analyzers, code fixes, Fix All, CLI, rule pages | not involved: no production IL references a dead member |

## Refuse option

Not adding the check: cost zero, but the previous run's skeptic scanned every public name (its run note) and reported neither `FluentChainLink.Node` nor `TryGetMemberDeclaration`. The check costs one test class, no production code, and about 4 seconds, most of which is loading `Assemblies.Implementation`, which the test project already does. Recommended to make it.

Smaller option: keep the check to one step without the fixed point. It misses dead chains and `Tokens`; the fixed point is a short loop over data already read. Not recommended.

Excluding the dead members instead of removing them: keeps the lane `tests`, but every exclusion is then a known defect. Not recommended.

## Output questions

_None._ No visible surface reads any of the members.

## Internal choices

1. **Do `Reihitsu.Tooling` and `Reihitsu.Playground` count as production callers?** Recommendation: **neither counts**. No member's result depends on it. Playground's assembly has no reference to `Reihitsu.Core`. Tooling references exactly one member, `SyntaxTriviaUtilities.IsCommentTrivia(SyntaxTrivia)`, which the Formatter, the analyzers, and the code fixes use as well; the dead set with and without Tooling is identical. The five assemblies of `Assemblies.Implementation` are therefore the callers, and `AssembliesTests.ImplementationRemainsProductOnly` already pins that set. Counting Tooling would let a Core helper live on for a development tool only.
2. **Engine.** ArchUnitNET (already referenced and loaded; blind to constants and enum members; needs the three traps handled) or a Roslyn compilation of `src/` (sees constants and enum members, no literal exclusion; about 20 seconds in the prototype and its own source and reference loading). Recommendation: ArchUnitNET. The gap is 4 constants and 40 enum members, none of them dead apart from the four of `FluentChainAttachedPartKind`.
3. **Internal members.** Recommendation: include them. `InternalsVisibleTo` lets a test keep an internal member alive exactly as a public one, it is the same data and the same loop, and it adds one member, `ChangesInitializerExecutionOrder`. Its four tests have code-fix-level counterparts in the RH7103 and RH7109 analyzer tests (`NoCodeFixWhenMoveChangesInitializerExecutionOrder…`); the test implementer checks which of the four cases those do not cover before one is deleted. Limiting the check to public members is the smaller alternative and leaves this one unreported.
4. **Overrides and interface implementations.** Recommendation: no exclusion for a kind Core does not have; state it where the exclusions are stated, so the first one added is a decision.

## Issue goals

- "fails … when a public `Reihitsu.Core` member without a production caller is added": narrow by constants and enum members, stated in the check with the reason. No visible output changes.
- "`Lane: tests`": wrong for this scope, as `00-lead.md` already records.
- The issue's list of exclusions: drop "overrides and interface implementations" (none exist) and any by-name exclusion. Its open point on method groups is settled: recorded.
- The issue's statement that `AttachedParts` "with" its two types would be found is only half right: the types are never reported (see *Dead types*).

## Architecture findings

_None._

## Follow-up candidates

_None._
