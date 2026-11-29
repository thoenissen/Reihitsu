Role: spec author
Commit: 06f1f02
Verdict: change doc written

The prompt carried the maintainer's answers to batch 1 ("1A 2A 3A 4A 5A", recorded in `00-lead.md`, *Maintainer answers* 2) and no intended fix, suspected cause, or hoped-for verdict. The full draft is written on those answers and on the round 7a/7b decisions recorded on thoenissen/Reihitsu#1247, #1248, and #1249.

Files written:

- `sdd/specs/shared/struct-equality.md`
- `sdd/specs/analyzer/RH1001.md`
- `sdd/specs/analyzer/RH1002.md`
- `sdd/specs/requirement-ids.txt`
- `sdd/changes/2026-11/struct-equality-comparer-judgement.md` (thoenissen/Reihitsu#1290, #1297)
- `sdd/changes/2026-11/struct-equality-nullable-tuples-collection-expressions.md` (thoenissen/Reihitsu#1295)
- `sdd/changes/2026-11/rh1002-more-methods-and-query-clauses.md` (thoenissen/Reihitsu#1296)
- `documentation/rules/RH1001.md`, `documentation/rules/RH1002.md`

`sdd/specs/README.md` needs no change: no spec, prefix, or code owner was added.

## thoenissen/Reihitsu#1290

### Changed requirements

- SHARED-EQUAL-002 — A custom comparer argument replaces the equality members — changed: it judges parentheses, `!`, and `throw` branches and arms as SHARED-DIAG-005 states, at every level of its forms; the coverage sentences that left out `throw` branches and wrapped forms are gone; `default` of a type parameter is decided through SHARED-EQUAL-005; `Uses` gains SHARED-DIAG-005.
- SHARED-EQUAL-005 — `default` of a type parameter — added (the issue's comment, answer 4A).
- RH1001-003 — A creation with a custom comparer is not reported — changed: its lists judge parentheses, `!`, and `throw` branches and arms as SHARED-DIAG-005 states (also changed for thoenissen/Reihitsu#1295, below); `Uses` gains SHARED-DIAG-005.

### Examples for the tests

SHARED-EQUAL-002 (the lines with a `throw` branch or arm, with parentheses around a conditional or `as`), SHARED-EQUAL-005 (RH1002 example; the change doc adds the RH1001 line `Dictionary<S, int> map = new(default(TC));`), RH1001-003 (lines `x`, `y`, `z`).

### Output questions

_None._

## thoenissen/Reihitsu#1295

### Changed requirements

- SHARED-EQUAL-001 — A struct without its own equality members — changed: it includes the nullable value types and tuples SHARED-EQUAL-003 treats as lacking equality members, and its coverage sentence excludes them.
- SHARED-EQUAL-003 — A nullable value type or a tuple lacks equality members when a type inside it does — added (answer 5A: at every level of nesting).
- RH1001-001 — Hash-based collections keyed by a struct without equality members — changed: references SHARED-EQUAL-003; `Uses` gains it.
- RH1001-002 — Every use of the collection type is reported — changed: a collection expression that creates such a collection is reported like a target-typed `new()`, with the same exceptions.
- RH1001-003 — A creation with a custom comparer is not reported — changed: a collection expression whose `with(…)` element passes a custom comparer is exempt, also as the initial value of a declaration; the arguments of `with(…)` are the creation's arguments.
- RH1001-005 — Where the diagnostic is — changed: a collection expression is reported on its opening `[` (answer 2A).
- RH1002-001 — Equality-based operations on a struct without equality members are reported — changed: references SHARED-EQUAL-003; `Uses` gains it (also changed for thoenissen/Reihitsu#1296).

### Examples for the tests

SHARED-EQUAL-003 (an RH1001 and an RH1002 example), RH1001-002 (the collection-expression lines and `CreateFrom`), RH1001-003 (lines `g`, `s`, and the two `Take` calls).

### Output questions

_None._

## thoenissen/Reihitsu#1296

### Changed requirements

- RH1002-001 — changed: the method list adds `CountBy`, `AggregateBy`, `LeftJoin`, `RightJoin`, `FullJoin`, `Create`, `CreateRange`, `CreateBuilder`, and `CreateRangeWithOverwrite`, with a sentence that the list is complete for .NET 11 (answer 1A; checked by reflection over the .NET 11 framework); the coverage sentence on query clauses now points to RH1002-006.
- RH1002-002 — The compared type is the key — changed: the dictionary factories compare their first type argument, and a query clause compares the key of the call it stands for.
- RH1002-005 — Where the diagnostic is — changed: a query clause is reported on its `group` or `join` keyword.
- RH1002-006 — The `group` and `join` clauses of a query expression are reported — added.

### Examples for the tests

RH1002-001 (the added lines), RH1002-002 (`CountBy`, the `CreateRange` pair, the two query lines), RH1002-006.

### Output questions

_None._

## thoenissen/Reihitsu#1297

### Changed requirements

- SHARED-EQUAL-004 — Only a comparer of the compared type counts — added (round 7b and answer 3A): the value comparer of a dictionary never exempts the operation, whatever its type argument; the requirement names the four methods that have one.
- SHARED-EQUAL-002 — changed: its first sentence counts only the comparer parameters SHARED-EQUAL-004 counts, and the coverage sentence "It covers a parameter of type `IEqualityComparer<T>` only when `T` is the type the operation compares" is gone.

### Examples for the tests

SHARED-EQUAL-004 (RH1002; the `ImmutableDictionary.Create<S, S>` line also needs RH1002-001's added `Create`).

### Output questions

_None._

## Whole run

### Examples checked

Every example of the three specs, and SHARED-DIAG-005's, was extracted from the spec files as written, stripped of its markup, and compiled with `scripts/compile-fixture.sh <dir>` (C# 15, the default): `COMPILE-FIXTURE: 17 fixture(s) — 17 compiled, 0 with errors`. Each was then run, with its markup as the expected diagnostics, through a scratch Roslyn harness outside the repository that runs the RH1001 and RH1002 analyzers built from commit 06f1f02 against the .NET 11 framework (`scripts/apply-fix.sh` refuses rules without a code-fix provider). Results:

- RH1001-001, RH1001-004, RH1002-003, RH1002-004, RH1002-005, SHARED-EQUAL-001, SHARED-DIAG-005: match today's diagnostics exactly.
- RH1001-002: matches except the three new `[` diagnostics (`set = [item]`, `Take([item])`, `CreateFrom`), which are not reported today.
- RH1001-003: matches except `z` (new report) and `Take([with(capacity: 1), _item])` (new `[`), and `x`, `y`, `g`, which are reported today and are no longer.
- RH1002-001: matches except the 14 added methods, not reported today.
- RH1002-002: matches except `ImmutableDictionary.CreateRange(byKey)` and the `group` of `keyed`, not reported today.
- RH1002-006: the three clause diagnostics are not reported today; the two negative lines match.
- SHARED-EQUAL-002: matches except the four lines with `(flag ? null : EqualityComparer<S>.Default)`, `flag ? null : throw …`, the `switch` with a `throw` arm, and `(null as IEqualityComparer<S>)`, not reported today.
- SHARED-EQUAL-003: none of its nine expected diagnostics is reported today; the RH1002 example's `ToHashSet` matches; its negative lines match.
- SHARED-EQUAL-004: none of its four expected diagnostics is reported today; its negative lines match.
- SHARED-EQUAL-005: matches except `default(TC)` and `default(TN)`, reported today and no longer.

Every difference is a listed visible output change. Each change doc's *Before* was checked the same way with its fragments wrapped in a class (all match today), and its inputs compile.

For the test implementer: the analyzer tests compile against the .NET 9 reference assemblies. `LeftJoin` and `RightJoin` (.NET 10) and `FullJoin` (.NET 11) are missing there, and the `ReadOnlySpan` factories (`FrozenSet.Create`, `FrozenDictionary.Create`, `ImmutableDictionary.CreateRangeWithOverwrite`) may be too; check them and supply stubs where needed. The `with(…)` element of a collection expression needs C# 15 (`CS9327` under C# 14).

### Internal choices

- Three change docs grouped by cause: the comparer-argument judgement (thoenissen/Reihitsu#1290 and #1297, which both change SHARED-EQUAL-002), the judged type and creation forms (#1295), and RH1002's operations (#1296). Alternative: one doc for the run, or one per issue.
- New behavior that is its own decision went into new requirements (SHARED-EQUAL-003, -004, -005, RH1002-006) rather than into longer lists in SHARED-EQUAL-001/-002 and RH1002-001. Alternative: extend the existing requirements.
- SHARED-EQUAL-002 and RH1001-003 reference SHARED-DIAG-005 for parentheses, `!`, and `throw` branches and arms instead of naming parentheses and `!` in their lists, as the rulebook asks for a rule a shared spec states. Alternative: keep naming them and add `throw`.
- SHARED-EQUAL-005 counts a type parameter constrained with another type parameter that is known to be a reference type as a reference type. This is the maintainer's criterion ("a null comparer only when `T` is a reference type") and keeps today's output for it (reported); the change doc records it under the 4A decision. Alternative: leave that constraint unspecified.
- A `switch` expression whose arms are all `throw` expressions, and a `??` expression whose right operand is a `throw` expression and whose left operand is a non-custom form that does not always produce `EqualityComparer<T>.Default`, stay unspecified in SHARED-EQUAL-002 (and the first in RH1001-003): SHARED-DIAG-005 names only branches and arms, and the first produces no comparer at all. Alternative: decide them; both are rare and no issue names them.
- Rule pages: RH1001's adds nullable and tuple keys, collection expressions, and `with(comparer)`; RH1002's adds the methods, factories, query clauses, and nullable and tuple types. Neither page mentions the comparer-judgement corner cases (`throw`, parentheses, value comparers, `default(T)`), which the specs record.
- The change docs are under `sdd/changes/2026-11/`; if the PR merges in December, they move to `2026-12/` with their `Date`.
- `scripts/test.sh --project architecture` passes except `EveryRequirementOfAnEnforcedSpecIsCovered`, which names exactly the four new requirements, RH1002-006 and SHARED-EQUAL-003/-004/-005: their covering tests are the test implementer's.

### Follow-up candidates

**RH1002 · Types used for equality comparison must implement equality members — `ToImmutableHashSet` and `ToImmutableDictionary` of a builder**

Input:

```csharp
using System.Collections.Generic;
using System.Collections.Immutable;

struct S
{
}

class C
{
    void M(IEqualityComparer<S> comparer)
    {
        var builder = ImmutableHashSet.CreateBuilder(comparer);
        var set = builder.ToImmutableHashSet();
        var map = ImmutableDictionary.CreateBuilder<S, int>(comparer).ToImmutableDictionary();
    }
}
```

Before (`main`, unchanged by this run):

```csharp
var set = builder.{|RH1002:ToImmutableHashSet|}();
var map = ImmutableDictionary.CreateBuilder<S, int>(comparer).{|RH1002:ToImmutableDictionary|}();
```

Why it looks wrong: these calls bind to the overloads `ImmutableHashSet.ToImmutableHashSet(Builder)` and `ImmutableDictionary.ToImmutableDictionary(Builder)`, which keep the builder's own comparer, here a custom one; they take no comparer and hash nothing through `EqualityComparer<S>.Default` themselves. With this run, the builder's creation is judged by `CreateBuilder` (not reported here, it passes a custom comparer), so the conversion reports a cost the builder does not have. Touches RH1002-001.

After, A (recommended): neither call is reported; the builder's creation is where its comparer is judged.

```csharp
var set = builder.ToImmutableHashSet();
var map = ImmutableDictionary.CreateBuilder<S, int>(comparer).ToImmutableDictionary();
```

After, B: today's output; both stay reported.

Why A: the conversion of a builder uses the comparer the builder was created with, which RH1002 now judges at `CreateBuilder`.
