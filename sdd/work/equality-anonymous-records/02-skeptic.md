Role: skeptic
Commit: efed7026fccacbe7202b229c1d9d86435c2610e9
Verdict: proceed

The prompt carried no intended fix or hoped-for verdict. The issue's option A, its "Done when" items, and the triage comment (maintainer account, agent footer, so agent text per `sdd/policy.md`, *Issue intake*) were read as proposals.

## Premise

The issue is real as a question and decided as today's behavior. No production change is needed; the tests lane fits.

- Caller: RH1002 reaches anonymous types, record structs, and record classes as the compared type of `GroupBy`, `Distinct`, `ToHashSet`, `ToDictionary`, and query `join` / `group by`. RH1001 reaches record structs and record classes as collection keys: field types, object creations, aliases, collection expressions. **RH1001 cannot reach an anonymous type.** It registers only on `GenericName`, `IdentifierName` (alias uses), `ObjectCreationExpression`, `ImplicitObjectCreationExpression`, and `CollectionExpression` (`RH1001…Analyzer.cs` lines 534-538). An anonymous type has no name, so it cannot be a type argument written in source or an alias target. `new()` and collection expressions need a declared target type. In a generic helper, the key is a type parameter.
- Decision point: everything goes through `StructEqualityPerformanceAnalyzerBase.LacksEqualityMembers`. Its switch has four arms: `Nullable<T>` → recurse; `IsTupleType` → any element; `TypeKind.Struct` → `AreEqualityMembersImplemented == false`; otherwise `false`. Anonymous types and record classes are `TypeKind.Class` and fall through to `false`. A record struct is a struct that implements `IEquatable<Self>` (compiler-generated), so the result is `false`. Neither rule has any other path that looks into a type's members.
- Ran: I built a throwaway SDK project in `/tmp` (deleted afterwards) with `<Analyzer Include=…/src/Reihitsu.Analyzer/bin/Debug/netstandard2.0/Reihitsu.Analyzer.dll>` and `Reihitsu.Core.dll`, and set RH1001 and RH1002 to `warning` in `.editorconfig`. The Debug DLL was built at 08:19 today from 2fae4c3. `git diff --stat 4ed267c HEAD -- src` is empty, so the DLL matches `main` and HEAD. I ran `dotnet build -v q` on this fixture:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

struct S
{
    public int Value;
}

record struct KeyStruct(int Id, S Inner);

readonly record struct ReadonlyKey(int Id, S Inner);

record class KeyClass(int Id, S Inner);

record struct GenericKey<T>(T Inner);

record class GenericClassKey<T>(T Inner);

record struct OwnEquals(int Id, S Inner)
{
    public bool Equals(OwnEquals other) => Id == other.Id;

    public override int GetHashCode() => Id;
}

struct PlainWithEq : IEquatable<PlainWithEq>
{
    public S Inner;

    public bool Equals(PlainWithEq other) => true;

    public override int GetHashCode() => 0;
}

class C
{
    HashSet<KeyStruct> a1;
    HashSet<ReadonlyKey> a2;
    HashSet<KeyClass> a3;
    HashSet<GenericKey<S>> a4;
    HashSet<GenericClassKey<S>> a5;
    HashSet<OwnEquals> a6;
    HashSet<Tuple<int, S>> a7;
    HashSet<(int, KeyStruct)> a8;
    HashSet<KeyStruct?> a9;
    HashSet<GenericKey<S>?> a10;
    HashSet<(int, GenericKey<S>)> a11;
    HashSet<ValueTuple<int, S>> a12;
    HashSet<KeyValuePair<int, KeyStruct>> a13;
    HashSet<(int, S)> a14;
    HashSet<ValueTuple<S>> a15;

