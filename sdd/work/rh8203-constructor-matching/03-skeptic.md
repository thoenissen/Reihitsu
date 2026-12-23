Role: skeptic
Commit: 638a3e7 (spec diff and change doc; no production code differs from `main`)
Verdict: proceed

No output question is open. Three visible changes that follow from the answers are missing from the change doc; the restatements under `Internal choices` (1 to 3) are needed before the tests are written.

## Premise

Real. An `<inheritdoc/>` on a constructor reaches the rule in every build. `DocumentationAnalysisUtilities.HasMatchingBaseConstructor` loops over `baseType.Constructors` (static ones included), compares the parameter count and then `SymbolEqualityComparer.Default` on the types, and reads neither the reference kind nor the accessibility.

The input as the issue writes it does not compile (CS1729: `B` has no constructor for the implicit `base()`), so it is not a usable regression test. With `protected B() { }` added, as in the change doc, it compiles.

## Mechanism and candidates

_N/A_ — behavior change. For the compared type pairs see `Breaking inputs`.

## Breaking inputs

Method: `scripts/compile-fixture.sh` and `scripts/apply-fix.sh --diagnostics-only RH8203` (LF and CRLF agree) for the inputs marked F. The rest ran in a throwaway program on Roslyn 5.13: the Debug `RH8203` analyzer (marked A), or only the compiler APIs (marked C). "After" is what RH8203-003 demands; it is not built.

Existing test for every row below: none found, except the parameterless constructor of a struct (see *Already pinned*). The RH8203 tests use constructors only in the specification example of RH8203-001 and in `VerifyDiagnosticForDestructorAndStaticConstructor`.

**Missing from the change doc: visible changes**

1. `nint` against `IntPtr`, `nuint` against `UIntPtr`, on a target framework whose `IntPtr` is not the numeric one (A):

   ```csharp
   public class B { protected B() { } protected B(System.IntPtr handle) { } }
   public class D : B
   {
       /// <inheritdoc/>
       public D(nint handle) { }
   }
   ```

   Against net11.0: not reported today. Against netstandard2.0: **reported today**, and two such constructors in one class are CS0111 there, so after the change it is not reported. `02-spec-author.md` lists the pair as CS0111 but not as an output change, because only the net11.0 references hide it. A test needs netstandard2.0 (or .NET Framework) references.
2. `private protected` base constructor in another assembly (A): `private protected B(long)` in one assembly, `<inheritdoc/> D(long)` in another. Not reported today with a compilation reference **and** with the compiled assembly; after: reported in both. The change doc's sentence about `internal` ("reported when it ran with a reference to the compiled assembly") is right for `internal` (confirmed) but does not hold for this member of the same class. Same assembly: accessible, stays unreported.
3. Function pointers (A for the last two pairs, C for all): the compiler refuses the two constructors (CS0111) for **every** pair of `ref`, `in`, `out`, `ref readonly` on a parameter of the function pointer that was run (`ref`/`in`, `ref`/`out`, `ref`/`ref readonly`), and for a `ref` against a `ref readonly` return. The change doc names only `ref`/`in` ("one more such pair is"). Reported today, not reported after: `D(delegate*<out int, void>)` over `B(delegate*<ref int, void>)`, `D(delegate*<ref readonly long>)` over `B(delegate*<ref long>)`.

**Type pairs** (C; both reference sets where nothing else is said)

| Pair | Two constructors in one class | Today (`Default`) | After |
|---|---|---|---|
| `object`/`dynamic`, also as array element and inside a function pointer | CS0111 | different | same |
| `(int A, int B)`/`(int C, int D)`, also in `?` and as argument of an outer type (`G<…>.N`) | CS0111 | different | same |
| `(int A, int B)`/`ValueTuple<int, int>` | CS0111 | different | same |
| `IntPtr`/`nint`, also inside `List<…>` | CS0111 | same on net11.0, different on netstandard2.0 | same |
| function pointers differing in `ref`/`in`/`out`/`ref readonly` of a parameter, or in `ref`/`ref readonly` of the return, also inside `List<…[]>` | CS0111 | different | same |
| function pointer returning `ref int`/`int` | accepted | different | different |
| `delegate* unmanaged[Cdecl]`/`[Stdcall]`, and other calling conventions | accepted | different | different |
| `int`/`int?`, `int[]`/`int[,]`, `int*`/`void*` | accepted | different | different |

**Accessibility** (`IsSymbolAccessibleWithin`, C; F where marked)

| Base constructor and derived type | Accessible | Today | After |
|---|---|---|---|
| `private`, `D` a sibling of `B` in one outer type (F) | no | not reported | reported |
| `private`, `D` nested two levels inside `B` | yes | — | not reported |
| `private G(T[])`, `Other : G<int>` nested in `G<T>`, `Other(int[])` (F) | yes | not reported | not reported |
| `private B()` and `protected B(int)`, `D() : base(0)` (F) | no | not reported | reported |
| `private protected`, same assembly (F) | yes | not reported | not reported |
| `private protected`, another assembly | no | not reported | reported (2 above) |
| `protected internal`, another assembly | yes | — | not reported |
| `internal`, another assembly | no | see 2 above | reported |
| `ValueType()` for a struct (F); `S(int)` of a struct stays reported | yes | not reported | not reported |

