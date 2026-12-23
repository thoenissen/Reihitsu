Role: auditor
Commit: 649ab74a6d29b84d6ad2a7c49d46b8a329358c21
Verdict: findings

## Scope

Full audit of the whole diff. Head 649ab74a6, `origin/main` dedcf3135b256798707d15ddecea0a54cc586388, which is the merge base. `scripts/lane-check.sh behavior-change`: confirmed. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

No wrong output was found for an input a caller reaches; both findings are small. What the behavior was checked with, besides reading, in throwaway programs against the Release build of the head:

- Every pair of 107 parameter types on .NET 11 (5778 pairs) and of the 97 that compile on .NET Standard 2.0 (4753 pairs): `HaveSameSignature`, in both argument orders, against CS0111 for two constructors of one class. 0 mismatches. The types span `object`/`dynamic`, nullable annotations, type parameters, nested generics, tuples of up to nine elements, native integers, arrays, pointers, and function pointers with every reference kind and ten sets of calling conventions.
- 441 pairs of types with unresolved or malformed parts, as in an editor: no exception, so no `AD0001`.
- The RH8203 analyzer on 13 constructor shapes (the issue's example with an accessible base constructor, unresolved base, struct, record copy constructor, `Exception`, `Dictionary` with tuple names, `file` types, nested `private` types, and invalid shapes) in the documentation modes `None`, `Parse`, and `Diagnose`: each as RH8203-001 and RH8203-003 state; `None` reports nothing.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `RH8203InheritdocMustBeUsedWithInheritingClassBaseConstructorTests.VerifyFunctionPointerTypesMatchWhenTheCompilerRefusesTwoConstructors` | FC-017 | – | same requirement | `HaveSameFunctionSignature` compares the unmanaged calling-convention types as a set, and no test needs that. With an ordered comparison in its place, all 127 tests of the class pass (run in a worktree). The compiler refuses `C(delegate* unmanaged[Cdecl, SuppressGCTransition]<void>)` next to `C(delegate* unmanaged[SuppressGCTransition, Cdecl]<void>)` with CS0111, so RH8203-003 demands a match; the head is right, but a later simplification would report it unnoticed. The other members of the axis hold and are pinned: managed/unmanaged, `Cdecl`/`Stdcall`, none/`SuppressGCTransition`. `[Cdecl]`/`[Cdecl, SuppressGCTransition]` (accepted, different) holds and is not pinned | Add a row with the two orders, `true` |
| 2 | low | `ConstructorSignatureUtilities.HaveSameSignature`, XML summary | FC-031 | – | PR-introduced | The summary says that the method compares the number of parameters, their types, and their reference kinds. `B()` and `B(__arglist)` agree in all three (`Parameters` is empty for both), yet the method returns `false`: the `IsVararg` comparison is not described | Name the `__arglist` in the summary |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Base constructors considered | `BaseType.InstanceConstructors`, the direct base type, substituted | RH8203-001/-003 | Same; static ones are excluded also where accessible | ok |
| Accessibility | `Compilation.IsSymbolAccessibleWithin(base constructor, declaring type)` | The compiler's own check; `RecordPositionalParameterUtilities` uses the same API for another decision | Same; asked only after the signature matches | ok |
| Reference kind of a constructor's parameter | `RefKind`, `RefReadOnlyParameter` read as `In` | 1A | All 25 pairs tested | ok |
| Reference kind inside a function pointer | By value or by reference | CS0111 | No mismatch | ok |
| Type sameness | Array, pointer, function pointer, named type with containing types and arguments, `object`/`dynamic`, otherwise the default comparer | CS0111 | No mismatch for a type C# can write; one the compiler only reads from metadata: *Hints* | ok |
| `__arglist` | `IsVararg` | CS0111 | Both directions tested | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| A base constructor matches | `DocumentationAnalysisUtilities.HasMatchingBaseConstructor`, reached only through `CanInheritDocumentation` by RH8203 and RH8201; RH8201 passes no constructor | one owner |
| Two constructor signatures are the same | `ConstructorSignatureUtilities`; no other `IsVararg`, `RefReadOnlyParameter`, or signature comparison in `src/` | one owner |
| The rule in text | RH8203-003; RH8203-001 refers to it, RH8201 states only a non-goal, the rule page states no matching detail and stays true | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Nine specification examples | Each example gives the marked output | A missing or extra diagnostic | `Verify`, exact locations | ok |
| `VerifyEveryPairOfReferenceKinds`, `VerifyReferenceKindIsComparedAtEveryPosition` | Reference kind decides, at every position | One pair or position decided otherwise | `Verify` | ok |
| `VerifyParameterTypesMatch…`, `VerifyNativeIntegerTypes…` | Same type exactly when the compiler refuses the two | CS0111 or RH8203 differs from the row | `VerifyParameterTypes`, which takes the expected value from the compiler (no FC-035) | ok |
| `VerifyFunctionPointerTypesMatch…` | Same, for function pointers | As above | `VerifyParameterTypes` | weak on the order of calling conventions: finding 1 |
| Accessibility tests, three of them across assemblies | The compiler's accessibility decides | A diagnostic differs with a project or a compiled reference | `Verify`, `VerifyAcrossAssemblies` | ok |
| `VerifyOneMatchingBaseConstructorIsEnough…`, `VerifyConstructorsOfSubstitutedBaseType`, `VerifyConstructorsTheCompilerAddsMatch`, `VerifyPrimaryAndPartialBaseConstructors`, `VerifyArgumentList…` | The requirement for the form named | A missing or extra diagnostic | `Verify` | ok |
| Cost tests | Linear in base constructors, parameters, and type depth | A ratio above 20 | `LinearCostVerifier`, without binding; also asserts that the inputs match | ok |

Every changed visible value is decided (check 10): the answer to thoenissen/Reihitsu#1200, Q2, 1A, 2A, or rows 3 to 8 of `Decisions taken`, each of which has one output under the answer it follows. No existing expected value changed.

## Failure classes dismissed

Reached and holding: FC-001, FC-002 (accessible, instance, `__arglist`), FC-003 (both sides tested), FC-015, FC-016, FC-024 (`partial` base constructor, `file` types), FC-027 (nesting at any depth), FC-034 (the issue's shape, made to compile), FC-035, FC-046 (signature first, accessibility once; the comparison recurses with the type's depth, as the comparer it replaces does).

- FC-004, FC-005, FC-019, FC-020, FC-021 — no edit of tokens or trivia.
- FC-006, FC-022, FC-023, FC-025, FC-026, FC-036 — no rewrite and no node dispatch changed.
- FC-007, FC-008, FC-009, FC-018, FC-028, FC-029, FC-030 — RH8203 has no code fix.
- FC-010 to FC-014, FC-038 to FC-043 — no formatter phase, layout rule, or unsupported shape.
- FC-032 — every result is from the final compiled change; later commits touch text only.
- FC-033 — the rule reads symbols; the specification author ran LF and CRLF.
- FC-037 — no text-only claim is made.
- FC-044 — about a guard that refuses a rewrite; there is none. The comparison restates the compiler's rule because no public API returns it (row 11), and the differential run above shows no drift.
- FC-045 — no expression type is read.

Matrices: only *Cost on the analyzer path* applies; its cells are covered for list length and type depth, and the change walks no syntax.

## Architecture findings

_None._ The finding of `06-implementer.md` is decided in row 11; no two components of the repository share the decision.

## Hints

- `AreSameType` compares the rank of two arrays but not `IsSZArray`, so `D(int[])` matches a base constructor from metadata that takes `int[*]`, a one-dimensional array that need not start at zero. The compiler keeps the two types apart (CS1503), and the default comparer on `main` did too. Not a finding: C# cannot write the type, and as far as known only hand-written IL gives a constructor such a parameter, so no caller is known to reach it (`sdd/policy.md`, *Supported inputs*). If the file is touched anyway, comparing `IsSZArray` next to `Rank` closes it.

## Follow-up candidates

_None._