    void M(IEnumerable<S> items)
    {
        items.GroupBy(x => new { x.Value, x });
        items.GroupBy(x => new KeyStruct(x.Value, x));
        items.GroupBy(x => new KeyClass(x.Value, x));
        items.Select(x => new { x }).Distinct();
        items.Select(x => new { x }).ToHashSet();
        items.GroupBy(x => (x.Value, new { x }));
        items.GroupBy(x => Tuple.Create(x.Value, x));
        items.GroupBy(x => new GenericKey<S>(x));
        items.GroupBy(x => ValueTuple.Create(x));
        items.ToDictionary(x => new { x });
        var joined = from a in items join b in items on new { a.Value, K = a } equals new { b.Value, K = b } select a;
        var grouped = from a in items group a by new { a.Value, a };
        var joined2 = from a in items join b in items on (a.Value, a) equals (b.Value, b) select a;
        items.GroupBy(x => (x.Value, x));
        items.Select(x => new[] { x }).Distinct();
    }
}
```

  The build output had exactly 7 warnings, all from RH1001 and RH1002: RH1001 at (49,13) `ValueTuple<int, S>`, (50,13) `KeyValuePair<int, KeyStruct>`, (51,13) `(int, S)`, and (52,13) `ValueTuple<S>`; RH1002 at (64,15) `GroupBy(x => ValueTuple.Create(x))`, (68,39) the query `join` on `(a.Value, a)`, and (69,15) `GroupBy(x => (x.Value, x))`. Nothing else was reported: no anonymous type, record struct (plain, `readonly`, generic, own `Equals`), record class (plain, generic), `Tuple<int, S>`, `Tuple.Create`, array, or record inside a tuple or a nullable. `KeyValuePair<int, KeyStruct>` is reported because `KeyValuePair` itself is a struct without equality members (SHARED-EQUAL-001), not because of a look-through.
- I extracted the two SHARED-EQUAL-006 examples from the spec, stripped their markup, and built them the same way. RH1001: one warning, at `Ex.cs(18,13)` = `(int, S)` on line 18 (`f`). RH1002: one warning, at `Ex.cs(23,15)` = `GroupBy` on line 23. Both match the markup exactly, which confirms the spec author's harness result independently.
- Severity: the issue is a question, not a defect. Option A is today's output, and the unchanged SHARED-EQUAL-001 demands it: classes and record structs MUST NOT be treated as lacking equality members. So no output is in question, as `00-lead.md` decision 2 says.

## Mechanism and candidates

_N/A_ (not a bug). The dispatch is the four-arm switch in `LacksEqualityMembers` above. Candidate type kinds for SHARED-EQUAL-006, with the defining symbol shape:

- anonymous type: `INamedTypeSymbol`, `IsAnonymousType`, `TypeKind.Class`, which takes the `_` arm;
- record class: `TypeKind.Class`, `IsRecord`, which takes the `_` arm;
- generic record class constructed with `S`: `_` arm;
- record struct, `readonly record struct`, and a record struct with a user-declared `Equals(Self)` / `GetHashCode`: `TypeKind.Struct` with `IEquatable<Self>`, so the struct arm returns `false`;
- generic record struct constructed with `S` (`GenericKey<S>`): struct arm, `IEquatable<GenericKey<S>>`, returns `false`;
- each of the above as a value-tuple element (tuple arm, then recursion) and, for record structs, as `T?` (nullable arm, then recursion).

Not in SHARED-EQUAL-006, but the sibling the issue's "principle" reading names: `System.Tuple<…>`, a framework class whose `Equals` compares member by member. It is `TypeKind.Class`, so the `_` arm returns `false`, and SHARED-EQUAL-001 decides it (a class).

## Breaking inputs

Failure classes that reach the spec diff:

- FC-002 (qualifier not an explicit condition): see *Internal choices* 3 on "holds such a struct directly".
- FC-003 (one side of a boundary): each kind needs its contrast, the value tuple holding `S` directly. Both examples carry it.
- FC-016 (sibling shapes): generic record struct, `readonly record struct`, user-declared `Equals` in a record, record inside a nullable or tuple, `System.Tuple`.

The *Matrices for every change* do not apply. The run changes no node handling, removes no token, and moves no declaration. The decision axis here is the type kind, which the list above enumerates.

Candidate inputs for the test implementer. "Pinned" means an existing test already asserts the value (`coverage-first.md`). I searched `tests/Reihitsu.Analyzer.Test/Performance/RH100*` for `record`, `new {`, `Tuple<`, `Tuple.Create`, and `SHARED-EQUAL`.

| # | Rule | Input | Today (observed) | Existing test |
|---|---|---|---|---|
| 1 | RH1001 | `HashSet<KeyStruct>` / `Dictionary<KeyStruct, int>`, record struct holding `S` | not reported | none found (record struct tests use `Point(int X)` without `S`: RH1001 tests lines 714-757, 1107-1132; RH1002 test line 1558-1580) |
| 2 | RH1001 | `HashSet<KeyClass>`, record class holding `S` | not reported | none found |
| 3 | RH1001 | `HashSet<KeyStruct?>` | not reported | none found (`(Point, int)?` at RH1001 tests line 1132 uses `Point` without `S`) |
| 4 | RH1001 | `HashSet<(int, KeyClass)>` / `(int, KeyStruct)` | not reported | none found |
| 5 | RH1001 | `HashSet<GenericKey<S>>`, generic record struct | not reported | none found; see *Internal choices* 1 |
| 6 | RH1001 | `HashSet<(int, S)>` contrast | reported | pinned by SHARED-EQUAL-003 tests (RH1001 tests line 1062 ff.); the example's contrast line needs no separate test |
| 7 | RH1002 | `GroupBy(x => new { x.Value, x })` | not reported | none found |
| 8 | RH1002 | `GroupBy(x => new KeyStruct(x.Value, x))`, `new KeyClass(…)` | not reported | none found |
| 9 | RH1002 | `Select(x => new { x }).Distinct()` / `.ToHashSet()` | not reported | none found |
| 10 | RH1002 | `GroupBy(x => (x.Value, new { x }))`, anonymous type inside a tuple | not reported | none found |
| 11 | RH1002 | query `join … on new { a.Value, K = a } equals new { b.Value, K = b }` | not reported | none found |
| 12 | RH1002 | `GroupBy(x => (x.Value, x))` contrast | reported | pinned by SHARED-EQUAL-003 tests (RH1002 tests lines 2421, 3011, 3045) |
| 13 | RH1001 | anonymous type as a key | unreachable (see *Premise*) | no test; drop this cell from the issue's "each kind in RH1001 and RH1002" |
| 14 | RH1001/RH1002 | `Tuple<int, S>` / `GroupBy(x => Tuple.Create(x.Value, x))` | not reported | none found as a key (`Tuple.Create(item)` in `VerifyFactoriesOfOtherTypesAreNotReported` pins only that the factory call isn't reported); only if the lead takes *Internal choices* 2 |

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `StructEqualityPerformanceAnalyzerBase` (RH1001, RH1002 decision) | must stay |
| RH1001 / RH1002 analyzers | must stay |
| Code fix / Fix All | not involved (none exists; shared spec non-goal) |
| Formatter, `Reihitsu.Core` | not involved |
| Rule pages `documentation/rules/RH1001.md`, `RH1002.md` | must stay (nothing reported changes) |
| `sdd/specs/shared/struct-equality.md` | changes (SHARED-EQUAL-006), see *Internal choices* |
| RH1001 / RH1002 specs | must stay |
| Analyzer tests | new tests tagged `SHARED-EQUAL-006` |

There's no conflict with SHARED-DIAG-010 or P11. The formatter doesn't judge equality members.

## Refuse option

- **Refuse option:** write no requirement and leave the issue to SHARED-EQUAL-001. That rule already decides every kind the issue names, except a generic record struct constructed with a lacking type argument (001's coverage sentence leaves that open). Cost: zero lines. The issue's purpose, recording the answer in the spec, would then rest on reading 001's "exactly when" plus "class", which the issue's own author did not see. The new requirement is a few lines of spec and costs no production code, so refusing saves almost nothing. I don't recommend it.
- **Declaring a shape unsupported:** not an option. The question is about analyzer diagnostics, not about the formatter precheck.
- **Simpler option:** add one sentence to SHARED-EQUAL-001's Why instead of a new requirement (the spec author's named alternative). This is equally valid. A separate requirement is defensible because its Why differs.

## Output questions

_None._ The unchanged SHARED-EQUAL-001 decides every case of the issue, and `Tuple<int, S>` too (it's a class). Today's output agrees: see the probe under *Premise*.

## Internal choices

1. **Generic record struct (`GenericKey<S>`).** SHARED-EQUAL-001's coverage sentence leaves out "a generic struct that has its own equality members … one of whose type arguments is a struct that lacks equality members". SHARED-EQUAL-006's normative sentence ("a record struct …, also when one of its properties or fields has a type that lacks them") does decide `GenericKey<S>`: not lacking. That matches the code (observed, row 5). The spec author's handover says 006 "keeps it so" (unspecified), and for record structs that claim is wrong. The two readings don't differ in output, since nothing is reported either way.
   - Recommended: keep the decision, make it explicit in 006 ("including a generic record struct constructed with such a type argument"), add `GenericKey<S>` to the RH1001 example, and in SHARED-EQUAL-001's coverage sentence add "and a record struct (SHARED-EQUAL-006)" next to "other than a nullable value type and a value tuple".
   - Alternative: exclude generic record structs from 006 so 001's gap stays whole. Then the run's tests must not pin row 5.
   - Which spec decides `Uses` stays inside the same spec, so no header change either way.
2. **`System.Tuple<…>`.** The issue frames the question as "every type whose equality the compiler or the framework defines member by member". The triage comment's "only `Nullable<T>` and tuples" doesn't say "value". SHARED-EQUAL-006's Why separates the looked-through types as "the framework's own wrappers, which a key written as `S?` or `(int, S)` uses without declaring a type", but `Tuple.Create(x.Value, x)` fits that description too. A Why that decides edge cases (`sdd/README.md`, *Spec format*) shouldn't point the wrong way for this case.
   - Recommended: tighten the Why's contrast to what actually separates them. `Nullable<T>` and the value tuples are structs that SHARED-EQUAL-001 would otherwise accept, and SHARED-EQUAL-003 looks through them as named exceptions. Optionally add a `HashSet<Tuple<int, S>>` line, not reported, to the RH1001 example (row 14), citing 001 (class).
   - Alternative: leave `System.Tuple` to 001 alone. No output differs.
3. **Wording of the contrast sentence (FC-002).** "A value tuple or a nullable value type that holds such a struct directly, in contrast, MUST be treated as lacking …". "Directly" can be read as excluding `(int, (string, S))`, which SHARED-EQUAL-003 reports at every level of nesting. The sentence also restates 003's MUST.
   - Recommended: "A value tuple or a nullable value type that holds such a struct other than through an anonymous type or a record still lacks equality members as SHARED-EQUAL-003 states, so …", as a reference rather than a second MUST.
   - No output differs.
4. **New requirement vs. a sentence in 001.** See *Refuse option*. I agree with the spec author's choice; either is fine.

## Issue goals

- "written into SHARED-EQUAL-001 and SHARED-EQUAL-003 with a change doc": change it. A clarification of current behavior needs no change doc (`sdd/README.md`), and a separate SHARED-EQUAL-006 instead of edits to 001/003 is an internal placement. Already taken as decision 1 in `00-lead.md`. No visible output changes.
- "tests cover each kind of type above in RH1001 and RH1002": change it. Drop the anonymous-type cell for RH1001, because no RH1001 path can see an anonymous type (*Premise*, row 13). Test anonymous types in RH1002 only, and record structs and record classes in both. No visible output changes.
- The issue's header line `Lane: behavior-change` is stale: option A is today's behavior. Already reflected by the tests-lane claim.

## Architecture findings

_None._ One owner (`LacksEqualityMembers`) decides for both rules. No copy and no prediction.

## Follow-up candidates

_None._