**Constructor forms** (F, all compile)

- Base with a primary constructor `class P(ref readonly long size)`, `Q(long)`: not reported today; after: reported. Base `record B(int Count)`, `D(int)`: stays unreported.
- Record copy constructor `D(D original)` over `B(B original)`: reported today and after, the types differ.
- Base with a `partial` constructor `protected partial B(ref int a)`: `D(ref int)` stays unreported, `D(int)` becomes reported.
- Substituted base `G<(int A, int B)>` with `G(ref T)`: `D(ref (int C, int D))` is reported today and not after; `D((int A, int B))` is not reported today and becomes reported.

**Reference kinds**: all 25 ordered pairs of by value, `ref`, `out`, `in`, `ref readonly`; the seven that match are the five equal ones and `in`/`ref readonly` in both directions.

**Several base constructors**: one matching constructor is enough, whatever its position; the test needs a non-matching one of the same types in front of it (`private B(int)` cannot stand next to `protected B(int)`, so use `ref int` in front of `int`).

**Failure classes kept**: FC-002 (accessible, instance, `__arglist`), FC-003 (both sides of each table), FC-016 (sibling shapes), FC-046 (cost: number of base constructors and parameters, and the nesting depth of a parameter type, since the comparison reaches "any depth"). Of the matrices, only *Cost on the analyzer path* applies; the others need a rewrite, a formatter phase, or a changed node dispatch.

Already pinned: static constructor and parameterless constructors of a class without a base list and of a struct — `VerifyDiagnosticForDestructorAndStaticConstructor`.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH8203 (through `HasMatchingBaseConstructor`) | Must change |
| Analyzer RH8201 | Must stay: calls the same check, but registers no constructor declaration (checked) |
| Code fix, Fix All | Not involved: RH8203 has none |
| Formatter, CLI | Not involved: no phase judges the element (SHARED-DIAG-010 is not touched) |
| `Reihitsu.Core` | Not involved |
| Rule page | Must stay: its text is true before and after |
| Tests | Must change: new tests for RH8203-003; none of the existing RH8203 tests has a base constructor that stops matching |
| This repository's own code | One constructor with `<inheritdoc/>` found under `src` (`StructEqualityPerformanceAnalyzerBase`, over an `internal` constructor of the same assembly): stays unreported |

## Refuse option

- **Refuse the whole change**: keep the coverage sentence of RH8203-001. Costs nothing, but contradicts the maintainer's answer. The input class is rare. Not recommended.
- **Refuse only function pointers** (keep decision 5's pair reported): they are the only class in the table that the compiler's identity conversion (`ClassifyConversion(...).IsIdentity`) does not already call the same; for every other row it agrees with CS0111, on both reference sets. So this one very rare class is the only one that needs a comparison of its own. Leaving it out would keep a diagnostic the rule of 2A removes, so it is not a free choice of the run; and code that only decides what a rule reports is outside *Special cases do not grow the source*. I name the cost, and recommend to keep decision 5.
- **Existing helper**: `RecordPositionalParameterUtilities` already decides accessibility with `Compilation.IsSymbolAccessibleWithin`; no shared helper compares signatures.
- Declaring a shape unsupported: not an option, the formatter is not involved.

## Output questions

_None._ Checked the lead's decisions 3 to 5: each has exactly one output under the reason of the answer. The three missing changes do too: 1 and 3 follow from the rule of 2A, 2 from the answer to thoenissen/Reihitsu#1200, Q2 (accessibility counts).

## Internal choices

Lists where the cause should stand (question 12), each without a change to a decided output:

1. Change doc, "not accessible": "The same holds for an `internal` constructor of a base type in another assembly" lists one member. The cause is *not accessible within the derived type*; it also covers `private protected` in another assembly, whose "Before" differs. Recommendation: state the cause and both "Before" cases.
2. Change doc, "Removed diagnostic": "one more such pair is …" lists one member. Recommendation: name function pointers that differ only in which reference kind a parameter or the return has, and `nint`/`IntPtr` on frameworks where they are two types.
3. RH8203-003, "So tuple element names, `dynamic` …, and nullable annotations … make no difference": the main sentence states the cause, but this reads as the complete list. Recommendation: add `nint`/`IntPtr` and the reference kinds inside a function pointer, or mark it as examples. The second matters because the next paragraph says that every other two reference kinds are different, which is meant for the parameter itself only.
4. RH8203-003, "an `internal` constructor is accessible only where …": also true for `private protected`. Recommendation: name both, or drop the sentence, since "as the compiler decides accessibility" already decides it.
5. RH8203-003, "A parameter's name, its default value, and a `params` or `scoped` modifier": the cause is that nothing but type and reference kind counts. Recommendation: say so, with these as examples (attributes are the member left out).

## Issue goals

- "Lane: bug" — changed to behavior-change by the lead; correct, RH8203-001 excluded the case.
- "Each input … has a regression test" — keep, with a base type that compiles (see `Premise`). No visible output changes by this.
- The issue names no removed diagnostic; 2A adds that part, so the PR should state it.

## Architecture findings

_None._

## Follow-up candidates

_None._
